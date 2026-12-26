using MediatR;

namespace LeaveApp.Application.LeaveRequests.GetMyBalance;

/// <summary>The current user's leave balance for a year (null when nobody is signed in).</summary>
public record GetMyBalanceQuery(int Year) : IRequest<BalanceDto?>;
