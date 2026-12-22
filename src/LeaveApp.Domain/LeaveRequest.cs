namespace LeaveApp.Domain;

/// <summary>
/// A leave request. The status flow is enforced here, so no UI or handler can bypass it:
/// Pending → Approved | Rejected, and Pending | Approved → Cancelled (before the leave starts).
/// </summary>
public class LeaveRequest
{
    public const int MaxReasonLength = 500;

    public int Id { get; private set; }
    public int EmployeeId { get; private set; }
    public Employee? Employee { get; private set; }

    public DateOnly Start { get; private set; }
    public DateOnly End { get; private set; }

    /// <summary>Working days counted at creation (weekends and public holidays excluded).</summary>
    public int Days { get; private set; }

    public string? Reason { get; private set; }
    public LeaveStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DecidedAt { get; private set; }

    private LeaveRequest() { }   // for EF Core

    public static LeaveRequest Create(int employeeId, DateOnly start, DateOnly end, int days, string? reason, DateTime now)
    {
        if (end < start)
            throw new DomainException("The end date can't be before the start date.");
        if (days <= 0)
            throw new DomainException("The selected period contains no working days.");

        var trimmedReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        if (trimmedReason?.Length > MaxReasonLength)
            throw new DomainException($"The reason can't be longer than {MaxReasonLength} characters.");

        return new LeaveRequest
        {
            EmployeeId = employeeId,
            Start = start,
            End = end,
            Days = days,
            Reason = trimmedReason,
            Status = LeaveStatus.Pending,
            CreatedAt = now
        };
    }

    /// <summary>True when the request uses the employee's balance (pending days are reserved).</summary>
    public bool CountsAgainstBalance => Status is LeaveStatus.Pending or LeaveStatus.Approved;

    public bool CanBeCancelled(DateOnly today) =>
        Status is LeaveStatus.Pending or LeaveStatus.Approved && Start > today;

    public void Approve(DateTime now)
    {
        EnsurePending();
        Status = LeaveStatus.Approved;
        DecidedAt = now;
    }

    public void Reject(DateTime now)
    {
        EnsurePending();
        Status = LeaveStatus.Rejected;
        DecidedAt = now;
    }

    public void Cancel(DateOnly today)
    {
        if (Status is not (LeaveStatus.Pending or LeaveStatus.Approved))
            throw new DomainException($"A {Status.ToString().ToLowerInvariant()} request can't be cancelled.");
        if (Start <= today)
            throw new DomainException("A request that has already started can't be cancelled.");

        Status = LeaveStatus.Cancelled;
    }

    private void EnsurePending()
    {
        if (Status != LeaveStatus.Pending)
            throw new DomainException($"This request is already {Status.ToString().ToLowerInvariant()}.");
    }
}
