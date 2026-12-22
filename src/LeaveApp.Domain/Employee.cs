namespace LeaveApp.Domain;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public bool IsManager { get; private set; }

    /// <summary>The employee's manager; null for the manager themselves.</summary>
    public int? ManagerId { get; private set; }
    public Employee? Manager { get; private set; }

    /// <summary>Number of leave days per calendar year.</summary>
    public int AnnualAllowance { get; private set; }

    public ICollection<LeaveRequest> LeaveRequests { get; private set; } = new List<LeaveRequest>();

    private Employee() { }   // for EF Core

    public static Employee CreateManager(string name, int annualAllowance) =>
        Create(name, annualAllowance, isManager: true, managerId: null);

    public static Employee CreateEmployee(string name, int annualAllowance, int managerId) =>
        Create(name, annualAllowance, isManager: false, managerId);

    private static Employee Create(string name, int annualAllowance, bool isManager, int? managerId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("An employee needs a name.");
        if (annualAllowance < 0)
            throw new DomainException("The annual allowance can't be negative.");

        return new Employee
        {
            Name = name.Trim(),
            AnnualAllowance = annualAllowance,
            IsManager = isManager,
            ManagerId = managerId
        };
    }
}
