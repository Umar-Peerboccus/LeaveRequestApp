namespace LeaveApp.Application.Abstractions;

/// <summary>
/// Creates a short-lived database context per operation.
/// In Blazor Server a scoped DbContext would live for the whole circuit (browser tab)
/// and be shared by overlapping operations, so handlers create their own instead:
/// <c>await using var db = await factory.CreateAsync(ct);</c>
/// </summary>
public interface IAppDbContextFactory
{
    Task<IAppDbContext> CreateAsync(CancellationToken cancellationToken = default);
}
