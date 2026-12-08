using Microsoft.Extensions.Logging;

namespace Hataori.Server;

/// <summary>Serverのログに出す範囲を絞る既定の規則です。</summary>
public static class ServerLogFilters
{
    /// <summary>ASP.NET Coreの要求ごとの情報ログ（要求の開始・終了、エンドポイントの実行、結果の書き出し）を抑える分類名です。</summary>
    public const string AspNetCoreCategory = "Microsoft.AspNetCore";

    /// <summary>
    /// ASP.NET Coreの分類は警告以上だけを記録します。MonitorはMCPサーバーの状態を3秒ごとに`/health`で確認するため、
    /// 情報ログを残すと1回5行、1日約30MBになります。MCP要求の処理時間はMCPサーバー側のログに残り、
    /// 要求の失敗は警告・エラーとして記録されます。
    /// </summary>
    public static ILoggingBuilder AddServerLogFilters(this ILoggingBuilder builder) =>
        builder.AddFilter(AspNetCoreCategory, LogLevel.Warning);
}
