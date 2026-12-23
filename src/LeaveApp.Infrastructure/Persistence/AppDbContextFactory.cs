using LeaveApp.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Infrastructure.Persistence;

/// <summary>Adapts EF Core's IDbContextFactory to the Application's IAppDbContextFactory.</summary>
public class AppDbContextFactory(IDbContextFactory<AppDbContext> factory) : IAppDbContextFactory
{
    public async Task<IAppDbContext> CreateAsync(CancellationToken cancellationToken = default) =>
        await factory.CreateDbContextAsync(cancellationToken);
}
