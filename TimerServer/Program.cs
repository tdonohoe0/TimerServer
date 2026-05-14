using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TimerServer;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = Microsoft.Extensions.Logging.LogLevel.Trace);   
builder.Services
    .AddSingleton<StopwatchService>()   // one shared stopwatch instance for the process lifetime
    .AddMcpServer()                     // registers the MCP server as an IHostedService
    .WithStdioServerTransport()         // communicate over stdin/stdout (how Claude Code connects)
    .WithToolsFromAssembly();           // reflect over this assembly, register [McpServerToolType] classes

await builder.Build()   // seals the Dependency Injection container, instantiates singletons
             .RunAsync(); // starts the hosted service, blocks until shutdown


