using System.ComponentModel;
using System.Text.Json;
using HrMcpServer.Models;
using HrMcpServer.Resources;
using ModelContextProtocol.Extensions.Apps;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace HrMcpServer.Tools;

[McpServerToolType]
public class DirectoryTools(EmployeeStore store)
{
    [McpServerTool(Name = "show_employee_directory", ReadOnly = true)]
    [McpAppUi(ResourceUri = AppViews.DirectoryUri, Visibility = [McpUiToolVisibility.Model, McpUiToolVisibility.App])]
    [Description("Shows every employee as an interactive table inside the conversation. The user can sort by name, role or email and open a row to see skills and languages. Use this when the user wants to look at or browse the team. Call list_employees instead when only raw data is needed.")]
    public CallToolResult ShowEmployeeDirectory()
    {
        var employees = store.All()
            .Select(e => new
            {
                name = $"{e.FirstName} {e.LastName}",
                email = e.Email,
                role = e.CurrentRole,
                skills = e.Skills,
                languages = e.SpokenLanguages
            })
            .ToList();

        return new CallToolResult
        {
            Content = [new TextContentBlock { Text = $"{employees.Count} employees: {string.Join(", ", employees.Select(e => e.name))}." }],
            StructuredContent = JsonSerializer.SerializeToElement(new { employees }, new JsonSerializerOptions(JsonSerializerDefaults.Web))
        };
    }
}
