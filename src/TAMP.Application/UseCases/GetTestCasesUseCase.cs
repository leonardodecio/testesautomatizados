using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Get all test cases with optional filters
/// </summary>
public class GetTestCasesUseCase
{
    private readonly ITestRepository _testRepository;

    public GetTestCasesUseCase(ITestRepository testRepository)
    {
        _testRepository = testRepository;
    }

    public async Task<IReadOnlyList<TestCase>> ExecuteAsync(
        int? systemId = null,
        bool? activeOnly = null,
        CancellationToken cancellationToken = default)
    {
        if (systemId.HasValue)
        {
            var cases = await _testRepository.GetBySystemAsync(systemId.Value, cancellationToken);
            if (activeOnly == true)
            {
                return cases.Where(tc => tc.IsActive).ToList();
            }
            return cases;
        }

        if (activeOnly == true)
        {
            return await _testRepository.GetAllActiveAsync(cancellationToken);
        }

        return await _testRepository.GetAllAsync(cancellationToken);
    }

    public async Task<TestCase?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _testRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<TestCase> SaveAsync(
        TestCase testCase,
        CancellationToken cancellationToken = default)
    {
        return await _testRepository.SaveAsync(testCase, cancellationToken);
    }
}
