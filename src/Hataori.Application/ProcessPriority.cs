using System.ComponentModel;
using System.Diagnostics;

namespace Hataori.Application;

/// <summary>PC全体のCPUが混雑していても応答できるよう、Hataoriの常駐プロセスの優先度を上げます。</summary>
public static class ProcessPriority
{
    /// <summary>
    /// 現在のプロセスの優先度を「通常以上」へ上げます。失敗しても動作は続けられるため、例外は戻り値で返します。
    /// Windowsは「通常以上」を子プロセスへ引き継がないため、起動するAgentやインストーラーは「通常」のままです。
    /// </summary>
    /// <returns>失敗した場合はその例外、成功した場合は<see langword="null"/>。</returns>
    public static Exception? TryRaise()
    {
        try
        {
            using var process = Process.GetCurrentProcess();
            process.PriorityClass = ProcessPriorityClass.AboveNormal;
            return null;
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException or NotSupportedException)
        {
            return exception;
        }
    }
}
