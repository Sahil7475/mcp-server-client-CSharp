using MCP.Server.Prompts;
using MCP.Server.Resources;
using MCP.Server.Services;
using MCP.Server.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<UserTool>()
    .WithResources<UserResource>()
    .WithPrompts<UserPrompt>();



Log.Logger = new LoggerConfiguration()
           .MinimumLevel.Verbose()
           .WriteTo.File(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "MCPServer_.log"),
               rollingInterval: RollingInterval.Day,
               outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
           .WriteTo.Debug()
           .WriteTo.Console(standardErrorFromLevel: Serilog.Events.LogEventLevel.Verbose)
           .CreateLogger();

builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

//await builder.Build().RunAsync();

try
{
    Log.Information("Starting server...");

    await builder.Build().RunAsync();

    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}