using TAMP.Domain.Entities;

namespace TAMP.Application.Ports.Output;

/// <summary>
/// Port (Secondary Port - Output) for test case persistence.
/// Abstracts data access, allowing the domain to remain independent of database technology.
/// Implementation: TestRepository in TAMP.Infrastructure using EF Core.
/// </summary>
public interface ITestRepository
{
    /// <summary>
    /// Gets a test case by ID including its steps and related entities.
    /// </summary>
    /// <param name="id">Test case ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Test case or null if not found</returns>
    Task<TestCase?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all test cases for a specific system.
    /// </summary>
    /// <param name="systemId">System ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of test cases</returns>
    Task<IReadOnlyList<TestCase>> GetBySystemAsync(int systemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active test cases.
    /// </summary>
    Task<IReadOnlyList<TestCase>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all test cases (active and inactive).
    /// </summary>
    Task<IReadOnlyList<TestCase>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a test case (insert or update).
    /// </summary>
    /// <param name="testCase">Test case to save</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Saved test case with generated ID</returns>
    Task<TestCase> SaveAsync(TestCase testCase, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing test case.
    /// </summary>
    /// <param name="testCase">Test case to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated test case</returns>
    Task<TestCase> UpdateAsync(TestCase testCase, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a test case (hard delete).
    /// </summary>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a test case exists.
    /// </summary>
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
