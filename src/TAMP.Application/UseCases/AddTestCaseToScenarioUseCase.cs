using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.Exceptions;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Add a test case to a scenario
/// </summary>
public class AddTestCaseToScenarioUseCase
{
    private readonly ITestScenarioRepository _scenarioRepository;

    public AddTestCaseToScenarioUseCase(ITestScenarioRepository scenarioRepository)
    {
        _scenarioRepository = scenarioRepository;
    }

    public async Task<TestScenario> ExecuteAsync(
        int scenarioId,
        int testCaseId,
        int? executionOrder = null,
        CancellationToken cancellationToken = default)
    {
        var scenario = await _scenarioRepository.GetByIdAsync(scenarioId, cancellationToken);
        if (scenario == null)
            throw new DomainException($"Test scenario with ID {scenarioId} not found");

        // If no order specified, add at the end
        var order = executionOrder ?? (scenario.TestCases.Any() ? scenario.TestCases.Max(tc => tc.ExecutionOrder) + 1 : 1);

        scenario.AddTestCase(testCaseId, order);
        return await _scenarioRepository.SaveAsync(scenario, cancellationToken);
    }
}
