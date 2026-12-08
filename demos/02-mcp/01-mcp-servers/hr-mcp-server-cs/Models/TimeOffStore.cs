namespace HrMcpServer.Models;

public record TimeOffRequest(string RequestId, string Email, string StartDate, int Days, string? Reason);

public class TimeOffStore
{
    private readonly List<TimeOffRequest> requests = [];

    public TimeOffRequest Add(string email, string startDate, int days, string? reason)
    {
        lock (requests)
        {
            var request = new TimeOffRequest($"T-{requests.Count + 1:0000}", email, startDate, days, reason);
            requests.Add(request);
            return request;
        }
    }
}
