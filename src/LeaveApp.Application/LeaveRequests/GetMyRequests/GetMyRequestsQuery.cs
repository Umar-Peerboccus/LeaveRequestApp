using MediatR;

namespace LeaveApp.Application.LeaveRequests.GetMyRequests;

/// <summary>The current user's own leave requests (requirement 4: only their own).</summary>
public record GetMyRequestsQuery : IRequest<IReadOnlyList<LeaveRequestDto>>;
