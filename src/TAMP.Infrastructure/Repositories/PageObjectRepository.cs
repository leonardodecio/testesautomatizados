using Microsoft.EntityFrameworkCore;
using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Infrastructure.Persistence;

namespace TAMP.Infrastructure.Repositories;

/// <summary>
/// Repository for page object persistence.
/// </summary>
public class PageObjectRepository : IPageObjectRepository
{
    private readonly TampDbContext _context;

    public PageObjectRepository(TampDbContext context)
    {
        _context = context;
    }

    public async Task<PageObject?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.PageObjects
            .Include(po => po.Elements)
                .ThenInclude(e => e.Strategies.OrderBy(s => s.Priority))
            .FirstOrDefaultAsync(po => po.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<PageObject>> GetBySystemAsync(int systemId, CancellationToken cancellationToken = default)
    {
        return await _context.PageObjects
            .Include(po => po.Elements)
            .Where(po => po.SystemId == systemId)
            .OrderBy(po => po.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<PageObject> SaveAsync(PageObject pageObject, CancellationToken cancellationToken = default)
    {
        if (pageObject.Id == 0)
        {
            _context.PageObjects.Add(pageObject);
        }
        else
        {
            _context.PageObjects.Update(pageObject);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return pageObject;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var pageObject = await _context.PageObjects.FindAsync(new object[] { id }, cancellationToken);
        if (pageObject != null)
        {
            _context.PageObjects.Remove(pageObject);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
