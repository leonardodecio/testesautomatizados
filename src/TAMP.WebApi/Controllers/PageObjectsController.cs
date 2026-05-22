using Microsoft.AspNetCore.Mvc;
using TAMP.Application.UseCases;
using TAMP.Domain.Entities;

namespace TAMP.WebApi.Controllers;

/// <summary>
/// API Controller for Page Object management.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PageObjectsController : ControllerBase
{
    private readonly ManagePageObjectsUseCase _useCase;
    private readonly ILogger<PageObjectsController> _logger;

    public PageObjectsController(
        ManagePageObjectsUseCase useCase,
        ILogger<PageObjectsController> logger)
    {
        _useCase = useCase;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new page object.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePageObjectRequest request)
    {
        try
        {
            var pageObject = await _useCase.CreateAsync(
                request.SystemId,
                request.PageName,
                request.Description,
                request.Url);

            return CreatedAtAction(nameof(GetById), new { id = pageObject.Id }, pageObject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating page object");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Gets a page object by ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var pageObject = await _useCase.GetByIdAsync(id);
        if (pageObject == null)
            return NotFound();

        return Ok(pageObject);
    }

    /// <summary>
    /// Gets all page objects for a system.
    /// </summary>
    [HttpGet("system/{systemId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBySystem(int systemId)
    {
        var pageObjects = await _useCase.GetBySystemAsync(systemId);
        return Ok(pageObjects);
    }

    /// <summary>
    /// Adds an element to a page object.
    /// </summary>
    [HttpPost("{id}/elements")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddElement(int id, [FromBody] AddElementRequest request)
    {
        try
        {
            var pageObject = await _useCase.AddElementAsync(
                id,
                request.ElementName,
                request.ElementType,
                request.SelectorType,
                request.SelectorValue,
                request.Priority);

            return Ok(pageObject);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding element to page object {PageObjectId}", id);
            return BadRequest(new { error = ex.Message });
        }
    }
}

/// <summary>
/// Request DTO for creating a page object.
/// </summary>
public record CreatePageObjectRequest(
    int SystemId,
    string PageName,
    string Description = "",
    string? Url = null);

/// <summary>
/// Request DTO for adding an element.
/// </summary>
public record AddElementRequest(
    string ElementName,
    string ElementType,
    SelectorType SelectorType,
    string SelectorValue,
    int Priority = 1);
