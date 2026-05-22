using TAMP.Domain.Entities;

namespace TAMP.Application.Ports.Output;

/// <summary>
/// Port for page object persistence.
/// </summary>
public interface IPageObjectRepository
{
    Task<PageObject?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PageObject>> GetBySystemAsync(int systemId, CancellationToken cancellationToken = default);
    Task<PageObject> SaveAsync(PageObject pageObject, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
