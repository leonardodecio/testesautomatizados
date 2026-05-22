using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Application.UseCases;

/// <summary>
/// Use Case: Manage page objects (CRUD operations).
/// </summary>
public class ManagePageObjectsUseCase
{
    private readonly IPageObjectRepository _repository;

    public ManagePageObjectsUseCase(IPageObjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<PageObject> CreateAsync(
        int systemId,
        string pageName,
        string description = "",
        string? url = null,
        CancellationToken cancellationToken = default)
    {
        var pageObject = PageObject.Create(systemId, pageName, description, url);
        return await _repository.SaveAsync(pageObject, cancellationToken);
    }

    public async Task<PageObject?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<PageObject>> GetBySystemAsync(int systemId, CancellationToken cancellationToken = default)
    {
        return await _repository.GetBySystemAsync(systemId, cancellationToken);
    }

    public async Task<PageObject> AddElementAsync(
        int pageObjectId,
        string elementName,
        string elementType,
        SelectorType selectorType,
        string selectorValue,
        int priority = 1,
        CancellationToken cancellationToken = default)
    {
        var pageObject = await _repository.GetByIdAsync(pageObjectId, cancellationToken)
            ?? throw new InvalidOperationException($"Page object {pageObjectId} not found");

        var element = Element.Create(pageObjectId, elementName, elementType);
        var strategy = SelectorStrategy.Create(selectorType, selectorValue, priority);
        element.AddStrategy(strategy);
        
        pageObject.AddElement(element);

        return await _repository.SaveAsync(pageObject, cancellationToken);
    }
}
