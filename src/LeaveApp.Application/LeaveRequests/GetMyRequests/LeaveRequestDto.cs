using LeaveApp.Domain;

namespace LeaveApp.Application.LeaveRequests.GetMyRequests;

public record LeaveRequestDto(
    int Id,
    DateOnly Start,
    DateOnly End,
    int Days,
    string? Reason,
    LeaveStatus Status,
    bool CanCancel);
