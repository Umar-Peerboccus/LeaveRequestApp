using LeaveApp.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LeaveApp.Application.Employees.GetEmployees;

public class GetEmployeesHandler(IAppDbContextFactory dbFactory) : IRequestHandler<GetEmployeesQuery, IReadOnlyList<EmployeeDto>>
{
    public async Task<IReadOnlyList<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        await using var db = await dbFactory.CreateAsync(cancellationToken);

        return await db.Employees
            .OrderByDescending(e => e.IsManager)
            .ThenBy(e => e.Name)
            .Select(e => new EmployeeDto(
                e.Id,
                e.Name,
                e.IsManager,
                e.Manager != null ? e.Manager.Name : null))   // navigation → JOIN, no N+1
            .ToListAsync(cancellationToken);
    }
}
