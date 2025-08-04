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
    .WithTools<UserTool>();


builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        rollOnFileSizeLimit: true)
    .CreateLogger();

builder.Logging.AddSerilog();

await builder.Build().RunAsync();

