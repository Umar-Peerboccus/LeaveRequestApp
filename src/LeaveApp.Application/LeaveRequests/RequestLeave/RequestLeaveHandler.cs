using LeaveApp.Application.Abstractions;
using LeaveApp.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Application.LeaveRequests.RequestLeave;

public class RequestLeaveHandler(ICurrentUser currentUser,TimeProvider timeProvider,IHolidayCalendar holidayCalendar,IAppDbContextFactory dbFactory)
    : IRequestHandler<RequestLeaveCommand, RequestLeaveResult>
{
    public async Task<RequestLeaveResult> Handle(RequestLeaveCommand request, CancellationToken cancellationToken)
    {
        // 1. Who is asking? Always from ICurrentUser, never from the request
        if (currentUser.EmployeeId is not int employeeId)
            return RequestLeaveResult.Fail("You must be signed in to request leave.");

        // 2. Validate the period
        var now = timeProvider.GetLocalNow().DateTime;
        var today = DateOnly.FromDateTime(now);

        if (request.Start < today)
            return RequestLeaveResult.Fail("You cannot request leave in the past.");
        if (request.End < request.Start)
            return RequestLeaveResult.Fail("The end date cannot be before the start date.");
        if (request.Start.Year != request.End.Year)
            return RequestLeaveResult.Fail("The start and end date must be within the same year.");

        var days = WorkingDayCalculator.Count(request.Start, request.End, holidayCalendar.Holidays);
        if (days == 0)
            return RequestLeaveResult.Fail("The selected period contains no working days.");

        // 3. Check the balance: allowance minus pending + approved days of that year
        await using var db = await dbFactory.CreateAsync(cancellationToken);

        var allowance = await db.Employees
            .Where(e => e.Id == employeeId)
            .Select(e => (int?)e.AnnualAllowance)
            .FirstOrDefaultAsync(cancellationToken);
        if (allowance is null)
            return RequestLeaveResult.Fail("Employee not found.");

        var used = await LeaveBalance.UsedDaysAsync(db, employeeId, request.Start.Year, cancellationToken);
        var remaining = allowance.Value - used;

        if (days > remaining)
            return RequestLeaveResult.Fail($"Not enough leave: {days} day(s) requested, {remaining} left.");

        try
        {
            var leaveRequest = LeaveRequest.Create(employeeId, request.Start, request.End, days, request.Reason, now);
            db.LeaveRequests.Add(leaveRequest);
            await db.SaveChangesAsync(cancellationToken);

            return RequestLeaveResult.Ok(leaveRequest.Id, days);
        }
        catch (DomainException ex)
        {
            return RequestLeaveResult.Fail(ex.Message);
        }
    }
}
