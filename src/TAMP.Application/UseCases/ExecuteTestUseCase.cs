using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Execute a test case.
/// Primary Port (Input) - Application Service following Clean Architecture.
/// Orchestrates test execution using secondary ports (ITestExecutor, IEvidenceCollector, INotificationService).
/// Resolve automaticamente o executor correto (UI = Playwright, API = ApiTestExecutor)
/// com base no TestCase.TestType.
/// </summary>
public class ExecuteTestUseCase
{
    private readonly ITestRepository _testRepository;
    private readonly IServiceProvider _serviceProvider;
    private readonly IEvidenceCollector _evidenceCollector;
    private readonly INotificationService _notificationService;

    public ExecuteTestUseCase(
        ITestRepository testRepository,
        IServiceProvider serviceProvider,
        IEvidenceCollector evidenceCollector,
        INotificationService notificationService)
    {
        _testRepository = testRepository;
        _serviceProvider = serviceProvider;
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

        // 5. Resolve executor correto: UI -> PlaywrightTestExecutor | API -> ApiTestExecutor
        var executorKey = testCase.TestType == "API" ? "API" : "UI";
        var executor = _serviceProvider.GetRequiredKeyedService<ITestExecutor>(executorKey);
        var result = await executor.ExecuteAsync(testCase, mode, cancellationToken);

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
