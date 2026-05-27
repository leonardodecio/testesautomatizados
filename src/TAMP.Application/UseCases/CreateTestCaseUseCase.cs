using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.Exceptions;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Create a new test case.
/// Validates input and delegates to domain entity factory methods.
/// </summary>
public class CreateTestCaseUseCase
{
    private readonly ITestRepository _testRepository;

    public CreateTestCaseUseCase(ITestRepository testRepository)
    {
        _testRepository = testRepository;
    }

    /// <summary>
    /// Creates a new test case.
    /// </summary>
    /// <param name="name">Test case name</param>
    /// <param name="description">Test case description</param>
    /// <param name="systemId">System ID</param>
    /// <param name="isHeadless">Whether to run in headless mode</param>
    /// <param name="testType">Test type: 'UI' or 'API' (default: 'UI')</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created test case</returns>
    public async Task<TestCase> ExecuteAsync(
        string name,
        string description,
        int systemId,
        bool isHeadless = true,
        string testType = "UI",
        CancellationToken cancellationToken = default)
    {
        // Domain validation through factory method
        var testCase = TestCase.Create(name, description, systemId, isHeadless, testType);

        // Persist
        return await _testRepository.SaveAsync(testCase, cancellationToken);
    }
}
