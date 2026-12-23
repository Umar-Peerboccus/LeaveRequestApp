using LeaveApp.Application.Abstractions;
using LeaveApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Leave")
            ?? throw new InvalidOperationException("Connection string 'Leave' is missing.");

        services.AddDbContextFactory<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddSingleton<IAppDbContextFactory, AppDbContextFactory>();

        return services;
    }
}
