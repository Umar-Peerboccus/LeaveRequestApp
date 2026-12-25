using LeaveApp.Application.Abstractions;
using LeaveApp.Domain;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Application.LeaveRequests;

internal static class LeaveBalance
{
    public static Task<int> UsedDaysAsync(IAppDbContext db, int employeeId, int year, CancellationToken cancellationToken)
    {
        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);

        return db.LeaveRequests
            .Where(r => r.EmployeeId == employeeId
                     && r.Start >= yearStart && r.Start <= yearEnd
                     && (r.Status == LeaveStatus.Pending || r.Status == LeaveStatus.Approved))
            .SumAsync(r => r.Days, cancellationToken);
    }
}
