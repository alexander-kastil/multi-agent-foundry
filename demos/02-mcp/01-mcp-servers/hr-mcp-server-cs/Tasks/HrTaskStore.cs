using System.Collections.Concurrent;
using System.Text.Json;
using ModelContextProtocol.Extensions.Tasks;
using ModelContextProtocol.Protocol;

namespace HrMcpServer.Tasks;

public sealed class HrTaskStore : IMcpTaskStore
{
    private static readonly AsyncLocal<string?> Current = new();
    private readonly ConcurrentDictionary<string, TaskEntry> tasks = new();

    private sealed class TaskEntry
    {
        public McpTaskStatus Status = McpTaskStatus.Working;
        public string? Message;
        public DateTimeOffset Created = DateTimeOffset.UtcNow;
        public DateTimeOffset Updated = DateTimeOffset.UtcNow;
        public JsonElement? Result;
        public JsonElement? Error;
    }

    public event Action<InputResponseReceivedEventArgs>? InputResponseReceived
    {
        add { }
        remove { }
    }

    public string? CurrentTaskId => Current.Value;

    public Task<McpTaskInfo> CreateTaskAsync(CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid().ToString("N");
        var entry = new TaskEntry();
        tasks[id] = entry;
        Current.Value = id;
        return Task.FromResult(ToInfo(id, entry));
    }

    public Task<McpTaskInfo?> GetTaskAsync(string taskId, CancellationToken cancellationToken = default) =>
        Task.FromResult(tasks.TryGetValue(taskId, out var entry) ? ToInfo(taskId, entry) : null);

    public void SetStatusMessage(string message)
    {
        if (Current.Value is { } id && tasks.TryGetValue(id, out var entry))
        {
            entry.Message = message;
            entry.Updated = DateTimeOffset.UtcNow;
        }
    }

    public Task SetCompletedAsync(string taskId, JsonElement result, CancellationToken cancellationToken = default) =>
        Finish(taskId, McpTaskStatus.Completed, result, null);

    public Task SetFailedAsync(string taskId, JsonElement error, CancellationToken cancellationToken = default) =>
        Finish(taskId, McpTaskStatus.Failed, null, error);

    public Task<bool> SetCancelledAsync(string taskId, CancellationToken cancellationToken = default)
    {
        var found = tasks.ContainsKey(taskId);
        Finish(taskId, McpTaskStatus.Cancelled, null, null);
        return Task.FromResult(found);
    }

    public Task ResolveInputRequestsAsync(string taskId, IDictionary<string, InputResponse> inputResponses, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task SetInputRequestsAsync(string taskId, IDictionary<string, InputRequest> inputRequests, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    private Task Finish(string taskId, McpTaskStatus status, JsonElement? result, JsonElement? error)
    {
        if (tasks.TryGetValue(taskId, out var entry) && entry.Status == McpTaskStatus.Working)
        {
            entry.Status = status;
            entry.Result = result;
            entry.Error = error;
            entry.Updated = DateTimeOffset.UtcNow;
        }
        return Task.CompletedTask;
    }

    private static McpTaskInfo ToInfo(string id, TaskEntry entry) =>
        new(id, entry.Status, entry.Created, entry.Updated, TimeSpan.FromMinutes(10), 1000, entry.Message, entry.Result, entry.Error, null);
}
