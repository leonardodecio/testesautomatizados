using TAMP.Domain.Exceptions;

namespace TAMP.Domain.Entities;

/// <summary>
/// Aggregate Root: Represents a test scenario that groups multiple test cases
/// for execution in a specific order.
/// </summary>
public class TestScenario : Entity
{
    private readonly List<TestScenarioTestCase> _testCases = new();
    private readonly List<TestScenarioExecution> _executions = new();

    /// <summary>
    /// Name of the test scenario.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Description of what this scenario validates.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// ID of the system being tested.
    /// </summary>
    public int SystemId { get; private set; }

    /// <summary>
    /// Whether this scenario is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// When this scenario was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// When this scenario was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Test cases that compose this scenario (ordered by execution order).
    /// </summary>
    public IReadOnlyList<TestScenarioTestCase> TestCases => _testCases.AsReadOnly();

    /// <summary>
    /// Execution history for this scenario.
    /// </summary>
    public IReadOnlyList<TestScenarioExecution> Executions => _executions.AsReadOnly();

    // Private constructor for EF Core
    private TestScenario() { }

    /// <summary>
    /// Factory method to create a new test scenario.
    /// </summary>
    public static TestScenario Create(string name, string description, int systemId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Test scenario name is required");

        if (name.Length > 200)
            throw new DomainException("Test scenario name cannot exceed 200 characters");

        if (systemId <= 0)
            throw new DomainException("Invalid SystemId");

        return new TestScenario
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            SystemId = systemId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Adds a test case to this scenario.
    /// </summary>
    public void AddTestCase(int testCaseId, int executionOrder)
    {
        if (testCaseId <= 0)
            throw new DomainException("Invalid TestCaseId");

        // Business rule: Cannot add duplicate test case
        if (_testCases.Any(tc => tc.TestCaseId == testCaseId))
            throw new DomainException($"Test case {testCaseId} is already in this scenario");

        var scenarioTestCase = TestScenarioTestCase.Create(this.Id, testCaseId, executionOrder);
        _testCases.Add(scenarioTestCase);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes a test case from this scenario.
    /// </summary>
    public void RemoveTestCase(int testCaseId)
    {
        var testCase = _testCases.FirstOrDefault(tc => tc.TestCaseId == testCaseId);
        if (testCase == null)
            throw new DomainException($"Test case {testCaseId} not found in this scenario");

        _testCases.Remove(testCase);
        
        // Reorder remaining test cases
        var orderedTestCases = _testCases.OrderBy(tc => tc.ExecutionOrder).ToList();
        for (int i = 0; i < orderedTestCases.Count; i++)
        {
            orderedTestCases[i].SetExecutionOrder(i + 1);
        }

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reorders test cases in the scenario.
    /// </summary>
    public void ReorderTestCases(List<int> orderedTestCaseIds)
    {
        if (orderedTestCaseIds.Count != _testCases.Count)
            throw new DomainException("All test cases must be included in reorder operation");

        for (int i = 0; i < orderedTestCaseIds.Count; i++)
        {
            var testCase = _testCases.FirstOrDefault(tc => tc.TestCaseId == orderedTestCaseIds[i]);
            if (testCase == null)
                throw new DomainException($"Test case {orderedTestCaseIds[i]} not found in scenario");

            testCase.SetExecutionOrder(i + 1);
        }

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Starts a new execution of this scenario.
    /// </summary>
    public TestScenarioExecution StartExecution()
    {
        // Business rule: Cannot execute inactive scenario
        if (!IsActive)
            throw new DomainException("Cannot execute inactive test scenario");

        // Business rule: Scenario must have at least one test case
        if (!_testCases.Any())
            throw new DomainException("Cannot execute scenario with no test cases");

        var execution = TestScenarioExecution.Create(this.Id);
        _executions.Add(execution);

        return execution;
    }

    /// <summary>
    /// Updates scenario metadata.
    /// </summary>
    public void Update(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Test scenario name is required");

        if (name.Length > 200)
            throw new DomainException("Test scenario name cannot exceed 200 characters");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this scenario.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivates this scenario.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
