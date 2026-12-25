using LeaveApp.Application.Abstractions;
using LeaveApp.Application.Employees.GetEmployees;

namespace LeaveApp.Web.Services;

public class CurrentUserState : ICurrentUser
{
    public int? EmployeeId { get; private set; }
    public string? Name { get; private set; }
    public bool IsManager { get; private set; }

    public event Action? Changed;

    public void SignIn(EmployeeDto employee)
    {
        EmployeeId = employee.Id;
        Name = employee.Name;
        IsManager = employee.IsManager;
        Changed?.Invoke();
    }

    public void SignOut()
    {
        EmployeeId = null;
        Name = null;
        IsManager = false;
        Changed?.Invoke();
    }
}
