#pragma warning disable MCPEXP005
using HrMcpServer.Models;
using HrMcpServer.Tasks;
using ModelContextProtocol.Extensions.Apps;
using ModelContextProtocol.Extensions.Skills;
using ModelContextProtocol.Extensions.Tasks;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

var taskStore = new HrTaskStore();
var skillPackages = McpServerSkillPackage.CreateFromSubdirectories(Path.Combine(AppContext.BaseDirectory, "Skills"));

if (args.Contains("--stdio"))
{
    var host = Host.CreateApplicationBuilder(args);
    host.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
    host.Services.AddSingleton<EmployeeStore>();
    host.Services.AddSingleton<TimeOffStore>();
    host.Services.AddSingleton(taskStore);
    host.Services.AddMcpServer()
        .WithStdioServerTransport()
        .WithToolsFromAssembly()
        .WithResourcesFromAssembly()
        .WithPromptsFromAssembly()
        .WithMcpApps()
        .WithSkillPackages(skillPackages)
        .WithTasks(taskStore, tasks => tasks.ExecutionModeSelector = TaskMode);
    await host.Build().RunAsync();
    return;
}

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<EmployeeStore>();
builder.Services.AddSingleton<TimeOffStore>();
builder.Services.AddSingleton(taskStore);
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithPromptsFromAssembly()
    .WithMcpApps()
    .WithSkillPackages(skillPackages)
    .WithTasks(taskStore, tasks => tasks.ExecutionModeSelector = TaskMode);

var app = builder.Build();
app.MapMcp("/mcp");
app.Run();

static McpTaskExecutionMode TaskMode(RequestContext<CallToolRequestParams> context) =>
    context.MatchedPrimitive is McpServerTool tool && tool.ProtocolTool.Name == "run_profile_audit"
        ? McpTaskExecutionMode.Optional
        : McpTaskExecutionMode.Synchronous;
