using LeaveApp.Domain;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Application.Abstractions;

/// <summary>
/// What the use cases need from the database. Implemented by Infrastructure (EF Core + SQLite).
/// Exposing DbSet keeps LINQ projections simple; a pragmatic Clean Architecture trade-off
/// compared to one repository per entity.
/// </summary>
public interface IAppDbContext : IAsyncDisposable
{
    DbSet<Employee> Employees { get; }
    DbSet<LeaveRequest> LeaveRequests { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
