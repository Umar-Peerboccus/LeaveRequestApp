using System.ComponentModel.DataAnnotations;
using LeaveApp.Domain;

namespace LeaveApp.Web.Models;

/// <summary>
/// What the form edits. A mutable class (EditForm binds to its properties) with input validation only;
/// business rules (balance, working days) are checked by the RequestLeave handler.
/// </summary>
public class RequestLeaveForm
{
    [Required(ErrorMessage = "Pick a start date.")]
    public DateOnly? Start { get; set; }

    [Required(ErrorMessage = "Pick an end date.")]
    public DateOnly? End { get; set; }

    [StringLength(LeaveRequest.MaxReasonLength, ErrorMessage = "The reason can't be longer than {1} characters.")]
    public string? Reason { get; set; }
}
