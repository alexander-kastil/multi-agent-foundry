using System.ComponentModel;
using System.Text.Json;
using HrMcpServer.Models;
using HrMcpServer.Resources;
using ModelContextProtocol.Extensions.Apps;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace HrMcpServer.Tools;

[McpServerToolType]
public class TimeOffTools(EmployeeStore employees, TimeOffStore timeOff)
{
    private const string ApprovalKey = "approval";
    private const int MaxDaysWithoutApproval = 5;
    private static readonly JsonSerializerOptions Camel = new(JsonSerializerDefaults.Web);

    [McpServerTool(Name = "open_time_off_form")]
    [McpAppUi(ResourceUri = AppViews.TimeOffUri, Visibility = [McpUiToolVisibility.Model, McpUiToolVisibility.App])]
    [Description("Opens the time off form: an interactive form with an employee picker, a first day and a number of days. Call this when the user wants to enter or submit a time off request. Not for reading employees; use list_employees for that.")]
    public CallToolResult OpenTimeOffForm()
    {
        var people = employees.All().Select(e => new { email = e.Email, name = $"{e.FirstName} {e.LastName}" }).ToList();
        return new CallToolResult
        {
            Content = [new TextContentBlock { Text = $"Time off form opened for {people.Count} employees. Waiting for the user to submit." }],
            StructuredContent = JsonSerializer.SerializeToElement(new { employees = people }, Camel)
        };
    }

    [McpServerTool(Name = "submit_time_off")]
    [Description("Records a time off request. More than 5 days need a manager approval: when the client supports elicitation, the user is asked for a reason and a confirmation first, and without the confirmation nothing is booked. Returns the request id.")]
    public async Task<CallToolResult> SubmitTimeOff(
        McpServer server,
        RequestContext<CallToolRequestParams> context,
        [Description("Email of the employee who takes time off")] string email,
        [Description("First day of the time off as yyyy-MM-dd")] string startDate,
        [Description("Number of working days")] int days)
    {
        if (employees.Find(email) is null)
            return new CallToolResult { IsError = true, Content = [new TextContentBlock { Text = $"Employee {email} not found" }] };

        string? reason = null;
        if (days > MaxDaysWithoutApproval && server.ClientCapabilities?.Elicitation?.Form is not null)
        {
            var answer = await AskAsync(server, context, BuildApprovalForm(email, days));
            var approved = answer.Action == "accept"
                && answer.Content is not null
                && answer.Content.TryGetValue("approve", out var approve)
                && approve.ValueKind == JsonValueKind.True;
            if (!approved)
                return new CallToolResult { Content = [new TextContentBlock { Text = "Nothing booked: the manager did not approve the request." }] };
            reason = answer.Content!.TryGetValue("reason", out var text) ? text.GetString() : null;
        }

        var request = timeOff.Add(email, startDate, days, reason);
        return new CallToolResult
        {
            Content = [new TextContentBlock { Text = $"Time off {request.RequestId} booked for {email}: {days} days from {startDate}." }],
            StructuredContent = JsonSerializer.SerializeToElement(request, Camel)
        };
    }

    private static async Task<ElicitResult> AskAsync(McpServer server, RequestContext<CallToolRequestParams> context, ElicitRequestParams form)
    {
        if (context.Params?.InputResponses is { } responses && responses.TryGetValue(ApprovalKey, out var response))
            return response.Deserialize(InputResponse.ElicitResultJsonTypeInfo)!;

        if (server.IsMrtrSupported)
            throw new InputRequiredException(
                new Dictionary<string, InputRequest> { [ApprovalKey] = InputRequest.ForElicitation(form) },
                ApprovalKey);

        return await server.ElicitAsync(form);
    }

    private static ElicitRequestParams BuildApprovalForm(string email, int days)
    {
        var schema = new ElicitRequestParams.RequestSchema();
        schema.Properties["reason"] = new ElicitRequestParams.StringSchema
        {
            Title = "Reason",
            Description = "Why the manager approves more than 5 days."
        };
        schema.Properties["approve"] = new ElicitRequestParams.BooleanSchema
        {
            Title = "Approve the request",
            Default = false
        };
        schema.Required = ["reason", "approve"];
        return new ElicitRequestParams
        {
            Message = $"{email} asks for {days} days off, which needs a manager approval.",
            RequestedSchema = schema
        };
    }
}
