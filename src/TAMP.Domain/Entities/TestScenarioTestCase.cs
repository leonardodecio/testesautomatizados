using TAMP.Domain.Exceptions;

namespace TAMP.Domain.Entities;

/// <summary>
/// Entity: Represents the association between a test scenario and a test case.
/// </summary>
public class TestScenarioTestCase : Entity
{
    /// <summary>
    /// ID of the test scenario.
    /// </summary>
    public int TestScenarioId { get; private set; }

    /// <summary>
    /// ID of the test case.
    /// </summary>
    public int TestCaseId { get; private set; }

    /// <summary>
    /// Order in which this test case should be executed within the scenario.
    /// </summary>
    public int ExecutionOrder { get; private set; }

    /// <summary>
    /// When this association was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Navigation property to the test case.
    /// </summary>
    public TestCase? TestCase { get; private set; }

    /// <summary>
    /// Navigation property to the test scenario.
    /// </summary>
    public TestScenario? TestScenario { get; private set; }

    // Private constructor for EF Core
    private TestScenarioTestCase() { }

    /// <summary>
    /// Factory method to create a new association.
    /// </summary>
    public static TestScenarioTestCase Create(int testScenarioId, int testCaseId, int executionOrder)
    {
        if (testScenarioId <= 0)
            throw new DomainException("Invalid TestScenarioId");

        if (testCaseId <= 0)
            throw new DomainException("Invalid TestCaseId");

        if (executionOrder <= 0)
            throw new DomainException("ExecutionOrder must be greater than 0");

        return new TestScenarioTestCase
        {
            TestScenarioId = testScenarioId,
            TestCaseId = testCaseId,
            ExecutionOrder = executionOrder,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Updates the execution order.
    /// </summary>
    public void SetExecutionOrder(int order)
    {
        if (order <= 0)
            throw new DomainException("ExecutionOrder must be greater than 0");

        ExecutionOrder = order;
    }
}
