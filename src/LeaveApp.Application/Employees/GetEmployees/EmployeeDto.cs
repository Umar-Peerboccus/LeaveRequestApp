namespace LeaveApp.Application.Employees.GetEmployees;

/// <summary>An employee as shown in the user picker.</summary>
public record EmployeeDto(int Id, string Name, bool IsManager, string? ManagerName);
