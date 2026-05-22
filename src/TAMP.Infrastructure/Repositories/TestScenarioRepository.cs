using Microsoft.EntityFrameworkCore;
using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Infrastructure.Persistence;

namespace TAMP.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for test scenarios (Adapter)
/// </summary>
public class TestScenarioRepository : ITestScenarioRepository
{
    private readonly TampDbContext _context;

    public TestScenarioRepository(TampDbContext context)
    {
        _context = context;
    }

    public async Task<TestScenario> SaveAsync(TestScenario scenario, CancellationToken cancellationToken = default)
    {
        if (scenario.Id == 0)
        {
            await _context.TestScenarios.AddAsync(scenario, cancellationToken);
        }
        else
        {
            _context.TestScenarios.Update(scenario);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return scenario;
    }

    public async Task<TestScenario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TestScenarios
            .Include(s => s.TestCases)
                .ThenInclude(stc => stc.TestCase)
                    .ThenInclude(tc => tc!.Steps)
            .Include(s => s.Executions)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<TestScenario>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TestScenarios
            .Include(s => s.TestCases)
                .ThenInclude(stc => stc.TestCase)
                    .ThenInclude(tc => tc!.Steps)
                        .ThenInclude(step => step.ActionType)
            .Include(s => s.TestCases)
                .ThenInclude(stc => stc.TestCase)
                    .ThenInclude(tc => tc!.Executions.OrderByDescending(e => e.StartedAt).Take(1))
                        .ThenInclude(e => e.StepResults)
            .Include(s => s.Executions)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TestScenario>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TestScenarios
            .Include(s => s.TestCases)
                .ThenInclude(stc => stc.TestCase)
                    .ThenInclude(tc => tc!.Steps)
                        .ThenInclude(step => step.ActionType)
            .Include(s => s.TestCases)
                .ThenInclude(stc => stc.TestCase)
                    .ThenInclude(tc => tc!.Executions.OrderByDescending(e => e.StartedAt).Take(1))
                        .ThenInclude(e => e.StepResults)
            .Include(s => s.Executions)
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TestScenario>> GetBySystemAsync(int systemId, CancellationToken cancellationToken = default)
    {
        return await _context.TestScenarios
            .Include(s => s.TestCases)
                .ThenInclude(stc => stc.TestCase)
                    .ThenInclude(tc => tc!.Steps)
                        .ThenInclude(step => step.ActionType)
            .Include(s => s.TestCases)
                .ThenInclude(stc => stc.TestCase)
                    .ThenInclude(tc => tc!.Executions.OrderByDescending(e => e.StartedAt).Take(1))
                        .ThenInclude(e => e.StepResults)
            .Include(s => s.Executions)
            .Where(s => s.SystemId == systemId)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var scenario = await _context.TestScenarios.FindAsync(new object[] { id }, cancellationToken);
        if (scenario != null)
        {
            _context.TestScenarios.Remove(scenario);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
