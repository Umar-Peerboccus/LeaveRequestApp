using LeaveApp.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveApp.Infrastructure.Persistence;

/// <summary>Creates the SQLite database on first run and adds test users.</summary>
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var factory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await db.Database.EnsureCreatedAsync(cancellationToken);

        if (await db.Employees.AnyAsync(cancellationToken))
            return;

        // The manager first, so the employees can reference its generated Id
        var manager = Employee.CreateManager("Marie Manager", annualAllowance: 25);
        db.Employees.Add(manager);
        await db.SaveChangesAsync(cancellationToken);

        db.Employees.AddRange(
            Employee.CreateEmployee("Alice Martin", annualAllowance: 20, manager.Id),
            Employee.CreateEmployee("Bob Peeters", annualAllowance: 20, manager.Id),
            Employee.CreateEmployee("Charlie Dubois", annualAllowance: 2, manager.Id));
        await db.SaveChangesAsync(cancellationToken);
    }
}
