using LeaveApp.Application.Abstractions;
using LeaveApp.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Application.LeaveRequests.GetMyRequests;

public class GetMyRequestsHandler(ICurrentUser currentUser, TimeProvider timeProvider, IAppDbContextFactory dbFactory)
    : IRequestHandler<GetMyRequestsQuery, IReadOnlyList<LeaveRequestDto>>
{
    public async Task<IReadOnlyList<LeaveRequestDto>> Handle(GetMyRequestsQuery request, CancellationToken cancellationToken)
    {
        // Filtered by the current user on the server, never by an id coming from the UI
        if (currentUser.EmployeeId is not int employeeId)
            return [];

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        await using var db = await dbFactory.CreateAsync(cancellationToken);

        return await db.LeaveRequests
            .Where(r => r.EmployeeId == employeeId)
            .OrderByDescending(r => r.Start)
            .ThenByDescending(r => r.Id)
            .Select(r => new LeaveRequestDto(
                r.Id,
                r.Start,
                r.End,
                r.Days,
                r.Reason,
                r.Status,
                // Same rule as LeaveRequest.CanBeCancelled, written out so EF can translate it to SQL
                (r.Status == LeaveStatus.Pending || r.Status == LeaveStatus.Approved) && r.Start > today))
            .ToListAsync(cancellationToken);
    }
}
