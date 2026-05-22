using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Add a step to a test case.
/// </summary>
public class AddTestStepUseCase
{
    private readonly ITestRepository _testRepository;

    public AddTestStepUseCase(ITestRepository testRepository)
    {
        _testRepository = testRepository;
    }

    public async Task<TestCase> ExecuteAsync(
        int testCaseId,
        int actionTypeId,
        int? elementId = null,
        string? parametersJson = null,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var testCase = await _testRepository.GetByIdAsync(testCaseId, cancellationToken)
            ?? throw new InvalidOperationException($"Test case {testCaseId} not found");

        // Create step using factory method
        var step = TestStep.Create(testCaseId, elementId, actionTypeId, parametersJson, description);
        
        // Domain logic handles sequence ordering
        testCase.AddStep(step);

        return await _testRepository.SaveAsync(testCase, cancellationToken);
    }
}
