using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.Exceptions;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Create a new test scenario
/// </summary>
public class CreateTestScenarioUseCase
{
    private readonly ITestScenarioRepository _scenarioRepository;

    public CreateTestScenarioUseCase(ITestScenarioRepository scenarioRepository)
    {
        _scenarioRepository = scenarioRepository;
    }

    public async Task<TestScenario> ExecuteAsync(
        string name,
        string description,
        int systemId,
        CancellationToken cancellationToken = default)
    {
        var scenario = TestScenario.Create(name, description, systemId);
        return await _scenarioRepository.SaveAsync(scenario, cancellationToken);
    }
}
