using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Delete a test step.
/// Application Service following Hexagonal Architecture.
/// </summary>
public class DeleteTestStepUseCase
{
    private readonly ITestRepository _testRepository;

    public DeleteTestStepUseCase(ITestRepository testRepository)
    {
        _testRepository = testRepository;
    }

    /// <summary>
    /// Deletes a test step from a test case.
    /// </summary>
    /// <param name="testCaseId">Test case ID</param>
    /// <param name="stepId">Step ID to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated test case with remaining steps</returns>
    public async Task<TestCase> ExecuteAsync(
        int testCaseId,
        int stepId,
        CancellationToken cancellationToken = default)
    {
        var testCase = await _testRepository.GetByIdAsync(testCaseId, cancellationToken);
        
        if (testCase == null)
        {
            throw new InvalidOperationException($"Test case with ID {testCaseId} not found");
        }

        var step = testCase.Steps.FirstOrDefault(s => s.Id == stepId);
        
        if (step == null)
        {
            throw new InvalidOperationException($"Step with ID {stepId} not found in test case {testCaseId}");
        }

        testCase.RemoveStep(stepId);

        await _testRepository.UpdateAsync(testCase, cancellationToken);

        return testCase;
    }
}
