using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TAMP.Infrastructure.Persistence;
using TAMP.Domain.Exceptions;
using TAMP.WebApi.DTOs;

namespace TAMP.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SystemsController : ControllerBase
{
    private readonly TampDbContext _context;
    private readonly ILogger<SystemsController> _logger;

    public SystemsController(TampDbContext context, ILogger<SystemsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<SystemDto>>> GetAll()
    {
        try
        {
            var systems = await _context.Systems
                .Include(s => s.TestCases)
                .Include(s => s.PageObjects)
                .Select(s => new SystemDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    BaseUrl = s.BaseUrl,
                    Environment = s.Environment,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    TestCaseCount = s.TestCases.Count,
                    PageObjectCount = s.PageObjects.Count
                })
                .ToListAsync();

            return Ok(systems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting systems");
            return StatusCode(500, new { message = "Error retrieving systems", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SystemDto>> GetById(int id)
    {
        try
        {
            var system = await _context.Systems
                .Include(s => s.TestCases)
                .Include(s => s.PageObjects)
                .Where(s => s.Id == id)
                .Select(s => new SystemDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    BaseUrl = s.BaseUrl,
                    Environment = s.Environment,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    TestCaseCount = s.TestCases.Count,
                    PageObjectCount = s.PageObjects.Count
                })
                .FirstOrDefaultAsync();

            if (system == null)
                return NotFound(new { message = $"System with ID {id} not found" });

            return Ok(system);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting system {Id}", id);
            return StatusCode(500, new { message = "Error retrieving system", error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<SystemDto>> Create([FromBody] CreateSystemRequest request)
    {
        try
        {
            var system = Domain.Entities.System.Create(
                request.Name,
                request.Description ?? string.Empty,
                request.BaseUrl,
                request.Environment
            );

            _context.Systems.Add(system);
            await _context.SaveChangesAsync();

            var dto = new SystemDto
            {
                Id = system.Id,
                Name = system.Name,
                Description = system.Description,
                BaseUrl = system.BaseUrl,
                Environment = system.Environment,
                IsActive = system.IsActive,
                CreatedAt = system.CreatedAt,
                UpdatedAt = system.UpdatedAt,
                TestCaseCount = 0,
                PageObjectCount = 0
            };

            return CreatedAtAction(nameof(GetById), new { id = system.Id }, dto);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating system");
            return StatusCode(500, new { message = "Error creating system", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SystemDto>> Update(int id, [FromBody] UpdateSystemRequest request)
    {
        try
        {
            var system = await _context.Systems.FindAsync(id);
            if (system == null)
                return NotFound(new { message = $"System with ID {id} not found" });

            system.Update(
                request.Name,
                request.Description ?? string.Empty,
                request.BaseUrl,
                request.Environment
            );

            await _context.SaveChangesAsync();

            var dto = new SystemDto
            {
                Id = system.Id,
                Name = system.Name,
                Description = system.Description,
                BaseUrl = system.BaseUrl,
                Environment = system.Environment,
                IsActive = system.IsActive,
                CreatedAt = system.CreatedAt,
                UpdatedAt = system.UpdatedAt,
                TestCaseCount = system.TestCases.Count,
                PageObjectCount = system.PageObjects.Count
            };

            return Ok(dto);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating system {Id}", id);
            return StatusCode(500, new { message = "Error updating system", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var system = await _context.Systems
                .Include(s => s.TestCases)
                .Include(s => s.PageObjects)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (system == null)
                return NotFound(new { message = $"System with ID {id} not found" });

            // Verificar se há test cases ou page objects associados
            if (system.TestCases.Any() || system.PageObjects.Any())
            {
                return BadRequest(new
                {
                    message = "Cannot delete system with associated test cases or page objects",
                    testCaseCount = system.TestCases.Count,
                    pageObjectCount = system.PageObjects.Count
                });
            }

            _context.Systems.Remove(system);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting system {Id}", id);
            return StatusCode(500, new { message = "Error deleting system", error = ex.Message });
        }
    }

    [HttpPatch("{id}/activate")]
    public async Task<ActionResult> Activate(int id)
    {
        try
        {
            var system = await _context.Systems.FindAsync(id);
            if (system == null)
                return NotFound(new { message = $"System with ID {id} not found" });

            system.Activate();
            await _context.SaveChangesAsync();

            return Ok(new { message = "System activated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating system {Id}", id);
            return StatusCode(500, new { message = "Error activating system", error = ex.Message });
        }
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(int id)
    {
        try
        {
            var system = await _context.Systems.FindAsync(id);
            if (system == null)
                return NotFound(new { message = $"System with ID {id} not found" });

            system.Deactivate();
            await _context.SaveChangesAsync();

            return Ok(new { message = "System deactivated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating system {Id}", id);
            return StatusCode(500, new { message = "Error deactivating system", error = ex.Message });
        }
    }
}
