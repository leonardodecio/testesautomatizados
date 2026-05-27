using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Execute a test scenario
/// Business Rules:
/// 1. Shares execution context between test cases do mesmo tipo
/// 2. Stops immediately on first failure
/// 3. Evidence stored in individual test case executions
/// 4. Resolve executor (UI/API) por TestCase.TestType
/// </summary>
public class ExecuteTestScenarioUseCase
{
    private readonly ITestScenarioRepository _scenarioRepository;
    private readonly ITestRepository _testRepository;
    private readonly IServiceProvider _serviceProvider;

    public ExecuteTestScenarioUseCase(
        ITestScenarioRepository scenarioRepository,
        ITestRepository testRepository,
        IServiceProvider serviceProvider)
    {
        _scenarioRepository = scenarioRepository;
        _testRepository = testRepository;
        _serviceProvider = serviceProvider;
    }

    public async Task<TestScenarioExecution> ExecuteAsync(
        int scenarioId,
        CancellationToken cancellationToken = default)
    {
        var scenario = await _scenarioRepository.GetByIdAsync(scenarioId, cancellationToken);
        if (scenario == null)
            throw new DomainException($"Test scenario with ID {scenarioId} not found");

        var scenarioExecution = scenario.StartExecution();
        scenarioExecution.Start();

        await _scenarioRepository.SaveAsync(scenario, cancellationToken);

        object? sharedContext = null;
        ITestExecutor? sharedExecutor = null;

        try
        {
            // Get ordered test cases
            var orderedTestCases = scenario.TestCases.OrderBy(tc => tc.ExecutionOrder).ToList();

            if (orderedTestCases.Count == 0)
            {
                scenarioExecution.Complete();
                await _scenarioRepository.SaveAsync(scenario, cancellationToken);
                return scenarioExecution;
            }

            // Initialize shared browser context ONCE for all test cases
            // Use headless mode from the first test case (or default to headless)
            var firstTestCase = await _testRepository.GetByIdAsync(orderedTestCases[0].TestCaseId, cancellationToken);
            var isHeadless = firstTestCase?.IsHeadless ?? true;

            // Resolve executor pelo tipo do primeiro caso (UI ou API)
            var firstExecutorKey = firstTestCase?.TestType == "API" ? "API" : "UI";
            sharedExecutor = _serviceProvider.GetRequiredKeyedService<ITestExecutor>(firstExecutorKey);
            
            sharedContext = await sharedExecutor.InitializeSharedContextAsync(isHeadless, cancellationToken);

            // Execute each test case using the SHARED context
            foreach (var scenarioTestCase in orderedTestCases)
            {
                var testCase = await _testRepository.GetByIdAsync(scenarioTestCase.TestCaseId, cancellationToken);
                if (testCase == null)
                {
                    var errorMsg = $"Test case {scenarioTestCase.TestCaseId} not found";
                    scenarioExecution.Fail(errorMsg);
                    await _scenarioRepository.SaveAsync(scenario, cancellationToken);
                    return scenarioExecution;
                }

                // Execute test case with shared context (browser stays open between cases)
                var executorKey = testCase.TestType == "API" ? "API" : "UI";
                var executor = _serviceProvider.GetRequiredKeyedService<ITestExecutor>(executorKey);
                var testExecution = await executor.ExecuteWithSharedContextAsync(
                    testCase,
                    sharedContext,
                    testCase.IsHeadless ? Domain.ValueObjects.ExecutionMode.Headless : Domain.ValueObjects.ExecutionMode.Headed,
                    cancellationToken);

                scenarioExecution.RecordTestCaseExecution(testCase.Id);

                // Business Rule: Stop immediately on failure
                // Verifica se qualquer step falhou ou se o status geral é Failed
                var hasFailedSteps = testExecution.StepResults.Any(sr => sr.Status == Domain.ValueObjects.TestStatus.Failed);
                
                if (testExecution.Status == Domain.ValueObjects.TestStatus.Failed || hasFailedSteps)
                {
                    var errorMessage = testExecution.ErrorMessage ?? "One or more steps failed";
                    scenarioExecution.Fail($"Test case '{testCase.Name}' failed: {errorMessage}");
                    await _scenarioRepository.SaveAsync(scenario, cancellationToken);
                    return scenarioExecution;
                }
            }

            // All test cases passed
            scenarioExecution.Complete();
            await _scenarioRepository.SaveAsync(scenario, cancellationToken);
            return scenarioExecution;
        }
        catch (Exception ex)
        {
            scenarioExecution.Fail($"Scenario execution error: {ex.Message}");
            await _scenarioRepository.SaveAsync(scenario, cancellationToken);
            return scenarioExecution;
        }
        finally
        {
            // IMPORTANT: Always cleanup shared context to close the browser/http client
            if (sharedContext != null && sharedExecutor != null)
            {
                try
                {
                    await sharedExecutor.CleanupSharedContextAsync(sharedContext, cancellationToken);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error cleaning up shared context: {ex.Message}");
                }
            }
        }
    }
}
