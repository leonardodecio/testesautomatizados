using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Get test scenarios with optional filters
/// </summary>
public class GetTestScenariosUseCase
{
    private readonly ITestScenarioRepository _scenarioRepository;

    public GetTestScenariosUseCase(ITestScenarioRepository scenarioRepository)
    {
        _scenarioRepository = scenarioRepository;
    }

    public async Task<IReadOnlyList<TestScenario>> ExecuteAsync(
        int? systemId = null,
        bool? activeOnly = null,
        CancellationToken cancellationToken = default)
    {
        if (systemId.HasValue)
        {
            var scenarios = await _scenarioRepository.GetBySystemAsync(systemId.Value, cancellationToken);
            if (activeOnly == true)
            {
                return scenarios.Where(s => s.IsActive).ToList();
            }
            return scenarios;
        }

        if (activeOnly == true)
        {
            return await _scenarioRepository.GetAllActiveAsync(cancellationToken);
        }

        return await _scenarioRepository.GetAllAsync(cancellationToken);
    }

    public async Task<TestScenario?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _scenarioRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<TestScenario> SaveAsync(
        TestScenario scenario,
        CancellationToken cancellationToken = default)
    {
        return await _scenarioRepository.SaveAsync(scenario, cancellationToken);
    }
}
