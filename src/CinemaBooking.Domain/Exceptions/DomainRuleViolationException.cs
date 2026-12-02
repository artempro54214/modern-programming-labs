namespace CinemaBooking.Domain.Exceptions;

public class DomainRuleViolationException : InvalidOperationException
{
    public string RuleName { get; }

    public DomainRuleViolationException(string ruleName, string message)
        : base(message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleName);
        RuleName = ruleName;
    }

    public DomainRuleViolationException(string ruleName, string message, Exception innerException)
        : base(message, innerException)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleName);
        RuleName = ruleName;
    }
}
