using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.ValueObjects;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Execute a test case.
/// Primary Port (Input) - Application Service following Clean Architecture.
/// Orchestrates test execution using secondary ports (ITestExecutor, IEvidenceCollector, INotificationService).
/// </summary>
public class ExecuteTestUseCase
{
    private readonly ITestRepository _testRepository;
    private readonly ITestExecutor _testExecutor;
    private readonly IEvidenceCollector _evidenceCollector;
    private readonly INotificationService _notificationService;

    public ExecuteTestUseCase(
        ITestRepository testRepository,
        ITestExecutor testExecutor,
        IEvidenceCollector evidenceCollector,
        INotificationService notificationService)
    {
        _testRepository = testRepository;
        _testExecutor = testExecutor;
        _evidenceCollector = evidenceCollector;
        _notificationService = notificationService;
    }

    /// <summary>
    /// Executes a test case and returns the execution result.
    /// </summary>
    /// <param name="testCaseId">Test case ID</param>
    /// <param name="mode">Execution mode (Headed or Headless)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Test execution with results and evidence</returns>
    public async Task<TestExecution> ExecuteAsync(
        int testCaseId,
        ExecutionMode mode,
        CancellationToken cancellationToken = default)
    {
        // 1. Load test case
        var testCase = await _testRepository.GetByIdAsync(testCaseId, cancellationToken)
            ?? throw new InvalidOperationException($"Test case {testCaseId} not found");

        // 2. Validate test case is active
        if (!testCase.IsActive)
        {
            throw new InvalidOperationException($"Test case {testCaseId} is not active");
        }

        // 3. Start execution (domain logic)
        var execution = testCase.StartExecution(mode, "chromium");

        // 4. Notify execution started
        await _notificationService.NotifyExecutionStartedAsync(
            execution.Id,
            testCaseId,
            cancellationToken);

        // 5. Execute via automation engine (Playwright)
        var result = await _testExecutor.ExecuteAsync(testCase, mode, cancellationToken);

        // 6. Save execution to database (TestCase already has execution in _executions)
        await _testRepository.SaveAsync(testCase, cancellationToken);

        // 7. Notify execution completed
        await _notificationService.NotifyExecutionCompletedAsync(
            result.Id,
            result.Status.ToString(),
            cancellationToken);

        return result;
    }
}
