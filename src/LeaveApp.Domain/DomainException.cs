namespace LeaveApp.Domain;

/// <summary>Thrown when an operation would break a business rule (shown to the user as a friendly message).</summary>
public class DomainException(string message) : Exception(message);
