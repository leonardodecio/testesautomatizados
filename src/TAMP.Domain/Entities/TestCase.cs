using TAMP.Domain.Exceptions;
using TAMP.Domain.ValueObjects;

namespace TAMP.Domain.Entities;

/// <summary>
/// Aggregate Root: Represents a test case with multiple test steps.
/// Contains all business logic related to test case management.
/// </summary>
public class TestCase : Entity
{
    private readonly List<TestStep> _steps = new();
    private readonly List<TestExecution> _executions = new();

    /// <summary>
    /// Name of the test case.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Description of what this test case validates.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// ID of the system being tested.
    /// </summary>
    public int SystemId { get; private set; }

    /// <summary>
    /// Whether this test case is active and can be executed.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Whether to run browser in headless mode (without UI).
    /// Default: true (headless)
    /// </summary>
    public bool IsHeadless { get; private set; }

    /// <summary>
    /// Type of test: "UI" for browser automation via Playwright, "API" for HTTP REST testing.
    /// Default: "UI" — preserves all existing behavior.
    /// </summary>
    public string TestType { get; private set; } = "UI";

    /// <summary>
    /// Optional test data set for data-driven testing.
    /// </summary>
    public int? TestDataSetId { get; private set; }

    /// <summary>
    /// When this test case was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// When this test case was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Steps that compose this test case (ordered by sequence).
    /// </summary>
    public IReadOnlyList<TestStep> Steps => _steps.AsReadOnly();

    /// <summary>
    /// Execution history for this test case.
    /// </summary>
    public IReadOnlyList<TestExecution> Executions => _executions.AsReadOnly();

    // Private constructor for EF Core
    private TestCase() { }

    /// <summary>
    /// Factory method to create a new test case.
    /// Enforces domain validation rules.
    /// </summary>
    /// <param name="name">Name of the test case</param>
    /// <param name="description">Description of what is being tested</param>
    /// <param name="systemId">ID of the system under test</param>
    /// <param name="isHeadless">Whether to run in headless mode (default: true)</param>
    /// <param name="testType">Test type: 'UI' or 'API' (default: 'UI')</param>
    /// <returns>A new TestCase instance</returns>
    /// <exception cref="DomainException">When validation rules are violated</exception>
    public static TestCase Create(string name, string description, int systemId,
        bool isHeadless = true, string testType = "UI")
    {
        // Validation: Name is required
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Test case name is required");

        // Validation: Name length
        if (name.Length > 200)
            throw new DomainException("Test case name cannot exceed 200 characters");

        // Validation: SystemId must be valid
        if (systemId <= 0)
            throw new DomainException("Invalid SystemId");

        var resolvedType = testType?.ToUpperInvariant() ?? "UI";
        if (resolvedType != "UI" && resolvedType != "API")
            throw new DomainException("TestType must be 'UI' or 'API'");

        return new TestCase
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            SystemId = systemId,
            IsActive = true,
            IsHeadless = isHeadless,
            TestType = resolvedType,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Adds a step to this test case.
    /// Steps are automatically ordered by sequence.
    /// </summary>
    /// <param name="step">The test step to add</param>
    /// <exception cref="DomainException">When validation fails</exception>
    public void AddStep(TestStep step)
    {
        if (step == null)
            throw new DomainException("Step cannot be null");

        // Business rule: Set sequence order based on current count
        step.SetSequenceOrder(_steps.Count + 1);
        
        _steps.Add(step);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes a step from this test case.
    /// Reorders remaining steps to maintain sequence.
    /// </summary>
    /// <param name="stepId">ID of the step to remove</param>
    public void RemoveStep(int stepId)
    {
        var step = _steps.FirstOrDefault(s => s.Id == stepId);
        if (step == null)
            throw new DomainException($"Step with ID {stepId} not found");

        _steps.Remove(step);
        
        // Reorder remaining steps
        for (int i = 0; i < _steps.Count; i++)
        {
            _steps[i].SetSequenceOrder(i + 1);
        }

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Associates a test data set with this test case for data-driven testing.
    /// </summary>
    /// <param name="testDataSetId">ID of the test data set</param>
    public void SetTestDataSet(int? testDataSetId)
    {
        TestDataSetId = testDataSetId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Starts a new execution of this test case.
    /// Creates a TestExecution entity and raises a domain event.
    /// </summary>
    /// <param name="mode">Execution mode (Headed or Headless)</param>
    /// <param name="browserType">Browser to use (chromium, firefox, webkit)</param>
    /// <returns>A new TestExecution instance</returns>
    /// <exception cref="DomainException">When business rules are violated</exception>
    public TestExecution StartExecution(ExecutionMode mode, string browserType)
    {
        // Business rule: Cannot execute inactive test case
        if (!IsActive)
            throw new DomainException("Cannot execute inactive test case");

        // Business rule: Test case must have at least one step
        if (!_steps.Any())
            throw new DomainException("Cannot execute test case with no steps");

        var execution = TestExecution.Create(this.Id, mode, browserType);
        _executions.Add(execution);

        // Raise domain event
        AddDomainEvent(new TestExecutionStartedEvent(execution.Id, this.Id, mode, DateTime.UtcNow));

        return execution;
    }

    /// <summary>
    /// Updates test case metadata.
    /// </summary>
    public void Update(string name, string description, bool? isHeadless = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Test case name is required");

        if (name.Length > 200)
            throw new DomainException("Test case name cannot exceed 200 characters");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        
        if (isHeadless.HasValue)
            IsHeadless = isHeadless.Value;
        
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the test type ("UI" or "API").
    /// </summary>
    public void UpdateTestType(string testType)
    {
        var resolved = testType?.ToUpperInvariant() ?? "UI";
        if (resolved != "UI" && resolved != "API")
            throw new DomainException("TestType must be 'UI' or 'API'");
        TestType = resolved;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this test case (soft delete pattern).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivates a previously deactivated test case.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
