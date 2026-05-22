namespace TAMP.Domain.Entities;

public class TestExecutionStartedEvent : IDomainEvent
{
    public int ExecutionId { get; }
    public int TestCaseId { get; }
    public ValueObjects.ExecutionMode Mode { get; }
    public DateTime OccurredOn { get; }

    public TestExecutionStartedEvent(int executionId, int testCaseId, ValueObjects.ExecutionMode mode, DateTime occurredOn)
    {
        ExecutionId = executionId;
        TestCaseId = testCaseId;
        Mode = mode;
        OccurredOn = occurredOn;
    }
}
