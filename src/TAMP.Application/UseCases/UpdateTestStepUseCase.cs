using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Update a test step.
/// Application Service following Hexagonal Architecture.
/// </summary>
public class UpdateTestStepUseCase
{
    private readonly ITestRepository _testRepository;

    public UpdateTestStepUseCase(ITestRepository testRepository)
    {
        _testRepository = testRepository;
    }

    /// <summary>
    /// Updates a test step.
    /// </summary>
    /// <param name="testCaseId">Test case ID</param>
    /// <param name="stepId">Step ID to update</param>
    /// <param name="actionTypeId">New action type ID</param>
    /// <param name="elementId">New element ID (optional)</param>
    /// <param name="parametersJson">New parameters JSON (optional)</param>
    /// <param name="description">New description (optional)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated test case with all steps</returns>
    public async Task<TestCase> ExecuteAsync(
        int testCaseId,
        int stepId,
        int actionTypeId,
        int? elementId = null,
        string? parametersJson = null,
        string? description = null,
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

        // Update step properties
        step.UpdateActionTypeId(actionTypeId);
        step.UpdateElementId(elementId);
        step.UpdateParameters(parametersJson);
        step.UpdateDescription(description);

        await _testRepository.UpdateAsync(testCase, cancellationToken);

        return testCase;
    }
}
