using Microsoft.Extensions.Logging;

using Hataori.Application.Localization;

namespace Hataori.Monitor;

/// <summary>Monitorの例外を記録し、利用者向けの対処方法を表示します。</summary>
public sealed class MonitorErrorHandler(MonitorFileLogger logger)
{
    /// <summary>例外をログへ保存し、必要なら案内ダイアログを表示します。</summary>
    public void Report(Exception exception, IWin32Window? owner, string guidance, bool showDialog)
    {
        ArgumentNullException.ThrowIfNull(exception);
        ArgumentException.ThrowIfNullOrWhiteSpace(guidance);
        string logNotice;
        try
        {
            logger.LogError(exception, "[Error] Monitor operation failed");
            logNotice = DisplayLanguage.Text($"詳細ログ: {logger.LogPath}", $"Detailed log: {logger.LogPath}");
        }
        catch (Exception logException)
        {
            logNotice = DisplayLanguage.Text($"ログの保存にも失敗しました: {logException.Message}", $"The log could not be saved: {logException.Message}");
        }

        if (showDialog)
        {
            MessageBox.Show(owner, $"{guidance}{Environment.NewLine}{Environment.NewLine}{logNotice}", "Hataori Monitor", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>一時的な失敗を、スタックトレースなしの警告としてログへ保存します。ログの保存失敗は無視します。</summary>
    public void Warn(string message, Exception exception)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        ArgumentNullException.ThrowIfNull(exception);
        try
        {
            logger.LogWarning("{Message}: {ExceptionType}: {ExceptionMessage}", message, exception.GetType().Name, exception.Message);
        }
        catch (Exception)
        {
            // 警告は診断用の補助情報であり、保存できなくても表示更新は続ける。
        }
    }

    /// <summary>回復などの経過を情報としてログへ保存します。ログの保存失敗は無視します。</summary>
    public void Info(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        try
        {
            logger.LogInformation("{Message}", message);
        }
        catch (Exception)
        {
            // 情報は診断用の補助情報であり、保存できなくても表示更新は続ける。
        }
    }
}
