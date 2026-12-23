using LeaveApp.Application.Abstractions;
using LeaveApp.Domain;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(employee =>
        {
            employee.HasKey(e => e.Id);
            employee.Property(e => e.Name).HasMaxLength(100).IsRequired();

            // Self-reference: an employee's manager is another employee
            employee.HasOne(e => e.Manager)
                    .WithMany()
                    .HasForeignKey(e => e.ManagerId)
                    .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(request =>
        {
            request.HasKey(r => r.Id);
            request.Property(r => r.Reason).HasMaxLength(LeaveRequest.MaxReasonLength);

            // Store the status as readable text ("Approved") instead of a number
            request.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            request.HasOne(r => r.Employee)
                   .WithMany(e => e.LeaveRequests)
                   .HasForeignKey(r => r.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            // The balance query filters on employee + status
            request.HasIndex(r => new { r.EmployeeId, r.Status });
        });
    }
}
