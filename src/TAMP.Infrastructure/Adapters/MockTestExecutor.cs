using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.ValueObjects;

namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// MOCK implementation of ITestExecutor.
/// This is a placeholder until Playwright executor is implemented.
/// </summary>
public class MockTestExecutor : ITestExecutor
{
    public Task<TestExecution> ExecuteAsync(TestCase testCase, ExecutionMode mode, CancellationToken cancellationToken = default)
    {
        // Create execution
        var execution = testCase.StartExecution(mode, "chromium");
        execution.Start();

        // Mock execution of each step
        foreach (var step in testCase.Steps)
        {
            var stepResult = StepResult.CreateSuccess(step.Id, DateTime.UtcNow, durationMs: 100);
            execution.AddStepResult(stepResult);
        }

        execution.MarkAsSuccess();

        return Task.FromResult(execution);
    }

    public Task<StepResult> ExecuteStepAsync(TestStep step, object browserContext, CancellationToken cancellationToken = default)
    {
        var result = StepResult.CreateSuccess(step.Id, DateTime.UtcNow, durationMs: 50);
        return Task.FromResult(result);
    }

    public Task<bool> IsReadyAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(true);
    }

    public Task<object> InitializeSharedContextAsync(bool headless, CancellationToken cancellationToken = default)
    {
        // Mock: return a dummy context object
        var mockContext = new { IsHeadless = headless, SessionId = Guid.NewGuid() };
        return Task.FromResult<object>(mockContext);
    }

    public Task<TestExecution> ExecuteWithSharedContextAsync(
        TestCase testCase,
        object sharedContext,
        ExecutionMode mode,
        CancellationToken cancellationToken = default)
    {
        // Mock: same as ExecuteAsync but using shared context
        var execution = testCase.StartExecution(mode, "chromium");
        execution.Start();

        foreach (var step in testCase.Steps)
        {
            var stepResult = StepResult.CreateSuccess(step.Id, DateTime.UtcNow, durationMs: 100);
            execution.AddStepResult(stepResult);
        }

        execution.MarkAsSuccess();

        return Task.FromResult(execution);
    }

    public Task CleanupSharedContextAsync(object sharedContext, CancellationToken cancellationToken = default)
    {
        // Mock: nothing to cleanup
        return Task.CompletedTask;
    }
}
