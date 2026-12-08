using System.Globalization;
using System.Text;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;

namespace Hataori.Server;

/// <summary>
/// 構造化情報を保持した日次ファイルログProviderです。
/// </summary>
public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly string _directoryPath;
    private readonly LogLevel _minimumLevel;
    private readonly Channel<string> _lines = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true });
    private readonly Task _writerTask;
    private volatile bool _disposing;

    /// <summary>書き込みに失敗した時に、再試行するまで待つ時間です。</summary>
    internal static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(250);

    /// <summary>終了時に、書けなかった行の書き込みを再試行する上限時間です。</summary>
    internal static readonly TimeSpan ShutdownRetryLimit = TimeSpan.FromSeconds(3);

    /// <summary>書き込めない間にメモリへ保持する行数の上限です。超えた分は古い行から捨てます。</summary>
    internal const int MaxPendingLines = 10_000;

    public FileLoggerProvider(FileLogOptions options, string baseDirectory)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);
        _directoryPath = Path.IsPathFullyQualified(options.DirectoryPath)
            ? Path.GetFullPath(options.DirectoryPath)
            : Path.GetFullPath(Path.Combine(baseDirectory, options.DirectoryPath));
        _minimumLevel = Enum.Parse<LogLevel>(options.MinimumLevel, true);
        Directory.CreateDirectory(_directoryPath);
        DeleteExpiredLogs(options.RetentionDays);
        _writerTask = Task.Run(WriteLoopAsync);
    }

    /// <inheritdoc />
    public ILogger CreateLogger(string categoryName) => new FileLogger(categoryName, _minimumLevel, _lines.Writer);

    /// <inheritdoc />
    public void Dispose()
    {
        _disposing = true;
        _lines.Writer.TryComplete();
        _writerTask.GetAwaiter().GetResult();
    }

    /// <summary>
    /// 受け取った行を日次ファイルへ追記します。他のプロセスがファイルを書き込み禁止で開いている等で失敗しても、
    /// 行を保持したまま再試行し、書けるようになった時点で失敗した期間を警告として記録して再開します。
    /// </summary>
    private async Task WriteLoopAsync()
    {
        var pending = new List<string>();
        var state = new WriteFailureState();
        while (await _lines.Reader.WaitToReadAsync().ConfigureAwait(false))
        {
            DrainInto(pending, state);
            while (pending.Count > 0 && !await TryFlushAsync(pending, state).ConfigureAwait(false))
            {
                if (_disposing)
                {
                    break;
                }

                await Task.Delay(RetryDelay).ConfigureAwait(false);
                DrainInto(pending, state);
            }

            if (_disposing && pending.Count > 0)
            {
                break;
            }
        }

        DrainInto(pending, state);
        var deadline = DateTimeOffset.UtcNow + ShutdownRetryLimit;
        while (pending.Count > 0 && !await TryFlushAsync(pending, state).ConfigureAwait(false) && DateTimeOffset.UtcNow < deadline)
        {
            await Task.Delay(RetryDelay).ConfigureAwait(false);
        }
    }

    private void DrainInto(List<string> pending, WriteFailureState state)
    {
        while (_lines.Reader.TryRead(out var line))
        {
            pending.Add(line);
        }

        var overflow = pending.Count - MaxPendingLines;
        if (overflow > 0)
        {
            pending.RemoveRange(0, overflow);
            state.DroppedLines += overflow;
        }
    }

    private async Task<bool> TryFlushAsync(List<string> pending, WriteFailureState state)
    {
        var path = Path.Combine(_directoryPath, $"hataori-{DateTimeOffset.Now:yyyyMMdd}.log");
        var builder = new StringBuilder();
        if (state.Failures > 0)
        {
            var notice = $"File log write failed {state.Failures} time(s) since {state.FirstFailureAt.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz", CultureInfo.InvariantCulture)}; resumed. DroppedLines={state.DroppedLines} LastError={state.LastError}";
            builder.Append(CultureInfo.InvariantCulture, $"{DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz", CultureInfo.InvariantCulture)} [W] [FileLoggerProvider] {notice} FileLoggerProvider.cs（0）").Append(Environment.NewLine);
        }

        foreach (var line in pending)
        {
            builder.Append(line).Append(Environment.NewLine);
        }

        try
        {
            Directory.CreateDirectory(_directoryPath);
            await File.AppendAllTextAsync(path, builder.ToString()).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            if (state.Failures == 0)
            {
                state.FirstFailureAt = DateTimeOffset.Now;
            }

            state.Failures++;
            state.LastError = $"{exception.GetType().Name}: {exception.Message}".Replace('\r', ' ').Replace('\n', ' ');
            return false;
        }

        pending.Clear();
        state.Reset();
        return true;
    }

    private void DeleteExpiredLogs(int retentionDays)
    {
        var threshold = DateTimeOffset.Now.AddDays(-retentionDays);
        foreach (var path in Directory.EnumerateFiles(_directoryPath, "hataori-*.log", SearchOption.TopDirectoryOnly))
        {
            if (File.GetLastWriteTimeUtc(path) < threshold.UtcDateTime)
            {
                File.Delete(path);
            }
        }
    }

    private sealed class WriteFailureState
    {
        public int Failures { get; set; }
        public int DroppedLines { get; set; }
        public DateTimeOffset FirstFailureAt { get; set; }
        public string LastError { get; set; } = string.Empty;

        public void Reset()
        {
            Failures = 0;
            DroppedLines = 0;
            LastError = string.Empty;
        }
    }

    private sealed class FileLogger(string categoryName, LogLevel minimumLevel, ChannelWriter<string> writer) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= minimumLevel && logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            var values = state is IEnumerable<KeyValuePair<string, object?>> structured
                ? structured.Where(pair => pair.Key != "{OriginalFormat}").ToArray()
                : [];
            var properties = string.Join(' ', values.Select(FormatProperty));
            var suffix = string.IsNullOrEmpty(properties) ? string.Empty : $" {properties}";
            var exceptionText = exception is null ? string.Empty : $" exception={Sanitize(exception.ToString())}";
            var category = categoryName.Split('.').LastOrDefault() ?? categoryName;
            var message = Redact(formatter(state, exception), values);
            var line = $"{DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz", CultureInfo.InvariantCulture)} {Level(logLevel)} [{category}] {Sanitize(message)}{suffix}{exceptionText} {category}.cs（0）";
            writer.TryWrite(line);
        }

        private static string FormatProperty(KeyValuePair<string, object?> pair) =>
            $"{pair.Key}={(IsSecret(pair.Key) ? "(redacted)" : Sanitize(Convert.ToString(pair.Value, CultureInfo.InvariantCulture) ?? string.Empty))}";

        private static bool IsSecret(string key) => key.Contains("token", StringComparison.OrdinalIgnoreCase) || key.Contains("password", StringComparison.OrdinalIgnoreCase) || key.Contains("secret", StringComparison.OrdinalIgnoreCase) || key.Contains("credential", StringComparison.OrdinalIgnoreCase);
        private static string Redact(string message, IEnumerable<KeyValuePair<string, object?>> values)
        {
            foreach (var pair in values.Where(pair => IsSecret(pair.Key) && pair.Value is not null))
            {
                var secret = Convert.ToString(pair.Value, CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(secret))
                {
                    message = message.Replace(secret, "(redacted)", StringComparison.Ordinal);
                }
            }

            return message;
        }

        private static string Sanitize(string value) => value.Replace('\r', ' ').Replace('\n', ' ');
        private static string Level(LogLevel level) => level switch { LogLevel.Trace or LogLevel.Debug => "[D]", LogLevel.Information => "[I]", LogLevel.Warning => "[W]", LogLevel.Error or LogLevel.Critical => "[E]", _ => "[I]" };
    }
}
