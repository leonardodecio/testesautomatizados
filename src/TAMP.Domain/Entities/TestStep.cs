using TAMP.Domain.Exceptions;
using TAMP.Domain.ValueObjects;

namespace TAMP.Domain.Entities;

/// <summary>
/// Represents a single step in a test case.
/// Each step executes one action on a specific element.
/// </summary>
public class TestStep : Entity
{
    /// <summary>
    /// ID of the test case this step belongs to.
    /// </summary>
    public int TestCaseId { get; private set; }

    /// <summary>
    /// ID of the element this step interacts with.
    /// Null if this is a navigation or custom script step.
    /// </summary>
    public int? ElementId { get; private set; }

    /// <summary>
    /// ID of the action to perform (Click, Fill, Navigate, etc.).
    /// </summary>
    public int ActionTypeId { get; private set; }

    /// <summary>
    /// ID of a composite action if this step executes a reusable sequence.
    /// Mutually exclusive with ElementId and ActionTypeId.
    /// </summary>
    public int? CompositeActionId { get; private set; }

    /// <summary>
    /// Order in which this step executes within the test case.
    /// </summary>
    public int SequenceOrder { get; private set; }

    /// <summary>
    /// Parameters for this step (JSON serialized).
    /// Examples: { "value": "admin" } for Fill, { "url": "/login" } for Navigate
    /// </summary>
    public string? Parameters { get; private set; }

    /// <summary>
    /// Optional description for documentation purposes.
    /// </summary>
    public string? Description { get; private set; }

    // Navigation properties
    public Element? Element { get; private set; }
    public ActionType? ActionType { get; private set; }

    // Private constructor for EF Core
    private TestStep() { }

    /// <summary>
    /// Factory method to create a new test step.
    /// </summary>
    public static TestStep Create(
        int testCaseId,
        int? elementId,
        int actionTypeId,
        string? parameters = null,
        string? description = null)
    {
        if (testCaseId <= 0)
            throw new DomainException("Invalid TestCaseId");

        if (actionTypeId <= 0)
            throw new DomainException("Invalid ActionTypeId");

        return new TestStep
        {
            TestCaseId = testCaseId,
            ElementId = elementId,
            ActionTypeId = actionTypeId,
            Parameters = parameters,
            Description = description
        };
    }

    /// <summary>
    /// Factory method to create a composite action step.
    /// </summary>
    public static TestStep CreateComposite(
        int testCaseId,
        int compositeActionId,
        string? description = null)
    {
        if (testCaseId <= 0)
            throw new DomainException("Invalid TestCaseId");

        if (compositeActionId <= 0)
            throw new DomainException("Invalid CompositeActionId");

        return new TestStep
        {
            TestCaseId = testCaseId,
            CompositeActionId = compositeActionId,
            Description = description
        };
    }

    /// <summary>
    /// Sets the sequence order for this step.
    /// Called internally by TestCase when managing step order.
    /// </summary>
    internal void SetSequenceOrder(int order)
    {
        if (order <= 0)
            throw new DomainException("Sequence order must be positive");

        SequenceOrder = order;
    }

    /// <summary>
    /// Updates the sequence order for this step.
    /// Used for reordering steps in a test case.
    /// </summary>
    public void UpdateSequenceOrder(int order)
    {
        if (order <= 0)
            throw new DomainException("Sequence order must be positive");

        SequenceOrder = order;
    }

    /// <summary>
    /// Updates step parameters.
    /// </summary>
    public void UpdateParameters(string? parameters)
    {
        Parameters = parameters;
    }

    /// <summary>
    /// Updates step description.
    /// </summary>
    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    /// <summary>
    /// Updates action type ID.
    /// </summary>
    public void UpdateActionTypeId(int actionTypeId)
    {
        if (actionTypeId <= 0)
            throw new DomainException("Invalid ActionTypeId");
        
        ActionTypeId = actionTypeId;
    }

    /// <summary>
    /// Updates element ID.
    /// </summary>
    public void UpdateElementId(int? elementId)
    {
        ElementId = elementId;
    }
}
