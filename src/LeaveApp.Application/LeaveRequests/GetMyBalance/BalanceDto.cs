namespace LeaveApp.Application.LeaveRequests.GetMyBalance;

/// <summary>Leave balance of the current user for one year.</summary>
public record BalanceDto(int Year, int Allowance, int Used, int Remaining);
