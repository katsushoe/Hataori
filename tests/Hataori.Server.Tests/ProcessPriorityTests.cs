using System.Diagnostics;
using Hataori.Application;

namespace Hataori.Server.Tests;

public sealed class ProcessPriorityTests
{
    [Fact]
    public void Raise_sets_above_normal_and_child_processes_stay_normal()
    {
        using var current = Process.GetCurrentProcess();
        var original = current.PriorityClass;
        try
        {
            Assert.Null(ProcessPriority.TryRaise());
            current.Refresh();
            Assert.Equal(ProcessPriorityClass.AboveNormal, current.PriorityClass);

            // 標準入力を待ち続ける子プロセスで、優先度が引き継がれないことを確かめる。
            var start = new ProcessStartInfo("cmd.exe", "/d /q /k") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true };
            using var child = Process.Start(start)!;
            try
            {
                Assert.Equal(ProcessPriorityClass.Normal, child.PriorityClass);
            }
            finally
            {
                child.Kill(entireProcessTree: true);
                child.WaitForExit();
            }
        }
        finally
        {
            current.PriorityClass = original;
        }
    }
}
