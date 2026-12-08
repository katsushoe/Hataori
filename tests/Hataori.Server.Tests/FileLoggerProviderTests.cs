using FluentAssertions;
using Microsoft.Extensions.Logging;

namespace Hataori.Server.Tests;

public sealed class FileLoggerProviderTests : IDisposable
{
    private readonly string _directoryPath = Path.Combine(Path.GetTempPath(), $"hataori-logs-{Guid.NewGuid():N}");

    [Fact]
    public void Log_Information_WritesStructuredRedactedLine()
    {
        var provider = new FileLoggerProvider(new FileLogOptions { DirectoryPath = _directoryPath }, AppContext.BaseDirectory);
        var logger = provider.CreateLogger("Hataori.Server.ActivationWorker");

        logger.LogInformation("Agent {AgentId} authenticated with {AuthenticationToken}", "codex", "secret-value");
        provider.Dispose();

        var path = Directory.GetFiles(_directoryPath, "hataori-*.log").Should().ContainSingle().Subject;
        var content = File.ReadAllText(path);
        content.Should().Contain("[I] [ActivationWorker]");
        content.Should().Contain("AgentId=codex");
        content.Should().Contain("AuthenticationToken=(redacted)");
        content.Should().NotContain("secret-value");
    }

    [Fact]
    public async Task Log_FileTemporarilyLocked_KeepsLinesAndResumes()
    {
        var provider = new FileLoggerProvider(new FileLogOptions { DirectoryPath = _directoryPath }, AppContext.BaseDirectory);
        var logger = provider.CreateLogger("Hataori.Server.ActivationWorker");
        var path = TodayLogPath();

        // 他のプロセスが書き込みを許さない共有モードでログを開いている状態を再現する。
        using (new FileStream(path, FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read))
        {
            logger.LogInformation("first while locked");
            await Task.Delay(300);
        }

        logger.LogInformation("second after unlock");
        provider.Dispose();

        var lines = await File.ReadAllLinesAsync(path);
        // 再開時に、失敗していた期間を警告1行で記録してから、保持していた行を書く。
        lines.Should().HaveCount(3);
        lines[0].Should().Contain("[W] [FileLoggerProvider]").And.Contain("resumed").And.Contain("DroppedLines=0");
        lines[1].Should().Contain("first while locked");
        lines[2].Should().Contain("second after unlock");
    }

    [Fact]
    public async Task Dispose_FileStillLocked_ReturnsWithoutThrowing()
    {
        var provider = new FileLoggerProvider(new FileLogOptions { DirectoryPath = _directoryPath }, AppContext.BaseDirectory);
        using var locked = new FileStream(TodayLogPath(), FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read);
        provider.CreateLogger("Hataori.Server.ActivationWorker").LogInformation("never written");
        await Task.Delay(100);

        await Task.Run(provider.Dispose).WaitAsync(TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void Validate_InvalidRetention_ReturnsFailure()
    {
        var result = new FileLogOptionsValidator().Validate(null, new FileLogOptions { RetentionDays = 0 });

        result.Failed.Should().BeTrue();
    }

    private string TodayLogPath() => Path.Combine(_directoryPath, $"hataori-{DateTimeOffset.Now:yyyyMMdd}.log");

    public void Dispose()
    {
        if (Directory.Exists(_directoryPath))
        {
            Directory.Delete(_directoryPath, true);
        }
    }
}
