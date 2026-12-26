using LeaveApp.Application.Abstractions;
using LeaveApp.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Application.LeaveRequests.CancelLeaveRequest;

public class CancelLeaveRequestHandler(ICurrentUser currentUser, TimeProvider timeProvider, IAppDbContextFactory dbFactory)
    : IRequestHandler<CancelLeaveRequestCommand, CancelLeaveRequestResult>
{
    public async Task<CancelLeaveRequestResult> Handle(CancelLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.EmployeeId is not int employeeId)
            return CancelLeaveRequestResult.Fail("You must be signed in to cancel a request.");

        await using var db = await dbFactory.CreateAsync(cancellationToken);

        // Load the ENTITY (tracked, so SaveChanges sees the change), and only if it belongs to the current user.
        // Someone else's id simply isn't found: we don't reveal that it exists.
        var leaveRequest = await db.LeaveRequests
            .FirstOrDefaultAsync(r => r.Id == request.RequestId && r.EmployeeId == employeeId, cancellationToken);

        if (leaveRequest is null)
            return CancelLeaveRequestResult.Fail("Leave request not found.");

        try
        {
            // The rule (pending/approved only, before it starts) lives in the domain entity
            var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
            leaveRequest.Cancel(today);

            await db.SaveChangesAsync(cancellationToken);
            return CancelLeaveRequestResult.Ok();
        }
        catch (DomainException ex)
        {
            return CancelLeaveRequestResult.Fail(ex.Message);
        }
    }
}
