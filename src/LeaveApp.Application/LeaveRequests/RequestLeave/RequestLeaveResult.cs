namespace LeaveApp.Application.LeaveRequests.RequestLeave;

public record RequestLeaveResult(bool Success, int? RequestId, int Days, string? Error)
{
    public static RequestLeaveResult Ok(int requestId, int days) => new(true, requestId, days, null);

    public static RequestLeaveResult Fail(string error) => new(false, null, 0, error);
}
