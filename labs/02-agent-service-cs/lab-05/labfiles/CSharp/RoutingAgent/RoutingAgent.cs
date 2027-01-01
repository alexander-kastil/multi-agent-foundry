using Microsoft.Extensions.Configuration;

// Add references
using System.Text.Json;
using A2A;
using Azure.AI.Agents.Persistent;
using Azure.Identity;

// Main entry point
var builder = WebApplication.CreateBuilder(args);

// Load configuration
builder.Configuration.AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "..", "appsettings.json"), optional: false, reloadOnChange: true);
var config = builder.Configuration.Get<AppConfig>() 
    ?? throw new InvalidOperationException("Failed to load configuration");

var host = config.ServerUrl;
var port = config.RoutingAgentPort;

builder.WebHost.UseUrls($"http://{host}:{port}");
var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => "Routing Agent is running!");

// Discover the remote agents
var remoteAgentConnections = new Dictionary<string, A2AClient>();
var remoteAgents = new List<string>();
foreach (var remotePort in new[] { config.TitleAgentPort, config.OutlineAgentPort })
{
    var card = await new A2ACardResolver(new Uri($"http://{host}:{remotePort}/")).GetAgentCardAsync();
    remoteAgentConnections[card.Name] = new A2AClient(new Uri(card.Url));
    remoteAgents.Add($"{card.Name}: {card.Description}");
    Console.WriteLine($"Found remote agent: {card.Name}");
}

// Create the routing agent
var agentsClient = new PersistentAgentsClient(
    config.ProjectConnectionString,
    new DefaultAzureCredential(new DefaultAzureCredentialOptions
    {
        ExcludeEnvironmentCredential = true,
        ExcludeManagedIdentityCredential = true
    })
);
var sendMessageTool = new FunctionToolDefinition(
    "send_message",
    "Sends a task to a remote agent",
    BinaryData.FromObjectAsJson(new
    {
        type = "object",
        properties = new
        {
            agentName = new { type = "string", description = "The name of the remote agent" },
            task = new { type = "string", description = "The task for the remote agent" }
        },
        required = new[] { "agentName", "task" }
    }));
PersistentAgent routingAgent = await agentsClient.Administration.CreateAgentAsync(
    model: config.Model,
    name: "routing-agent",
    instructions: $"""
        You are a routing delegator. Delegate each request to the remote agents that fit it and answer with their results.
        For a title and an outline, ask for the title first and pass it to the outline agent.
        Available agents:
        {string.Join("\n", remoteAgents)}
        """,
    tools: new List<ToolDefinition> { sendMessageTool });
PersistentAgentThread thread = await agentsClient.Threads.CreateThreadAsync();

async Task<string> SendMessageAsync(string agentName, string task)
{
    // Retrieve the remote agent's A2A client


    // Construct the payload


    // Send the message


    return response is AgentMessage answer
        ? string.Concat(answer.Parts.OfType<TextPart>().Select(p => p.Text))
        : "The remote agent returned no message.";
}

// Message endpoint
app.MapPost("/message", async (PromptRequest prompt) =>
{
    await agentsClient.Messages.CreateMessageAsync(thread.Id, Azure.AI.Agents.Persistent.MessageRole.User, prompt.Message);
    ThreadRun run = await agentsClient.Runs.CreateRunAsync(thread.Id, routingAgent.Id);
    while (run.Status == RunStatus.Queued || run.Status == RunStatus.InProgress || run.Status == RunStatus.RequiresAction)
    {
        await Task.Delay(1000);
        run = await agentsClient.Runs.GetRunAsync(thread.Id, run.Id);
        if (run.Status == RunStatus.RequiresAction && run.RequiredAction is SubmitToolOutputsAction action)
        {
            var outputs = new List<ToolOutput>();
            foreach (var call in action.ToolCalls.OfType<RequiredFunctionToolCall>())
            {
                var arguments = JsonDocument.Parse(call.Arguments).RootElement;
                outputs.Add(new ToolOutput(call.Id, await SendMessageAsync(
                    arguments.GetProperty("agentName").GetString()!, arguments.GetProperty("task").GetString()!)));
            }
            run = await agentsClient.Runs.SubmitToolOutputsToRunAsync(run, outputs);
        }
    }
    await foreach (var entry in agentsClient.Messages.GetMessagesAsync(thread.Id, order: ListSortOrder.Descending))
    {
        if (entry.Role == Azure.AI.Agents.Persistent.MessageRole.Agent)
            return Results.Ok(new { response = string.Concat(entry.ContentItems.OfType<MessageTextContent>().Select(c => c.Text)) });
    }
    return Results.Ok(new { response = run.LastError?.Message ?? "No response received from agent." });
});

Console.WriteLine($"Routing Agent starting on http://{host}:{port}");
app.Run();

public record PromptRequest(string Message);

/// <summary>
/// Configuration class for the application
/// </summary>
public class AppConfig
{
    public string ProjectConnectionString { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4o";
    public string ServerUrl { get; set; } = "localhost";
    public int TitleAgentPort { get; set; } = 5001;
    public int OutlineAgentPort { get; set; } = 5002;
    public int RoutingAgentPort { get; set; } = 5003;
}
