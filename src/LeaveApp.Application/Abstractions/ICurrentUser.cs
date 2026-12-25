namespace LeaveApp.Application.Abstractions;

public interface ICurrentUser
{
    int? EmployeeId { get; }
    string? Name { get; }
    bool IsManager { get; }
    bool IsSignedIn => EmployeeId is not null;
}
