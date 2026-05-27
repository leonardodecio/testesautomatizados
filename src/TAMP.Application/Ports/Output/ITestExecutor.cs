using TAMP.Domain.Entities;
using TAMP.Domain.ValueObjects;

namespace TAMP.Application.Ports.Output;

/// <summary>
/// Port (Secondary Port - Output) for test execution via automation engine.
/// Abstracts the automation library (Playwright), allowing it to be swapped without changing domain logic.
/// Implementation: PlaywrightTestExecutor in TAMP.Infrastructure.
/// </summary>
public interface ITestExecutor
{
    /// <summary>
    /// Executes a complete test case.
    /// </summary>
    /// <param name="testCase">Test case to execute</param>
    /// <param name="mode">Execution mode (Headed or Headless)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Test execution with results</returns>
    Task<TestExecution> ExecuteAsync(
        TestCase testCase,
        ExecutionMode mode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a single test step.
    /// </summary>
    /// <param name="step">Step to execute</param>
    /// <param name="browserContext">Browser context (opaque type - implementation specific)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Step result</returns>
    Task<StepResult> ExecuteStepAsync(
        TestStep step,
        object browserContext,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates if the automation engine is ready.
    /// </summary>
    Task<bool> IsReadyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Initializes a shared browser context for scenario execution.
    /// This allows multiple test cases to share the same browser session.
    /// </summary>
    /// <param name="headless">Whether to run in headless mode</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Browser context handle</returns>
    Task<object> InitializeSharedContextAsync(bool headless, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a test case using an existing shared browser context.
    /// Used for scenario execution where multiple test cases share the same browser session.
    /// </summary>
    /// <param name="testCase">Test case to execute</param>
    /// <param name="sharedContext">Shared browser context from InitializeSharedContextAsync</param>
    /// <param name="mode">Execution mode</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Test execution with results</returns>
    Task<TestExecution> ExecuteWithSharedContextAsync(
        TestCase testCase,
        object sharedContext,
        ExecutionMode mode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cleanup and close the shared browser context.
    /// Should be called after all test cases in a scenario have completed.
    /// </summary>
    /// <param name="sharedContext">Browser context to cleanup</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task CleanupSharedContextAsync(object sharedContext, CancellationToken cancellationToken = default);
}
