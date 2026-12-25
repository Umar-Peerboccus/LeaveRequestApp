using MediatR;

namespace LeaveApp.Application.Employees.GetEmployees;

/// <summary>All employees, used by the user picker.</summary>
public record GetEmployeesQuery : IRequest<IReadOnlyList<EmployeeDto>>;
