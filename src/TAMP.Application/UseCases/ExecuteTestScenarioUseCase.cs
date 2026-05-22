using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.Exceptions;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Execute a test scenario
/// Business Rules:
/// 1. Shares browser context between test cases
/// 2. Stops immediately on first failure
/// 3. Evidence stored in individual test case executions
/// </summary>
public class ExecuteTestScenarioUseCase
{
    private readonly ITestScenarioRepository _scenarioRepository;
    private readonly ITestRepository _testRepository;
    private readonly ITestExecutor _testExecutor;

    public ExecuteTestScenarioUseCase(
        ITestScenarioRepository scenarioRepository,
        ITestRepository testRepository,
        ITestExecutor testExecutor)
    {
        _scenarioRepository = scenarioRepository;
        _testRepository = testRepository;
        _testExecutor = testExecutor;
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

        try
        {
            // Execute test cases in order, sharing browser context
            var orderedTestCases = scenario.TestCases.OrderBy(tc => tc.ExecutionOrder).ToList();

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

                // Execute test case with shared context
                var testExecution = await _testExecutor.ExecuteAsync(
                    testCase,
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
            return scenarioExecution; // Retorna ao invés de lançar exceção
        }
    }
}
