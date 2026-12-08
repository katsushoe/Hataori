using FluentAssertions;
using Microsoft.Extensions.Logging;

namespace Hataori.Server.Tests;

public sealed class ServerLogFiltersTests : IDisposable
{
    private readonly string _directoryPath = Path.Combine(Path.GetTempPath(), $"hataori-logfilter-{Guid.NewGuid():N}");

    [Fact]
    public void AspNetCore_request_information_is_not_written_but_warnings_and_server_logs_are()
    {
        var provider = new FileLoggerProvider(new FileLogOptions { DirectoryPath = _directoryPath }, AppContext.BaseDirectory);
        using (var factory = LoggerFactory.Create(builder =>
        {
            builder.SetMinimumLevel(LogLevel.Information);
            builder.AddProvider(provider);
            builder.AddServerLogFilters();
        }))
        {
            // /health 1回分と同じ分類の情報ログ。
            factory.CreateLogger("Microsoft.AspNetCore.Hosting.Diagnostics").LogInformation("Request starting GET /health");
            factory.CreateLogger("Microsoft.AspNetCore.Routing.EndpointMiddleware").LogInformation("Executing endpoint HTTP: GET /health");
            factory.CreateLogger("Microsoft.AspNetCore.Http.Result.JsonResult").LogInformation("Writing value of type HealthResponse");
            factory.CreateLogger("Microsoft.AspNetCore.Server.Kestrel").LogWarning("kestrel warning kept");
            factory.CreateLogger("Hataori.Server.ActivationWorker").LogInformation("server information kept");
            factory.CreateLogger("ModelContextProtocol.Server.McpServer").LogInformation("mcp information kept");
        }

        provider.Dispose();

        var content = File.ReadAllText(Directory.GetFiles(_directoryPath, "hataori-*.log").Should().ContainSingle().Subject);
        content.Should().NotContain("/health").And.NotContain("HealthResponse");
        content.Should().Contain("kestrel warning kept").And.Contain("server information kept").And.Contain("mcp information kept");
    }

    public void Dispose()
    {
        if (Directory.Exists(_directoryPath))
        {
            Directory.Delete(_directoryPath, recursive: true);
        }
    }
}
