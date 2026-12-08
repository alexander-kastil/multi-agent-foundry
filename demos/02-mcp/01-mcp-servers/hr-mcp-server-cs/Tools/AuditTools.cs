using System.ComponentModel;
using HrMcpServer.Models;
using HrMcpServer.Tasks;
using ModelContextProtocol.Server;

namespace HrMcpServer.Tools;

public sealed record ProfileGap(string Email, string Missing);

[McpServerToolType]
public class AuditTools(EmployeeStore store, HrTaskStore taskStore)
{
    [McpServerTool(Name = "run_profile_audit", ReadOnly = true)]
    [Description("Audits every employee profile and returns the profiles with gaps as a list of email and missing items. A complete profile has at least 2 skills and 3 spoken languages. Clients that support MCP Tasks get a task at once and see the progress as 'checked n of m employees'; other clients wait for the list. Not for reading single profiles; use search_employees for that.")]
    public async Task<List<ProfileGap>> RunProfileAudit(CancellationToken cancellationToken = default)
    {
        var employees = store.All();
        var gaps = new List<ProfileGap>();
        for (var i = 0; i < employees.Count; i++)
        {
            var employee = employees[i];
            var missing = new List<string>();
            if (employee.Skills.Length < 2) missing.Add("skills");
            if (employee.SpokenLanguages.Length < 3) missing.Add("languages");
            if (missing.Count > 0) gaps.Add(new ProfileGap(employee.Email, string.Join(" and ", missing)));

            if (taskStore.CurrentTaskId is not null)
            {
                taskStore.SetStatusMessage($"checked {i + 1} of {employees.Count} employees");
                await Task.Delay(1500, cancellationToken);
            }
        }
        return gaps;
    }
}
