using System.Xml.Linq;

namespace Hataori.Monitor.Tests;

public sealed class LogonStartupTaskTests
{
    private static readonly XNamespace Ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";

    [Fact]
    public void CreateDefinition_WhenEnabled_StartsMonitorInTrayAtUserLogon()
    {
        var task = XElement.Parse(LogonStartupTask.CreateDefinition("S-1-5-21-1", @"C:\A & B\Hataori.Monitor.exe", enabled: true));

        Assert.Equal("S-1-5-21-1", task.Element(Ns + "Triggers")!.Element(Ns + "LogonTrigger")!.Element(Ns + "UserId")!.Value);
        var principal = task.Descendants(Ns + "Principal").Single();
        Assert.Equal("InteractiveToken", principal.Element(Ns + "LogonType")!.Value);
        Assert.Equal("LeastPrivilege", principal.Element(Ns + "RunLevel")!.Value);
        var action = task.Descendants(Ns + "Exec").Single();
        Assert.Equal("\"C:\\A & B\\Hataori.Monitor.exe\"", action.Element(Ns + "Command")!.Value);
        Assert.Equal("--startup", action.Element(Ns + "Arguments")!.Value);
    }

    [Fact]
    public void CreateDefinition_ForLongRunningTray_IsNotStoppedByTimeLimitOrBattery()
    {
        var settings = XElement.Parse(LogonStartupTask.CreateDefinition("S-1-5-21-1", @"C:\H\Hataori.Monitor.exe", enabled: true)).Element(Ns + "Settings")!;

        Assert.Equal("PT0S", settings.Element(Ns + "ExecutionTimeLimit")!.Value);
        Assert.Equal("false", settings.Element(Ns + "DisallowStartIfOnBatteries")!.Value);
        Assert.Equal("false", settings.Element(Ns + "StopIfGoingOnBatteries")!.Value);
        Assert.Equal("4", settings.Element(Ns + "Priority")!.Value);
    }

    [Fact]
    public void Register_WhenUserDisabledTask_KeepsItDisabledAndUnregisterRemovesIt()
    {
        // 実際のタスクスケジューラで確認する。本番のタスク名とは重ならず、起動もしない。
        var name = $"Hataori Monitor Test-{Guid.NewGuid():N}";
        var sid = LogonStartupTask.CurrentUserSid();
        const string path = @"C:\HataoriTest\Hataori.Monitor.exe";
        try
        {
            Assert.Null(LogonStartupTask.IsEnabled(name));
            LogonStartupTask.Register(name, sid, path);
            Assert.True(LogonStartupTask.IsEnabled(name));

            SetEnabled(name, false);
            LogonStartupTask.Register(name, sid, path);
            Assert.False(LogonStartupTask.IsEnabled(name));
        }
        finally
        {
            LogonStartupTask.Unregister(name);
        }

        Assert.Null(LogonStartupTask.IsEnabled(name));
        LogonStartupTask.Unregister(name);
    }

    private static void SetEnabled(string name, bool enabled)
    {
        dynamic service = Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service", throwOnError: true)!)!;
        service.Connect();
        service.GetFolder(@"\").GetTask(name).Enabled = enabled;
    }
}