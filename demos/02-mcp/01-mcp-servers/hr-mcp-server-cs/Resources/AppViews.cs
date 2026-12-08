using System.ComponentModel;
using ModelContextProtocol.Extensions.Apps;
using ModelContextProtocol.Server;

namespace HrMcpServer.Resources;

[McpServerResourceType]
public class AppViews
{
    public const string DirectoryUri = "ui://hr/employee-directory.html";
    public const string TimeOffUri = "ui://hr/time-off-form.html";

    [McpServerResource(UriTemplate = DirectoryUri, Name = "employee-directory", MimeType = McpApps.HtmlMimeType)]
    [Description("Interactive employee table for the show_employee_directory tool.")]
    public static string Directory() => Read("employee-directory.html");

    [McpServerResource(UriTemplate = TimeOffUri, Name = "time-off-form", MimeType = McpApps.HtmlMimeType)]
    [Description("Time off request form for the open_time_off_form tool.")]
    public static string TimeOff() => Read("time-off-form.html");

    private static string Read(string name)
    {
        using var stream = typeof(AppViews).Assembly.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
