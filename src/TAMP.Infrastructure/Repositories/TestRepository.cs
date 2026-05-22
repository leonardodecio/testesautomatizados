using Microsoft.EntityFrameworkCore;
using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Infrastructure.Persistence;

namespace TAMP.Infrastructure.Repositories;

/// <summary>
/// Adapter (Secondary Adapter - Output) implementing ITestRepository port.
/// Concrete implementation using Entity Framework Core.
/// </summary>
public class TestRepository : ITestRepository
{
    private readonly TampDbContext _context;

    public TestRepository(TampDbContext context)
    {
        _context = context;
    }

    public async Task<TestCase?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TestCases
            .Include(tc => tc.Steps.OrderBy(s => s.SequenceOrder))
                .ThenInclude(s => s.ActionType)
            .Include(tc => tc.Steps)
                .ThenInclude(s => s.Element)
            .Include(tc => tc.Executions)
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.TestStep)
            .Include(tc => tc.Executions)
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.Evidences)
            .FirstOrDefaultAsync(tc => tc.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<TestCase>> GetBySystemAsync(int systemId, CancellationToken cancellationToken = default)
    {
        return await _context.TestCases
            .Include(tc => tc.Steps.OrderBy(s => s.SequenceOrder))
            .Include(tc => tc.Executions.OrderByDescending(e => e.StartedAt).Take(1))
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.TestStep)
            .Include(tc => tc.Executions.OrderByDescending(e => e.StartedAt).Take(1))
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.Evidences)
            .Where(tc => tc.SystemId == systemId)
            .OrderBy(tc => tc.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TestCase>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TestCases
            .Include(tc => tc.Steps.OrderBy(s => s.SequenceOrder))
            .Include(tc => tc.Executions.OrderByDescending(e => e.StartedAt).Take(1))
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.TestStep)
            .Include(tc => tc.Executions.OrderByDescending(e => e.StartedAt).Take(1))
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.Evidences)
            .Where(tc => tc.IsActive)
            .OrderBy(tc => tc.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TestCase>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TestCases
            .Include(tc => tc.Steps.OrderBy(s => s.SequenceOrder))
            .Include(tc => tc.Executions.OrderByDescending(e => e.StartedAt))
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.TestStep)
            .Include(tc => tc.Executions.OrderByDescending(e => e.StartedAt))
                .ThenInclude(e => e.StepResults)
                    .ThenInclude(sr => sr.Evidences)
            .OrderBy(tc => tc.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<TestCase> SaveAsync(TestCase testCase, CancellationToken cancellationToken = default)
    {
        if (testCase.Id == 0)
        {
            // New entity - Add
            _context.TestCases.Add(testCase);
        }
        else
        {
            // Existing entity - Update
            _context.TestCases.Update(testCase);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return testCase;
    }

    public async Task<TestCase> UpdateAsync(TestCase testCase, CancellationToken cancellationToken = default)
    {
        _context.TestCases.Update(testCase);
        await _context.SaveChangesAsync(cancellationToken);
        return testCase;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var testCase = await _context.TestCases.FindAsync(new object[] { id }, cancellationToken);
        if (testCase != null)
        {
            _context.TestCases.Remove(testCase);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TestCases.AnyAsync(tc => tc.Id == id, cancellationToken);
    }
}
