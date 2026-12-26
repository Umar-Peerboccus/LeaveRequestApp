using MediatR;

namespace LeaveApp.Application.LeaveRequests.CancelLeaveRequest;

/// <summary>The current user cancels one of their own requests.</summary>
public record CancelLeaveRequestCommand(int RequestId) : IRequest<CancelLeaveRequestResult>;
