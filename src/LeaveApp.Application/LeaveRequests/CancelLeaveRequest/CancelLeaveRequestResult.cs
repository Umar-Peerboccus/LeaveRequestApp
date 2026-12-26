namespace LeaveApp.Application.LeaveRequests.CancelLeaveRequest;

public record CancelLeaveRequestResult(bool Success, string? Error)
{
    public static CancelLeaveRequestResult Ok() => new(true, null);

    public static CancelLeaveRequestResult Fail(string error) => new(false, error);
}
