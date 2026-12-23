using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Xml.Linq;

namespace Hataori.Monitor;

/// <summary>
/// サインイン時にMonitorを起動するタスクを、Windowsのタスクスケジューラへ登録・解除します。
/// レジストリのRunキーはエクスプローラーが処理するため、エクスプローラーが異常終了すると起動しません。
/// 登録・解除とも、サインイン中のユーザーの通常権限で行えます。
/// </summary>
internal static class LogonStartupTask
{
    internal const string RegisterArgument = "--register-startup";
    internal const string UnregisterArgument = "--unregister-startup";

    private const int CreateOrUpdate = 6;
    private const int InteractiveToken = 3;
    private static readonly XNamespace TaskNamespace = "http://schemas.microsoft.com/windows/2004/02/mit/task";

    /// <summary>タスク名はPC全体で共有されるため、ユーザーごとにSIDを付けて分けます。</summary>
    internal static string TaskNameFor(string userSid) => $"Hataori Monitor-{userSid}";

    internal static string CurrentUserSid()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return identity.User?.Value ?? throw new InvalidOperationException("The current user SID is unavailable.");
    }

    /// <summary>タスクを登録または更新します。ユーザーが無効にしていた場合は、無効のまま更新します。</summary>
    public static void Register(string taskName, string userSid, string monitorPath)
    {
        var folder = OpenRootFolder();
        var enabled = IsEnabled(folder, taskName) ?? true;
        folder.RegisterTask(taskName, CreateDefinition(userSid, monitorPath, enabled), CreateOrUpdate, null, null, InteractiveToken, null);
    }

    /// <summary>タスクを削除します。登録されていない場合は何もしません。</summary>
    public static void Unregister(string taskName)
    {
        var folder = OpenRootFolder();
        if (IsEnabled(folder, taskName) is not null) folder.DeleteTask(taskName, 0);
    }

    /// <summary>タスクが有効かを返します。登録されていない場合はnullです。</summary>
    internal static bool? IsEnabled(string taskName) => IsEnabled(OpenRootFolder(), taskName);

    internal static string CreateDefinition(string userSid, string monitorPath, bool enabled)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userSid);
        ArgumentException.ThrowIfNullOrWhiteSpace(monitorPath);
        XElement Element(string name, params object[] content) => new(TaskNamespace + name, content);
        return Element("Task",
            new XAttribute("version", "1.2"),
            Element("RegistrationInfo",
                Element("Description", "Start Hataori Monitor in the notification area when the user signs in.")),
            Element("Triggers",
                Element("LogonTrigger", Element("UserId", userSid))),
            Element("Principals",
                Element("Principal",
                    new XAttribute("id", "Author"),
                    Element("UserId", userSid),
                    Element("LogonType", "InteractiveToken"),
                    Element("RunLevel", "LeastPrivilege"))),
            Element("Settings",
                Element("MultipleInstancesPolicy", "IgnoreNew"),
                // 既定値のままだと、バッテリー駆動中は起動せず、72時間で強制終了され、低い優先度で動く。
                Element("DisallowStartIfOnBatteries", false),
                Element("StopIfGoingOnBatteries", false),
                Element("Enabled", enabled),
                Element("ExecutionTimeLimit", "PT0S"),
                Element("Priority", 4)),
            Element("Actions",
                new XAttribute("Context", "Author"),
                Element("Exec",
                    Element("Command", $"\"{monitorPath}\""),
                    Element("Arguments", "--startup"),
                    Element("WorkingDirectory", Path.GetDirectoryName(monitorPath)!)))).ToString();
    }

    private static dynamic OpenRootFolder()
    {
        var type = Type.GetTypeFromProgID("Schedule.Service", throwOnError: true)!;
        dynamic service = Activator.CreateInstance(type) ?? throw new InvalidOperationException("Task Scheduler is unavailable.");
        service.Connect();
        return service.GetFolder(@"\");
    }

    private static bool? IsEnabled(dynamic folder, string taskName)
    {
        try
        {
            return (bool)folder.GetTask(taskName).Enabled;
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (COMException exception) when (exception.HResult == unchecked((int)0x80070002))
        {
            return null;
        }
    }
}