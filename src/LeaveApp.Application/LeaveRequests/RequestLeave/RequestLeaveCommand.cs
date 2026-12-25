using MediatR;

namespace LeaveApp.Application.LeaveRequests.RequestLeave;

public record RequestLeaveCommand(DateOnly Start, DateOnly End, string? Reason) : IRequest<RequestLeaveResult>;
