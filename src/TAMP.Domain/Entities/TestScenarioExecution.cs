using TAMP.Domain.Exceptions;
using TAMP.Domain.ValueObjects;

namespace TAMP.Domain.Entities;

/// <summary>
/// Entity: Represents an execution of a test scenario.
/// Tracks the execution of all test cases in the scenario.
/// </summary>
public class TestScenarioExecution : Entity
{
    private readonly List<int> _executedTestCaseIds = new();

    /// <summary>
    /// ID of the test scenario being executed.
    /// </summary>
    public int TestScenarioId { get; private set; }

    /// <summary>
    /// Current status of the execution.
    /// </summary>
    public TestStatus Status { get; private set; }

    /// <summary>
    /// When the execution started.
    /// </summary>
    public DateTime StartedAt { get; private set; }

    /// <summary>
    /// When the execution completed (if finished).
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Error message if execution failed.
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// IDs of test cases that have been executed.
    /// </summary>
    public IReadOnlyList<int> ExecutedTestCaseIds => _executedTestCaseIds.AsReadOnly();

    // Private constructor for EF Core
    private TestScenarioExecution() { }

    /// <summary>
    /// Factory method to create a new scenario execution.
    /// </summary>
    public static TestScenarioExecution Create(int testScenarioId)
    {
        if (testScenarioId <= 0)
            throw new DomainException("Invalid TestScenarioId");

        return new TestScenarioExecution
        {
            TestScenarioId = testScenarioId,
            Status = TestStatus.Pending,
            StartedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Marks the execution as started.
    /// </summary>
    public void Start()
    {
        if (Status != TestStatus.Pending)
            throw new DomainException("Execution has already started");

        Status = TestStatus.Running;
    }

    /// <summary>
    /// Records that a test case has been executed.
    /// </summary>
    public void RecordTestCaseExecution(int testCaseId)
    {
        if (!_executedTestCaseIds.Contains(testCaseId))
        {
            _executedTestCaseIds.Add(testCaseId);
        }
    }

    /// <summary>
    /// Marks the execution as completed successfully.
    /// </summary>
    public void Complete()
    {
        if (Status == TestStatus.Success || Status == TestStatus.Failed)
            throw new DomainException("Execution has already completed");

        Status = TestStatus.Success;
        CompletedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the execution as failed.
    /// Business Rule: Scenario stops immediately on first test case failure.
    /// </summary>
    public void Fail(string errorMessage)
    {
        if (Status == TestStatus.Success || Status == TestStatus.Failed)
            throw new DomainException("Execution has already completed");

        Status = TestStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }
}
