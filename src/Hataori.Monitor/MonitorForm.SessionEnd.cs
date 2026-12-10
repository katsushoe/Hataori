using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Hataori.Monitor;

public partial class MonitorForm
{
    private const int WmEndSession = 0x0016;

    /// <summary>
    /// Windowsがログオフ・シャットダウン時にアプリケーションの終了を待つ時間（既定5秒）より短い、Serverの停止待ち時間です。
    /// </summary>
    internal static readonly TimeSpan SessionEndStopTimeout = TimeSpan.FromSeconds(4);

    private bool _sessionEndHandled;

    protected override void WndProc(ref Message m)
    {
        // WM_ENDSESSIONのwParamがTRUEなら、ログオフ・シャットダウンが確定している。
        // 対話型のコンソールアプリケーションであるServerは、Windowsから終了の合図を受け取れずに終了させられるため、
        // Monitorが先に正常終了を求めて待つ。
        if (m.Msg == WmEndSession && m.WParam != IntPtr.Zero) StopServerForSessionEnd();
        base.WndProc(ref m);
    }

    /// <summary>Windowsのセッション終了時に、Monitorが起動したServerを正常停止させます。2回目以降の呼び出しは何もしません。</summary>
    internal void StopServerForSessionEnd()
    {
        if (_sessionEndHandled) return;
        _sessionEndHandled = true;
        refreshTimer.Stop();
        if (_server is null || !_server.IsRunning)
        {
            _errors.Info("[Session] Windows session is ending; Monitor does not own a running Server");
            return;
        }

        var timer = Stopwatch.StartNew();
        try
        {
            var stopped = _server.StopForSessionEnd(SessionEndStopTimeout);
            _errors.Info(stopped
                ? $"[Session] Windows session is ending; Server stopped in {timer.ElapsedMilliseconds} ms"
                : $"[Session] Windows session is ending; Server did not stop within {SessionEndStopTimeout.TotalMilliseconds:0} ms");
        }
        catch (Exception exception)
        {
            _errors.Warn("[Session] Windows session is ending; Server could not be stopped", exception);
        }
    }
}

/// <summary>Windowsのログオフ・シャットダウンで、MonitorがServerより先に通知を受けるための設定です。</summary>
internal static class SessionShutdownOrder
{
    /// <summary>アプリケーション既定（0x280）より高い終了順位です。高いほど先に終了の通知を受けます。</summary>
    internal const uint MonitorLevel = 0x300;

    /// <summary>Monitorの終了順位を既定より上げます。失敗した場合は例外を返し、動作は続けます。</summary>
    internal static Exception? TryRaise()
    {
        return SetProcessShutdownParameters(MonitorLevel, 0)
            ? null
            : new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
    }

    /// <summary>現在のプロセスの終了順位を返します。取得できない場合はnullです。</summary>
    internal static uint? CurrentLevel() => GetProcessShutdownParameters(out var level, out _) ? level : null;

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetProcessShutdownParameters(uint level, uint flags);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetProcessShutdownParameters(out uint level, out uint flags);
}
