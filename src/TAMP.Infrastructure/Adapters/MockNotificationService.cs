using TAMP.Application.Ports.Output;

namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// MOCK implementation of INotificationService.
/// </summary>
public class MockNotificationService : INotificationService
{
    public Task NotifyExecutionStartedAsync(int executionId, int testCaseId, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[MOCK] Execution {executionId} started for test case {testCaseId}");
        return Task.CompletedTask;
    }

    public Task NotifyStepCompletedAsync(int executionId, int stepId, string status, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[MOCK] Step {stepId} completed with status {status}");
        return Task.CompletedTask;
    }

    public Task NotifyExecutionCompletedAsync(int executionId, string status, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[MOCK] Execution {executionId} completed with status {status}");
        return Task.CompletedTask;
    }

    public Task NotifyProgressAsync(int executionId, int currentStep, int totalSteps, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[MOCK] Progress: {currentStep}/{totalSteps}");
        return Task.CompletedTask;
    }
}
