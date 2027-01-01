using Microsoft.Extensions.Configuration;

// Add references
using A2A;
using A2A.AspNetCore;
using Azure.AI.Agents.Persistent;
using Azure.Identity;

// Main entry point
var builder = WebApplication.CreateBuilder(args);

// Load configuration
builder.Configuration.AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "..", "appsettings.json"), optional: false, reloadOnChange: true);
var config = builder.Configuration.Get<AppConfig>() 
    ?? throw new InvalidOperationException("Failed to load configuration");

var host = config.ServerUrl;
var port = config.OutlineAgentPort;

// Create the agents client
var agentsClient = new PersistentAgentsClient(
    config.ProjectConnectionString,
    new DefaultAzureCredential(new DefaultAzureCredentialOptions
    {
        ExcludeEnvironmentCredential = true,
        ExcludeManagedIdentityCredential = true
    })
);

// Create the outline agent
PersistentAgent agent = await agentsClient.Administration.CreateAgentAsync(
    model: config.Model,
    name: "outline-agent",
    instructions: """
        You are a helpful writing assistant.
        Given a title or topic, write a concise outline for a blog post: the sections and one line on each.
        """
);
Console.WriteLine($"Outline Agent created with ID: {agent.Id}");

// Define agent skills
var skills = new List<AgentSkill>
{
    new AgentSkill
    {
        Id = "generate_outline",
        Name = "Generate Outline",
        Description = "Generates an outline for a blog post based on a title",
        Tags = new List<string> { "outline" },
        Examples = new List<string> { "Can you give me an outline for this title?" }
    }
};

// Create agent card
var agentCard = new AgentCard
{
    Name = "AI Foundry Outline Agent",
    Description = "An intelligent outline generator agent powered by Foundry. I can help you outline your articles.",
    Url = $"http://{host}:{port}/",
    Version = "1.0.0",
    DefaultInputModes = new List<string> { "text" },
    DefaultOutputModes = new List<string> { "text" },
    Capabilities = new AgentCapabilities(),
    Skills = skills
};

// Build and run the application
builder.WebHost.UseUrls($"http://{host}:{port}");
var app = builder.Build();

// Health check endpoint
app.MapGet("/health", () => "AI Foundry Outline Agent is running!");

// Add A2A endpoints
var taskManager = new TaskManager
{
    OnAgentCardQuery = (_, _) => Task.FromResult(agentCard),
    OnMessageReceived = async (message, cancellationToken) =>
    {
        PersistentAgentThread thread = await agentsClient.Threads.CreateThreadAsync(cancellationToken: cancellationToken);
        await agentsClient.Messages.CreateMessageAsync(thread.Id, Azure.AI.Agents.Persistent.MessageRole.User,
            string.Concat(message.Message.Parts.OfType<TextPart>().Select(p => p.Text)), cancellationToken: cancellationToken);
        ThreadRun run = await agentsClient.Runs.CreateRunAsync(thread.Id, agent.Id, cancellationToken: cancellationToken);
        while (run.Status == RunStatus.Queued || run.Status == RunStatus.InProgress)
        {
            await Task.Delay(1000, cancellationToken);
            run = await agentsClient.Runs.GetRunAsync(thread.Id, run.Id, cancellationToken);
        }
        var reply = run.LastError?.Message ?? "";
        await foreach (var entry in agentsClient.Messages.GetMessagesAsync(thread.Id, order: ListSortOrder.Descending, cancellationToken: cancellationToken))
        {
            if (entry.Role != Azure.AI.Agents.Persistent.MessageRole.Agent)
                continue;
            reply = string.Concat(entry.ContentItems.OfType<MessageTextContent>().Select(c => c.Text));
            break;
        }
        return new AgentMessage
        {
            Role = A2A.MessageRole.Agent,
            MessageId = Guid.NewGuid().ToString(),
            Parts = new List<Part> { new TextPart { Text = reply } }
        };
    }
};
app.MapA2A(taskManager, "/");
app.MapWellKnownAgentCard(taskManager, "/");

Console.WriteLine($"Outline Agent starting on http://{host}:{port}");
app.Run();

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
