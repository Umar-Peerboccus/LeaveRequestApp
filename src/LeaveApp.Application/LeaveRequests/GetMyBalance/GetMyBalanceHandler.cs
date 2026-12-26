using LeaveApp.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Application.LeaveRequests.GetMyBalance;

public class GetMyBalanceHandler(ICurrentUser currentUser, IAppDbContextFactory dbFactory)
    : IRequestHandler<GetMyBalanceQuery, BalanceDto?>
{
    public async Task<BalanceDto?> Handle(GetMyBalanceQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.EmployeeId is not int employeeId)
            return null;

        await using var db = await dbFactory.CreateAsync(cancellationToken);

        var allowance = await db.Employees
            .Where(e => e.Id == employeeId)
            .Select(e => (int?)e.AnnualAllowance)
            .FirstOrDefaultAsync(cancellationToken);
        if (allowance is null)
            return null;

        // Same rule as RequestLeaveHandler, so what the user sees is what the server enforces
        var used = await LeaveBalance.UsedDaysAsync(db, employeeId, request.Year, cancellationToken);

        return new BalanceDto(request.Year, allowance.Value, used, allowance.Value - used);
    }
}
