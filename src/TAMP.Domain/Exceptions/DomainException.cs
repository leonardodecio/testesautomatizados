namespace TAMP.Domain.Exceptions;

/// <summary>
/// Exception thrown when a domain rule is violated.
/// Used to enforce business rules and invariants.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when an element cannot be found during test execution.
/// </summary>
public class ElementNotFoundException : DomainException
{
    public ElementNotFoundException(string message) : base(message)
    {
    }
}
