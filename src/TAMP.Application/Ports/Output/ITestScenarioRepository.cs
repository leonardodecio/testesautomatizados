using TAMP.Domain.Entities;

namespace TAMP.Application.Ports.Output;

/// <summary>
/// Repository interface for test scenarios (Port)
/// </summary>
public interface ITestScenarioRepository
{
    Task<TestScenario> SaveAsync(TestScenario scenario, CancellationToken cancellationToken = default);
    Task<TestScenario?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TestScenario>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TestScenario>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TestScenario>> GetBySystemAsync(int systemId, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
