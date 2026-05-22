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
}
