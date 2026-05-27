using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TAMP.Application.UseCases;
using TAMP.Domain.ValueObjects;
using TAMP.Infrastructure.Persistence;

namespace TAMP.WebApi.Controllers;

/// <summary>
/// API Controller for Test Case management.
/// Primary Adapter (Input) - HTTP entry point following Hexagonal Architecture.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TestCasesController : ControllerBase
{
    private readonly CreateTestCaseUseCase _createTestCaseUseCase;
    private readonly AddTestStepUseCase _addTestStepUseCase;
    private readonly UpdateTestStepUseCase _updateTestStepUseCase;
    private readonly DeleteTestStepUseCase _deleteTestStepUseCase;
    private readonly ExecuteTestUseCase _executeTestUseCase;
    private readonly GetTestCasesUseCase _getTestCasesUseCase;
    private readonly TampDbContext _context;
    private readonly ILogger<TestCasesController> _logger;

    public TestCasesController(
        CreateTestCaseUseCase createTestCaseUseCase,
        AddTestStepUseCase addTestStepUseCase,
        UpdateTestStepUseCase updateTestStepUseCase,
        DeleteTestStepUseCase deleteTestStepUseCase,
        ExecuteTestUseCase executeTestUseCase,
        GetTestCasesUseCase getTestCasesUseCase,
        TampDbContext context,
        ILogger<TestCasesController> logger)
    {
        _createTestCaseUseCase = createTestCaseUseCase;
        _addTestStepUseCase = addTestStepUseCase;
        _updateTestStepUseCase = updateTestStepUseCase;
        _deleteTestStepUseCase = deleteTestStepUseCase;
        _executeTestUseCase = executeTestUseCase;
        _getTestCasesUseCase = getTestCasesUseCase;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new test case.
    /// </summary>
    /// <param name="request">Test case creation request</param>
    /// <returns>Created test case</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTestCaseRequest request)
    {
        try
        {
            var testCase = await _createTestCaseUseCase.ExecuteAsync(
                request.Name,
                request.Description,
                request.SystemId,
                request.IsHeadless,
                request.TestType);

            return CreatedAtAction(nameof(GetById), new { id = testCase.Id }, testCase);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating test case");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing test case.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTestCaseRequest request)
    {
        try
        {
            var testCase = await _getTestCasesUseCase.GetByIdAsync(id);
            if (testCase == null)
            {
                return NotFound(new { error = $"Test case with ID {id} not found" });
            }

            testCase.Update(request.Name, request.Description, request.IsHeadless);
            await _getTestCasesUseCase.SaveAsync(testCase);

            return Ok(testCase);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating test case {TestCaseId}", id);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Adds a step to an existing test case.
    /// </summary>
    [HttpPost("{id}/steps")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddStep(int id, [FromBody] AddTestStepRequest request)
    {
        try
        {
            var testCase = await _addTestStepUseCase.ExecuteAsync(
                id,
                request.ActionTypeId,
                request.ElementId,
                request.ParametersJson,
                request.Description);

            return Ok(testCase);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding step to test case {TestCaseId}", id);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing test step.
    /// </summary>
    [HttpPut("{testCaseId}/steps/{stepId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStep(int testCaseId, int stepId, [FromBody] UpdateTestStepRequest request)
    {
        try
        {
            var testCase = await _updateTestStepUseCase.ExecuteAsync(
                testCaseId,
                stepId,
                request.ActionTypeId,
                request.ElementId,
                request.ParametersJson,
                request.Description);

            return Ok(testCase);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating step {StepId} in test case {TestCaseId}", stepId, testCaseId);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Deletes a test step.
    /// </summary>
    [HttpDelete("{testCaseId}/steps/{stepId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStep(int testCaseId, int stepId)
    {
        try
        {
            var testCase = await _deleteTestStepUseCase.ExecuteAsync(testCaseId, stepId);
            return Ok(testCase);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting step {StepId} from test case {TestCaseId}", stepId, testCaseId);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Reorders the steps of a test case.
    /// </summary>
    [HttpPut("{testCaseId}/steps/reorder")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReorderSteps(int testCaseId, [FromBody] ReorderStepsRequest request)
    {
        try
        {
            var testCase = await _getTestCasesUseCase.GetByIdAsync(testCaseId);
            if (testCase == null)
            {
                return NotFound(new { error = $"Test case with ID {testCaseId} not found" });
            }

            // Atualiza a ordem dos steps
            for (int i = 0; i < request.StepIds.Count; i++)
            {
                var step = testCase.Steps.FirstOrDefault(s => s.Id == request.StepIds[i]);
                if (step != null)
                {
                    step.UpdateSequenceOrder(i + 1);
                }
            }

            await _getTestCasesUseCase.SaveAsync(testCase);

            return Ok(testCase);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reordering steps for test case {TestCaseId}", testCaseId);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Executes a test case.
    /// </summary>
    [HttpPost("{id}/execute")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Execute(int id, [FromBody] ExecuteTestRequest? request = null)
    {
        try
        {
            var mode = request?.Mode ?? ExecutionMode.Headless;

            var execution = await _executeTestUseCase.ExecuteAsync(id, mode);

            return Ok(execution);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing test case {TestCaseId}", id);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Gets all test cases with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int? systemId, [FromQuery] bool? activeOnly)
    {
        try
        {
            var testCases = await _getTestCasesUseCase.ExecuteAsync(systemId, activeOnly);
            
            // Get system names
            var systemIds = testCases.Select(tc => tc.SystemId).Distinct().ToList();
            var systems = await _context.Systems
                .Where(s => systemIds.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id, s => s.Name);
            
            // Map to DTO with system name
            var result = testCases.Select(tc => new
            {
                tc.Id,
                tc.Name,
                tc.Description,
                tc.SystemId,
                SystemName = systems.ContainsKey(tc.SystemId) ? systems[tc.SystemId] : $"System {tc.SystemId}",
                tc.IsActive,
                tc.IsHeadless,
                tc.CreatedAt,
                tc.UpdatedAt,
                tc.Steps,
                tc.Executions
            });
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting test cases");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Gets a test case by ID with all its steps.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var testCase = await _getTestCasesUseCase.GetByIdAsync(id);
            if (testCase == null)
            {
                return NotFound(new { error = $"Test case with ID {id} not found" });
            }
            return Ok(testCase);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting test case {TestCaseId}", id);
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

/// <summary>
/// Request DTO for creating a test case.
/// </summary>
public record CreateTestCaseRequest(
    string Name,
    string Description,
    int SystemId,
    bool IsHeadless = true,
    string TestType = "UI");

/// <summary>
/// Request DTO for updating a test case.
/// </summary>
public record UpdateTestCaseRequest(
    string Name,
    string Description,
    bool? IsHeadless = null);

/// <summary>
/// Request DTO for adding a test step.
/// </summary>
public record AddTestStepRequest(
    int ActionTypeId,
    int? ElementId = null,
    string? ParametersJson = null,
    string? Description = null);

/// <summary>
/// Request DTO for updating a test step.
/// </summary>
public record UpdateTestStepRequest(
    int ActionTypeId,
    int? ElementId = null,
    string? ParametersJson = null,
    string? Description = null);

/// <summary>
/// Request DTO for executing a test.
/// </summary>
public record ExecuteTestRequest(ExecutionMode Mode);

/// <summary>
/// Request DTO for reordering test steps.
/// </summary>
public record ReorderStepsRequest(List<int> StepIds);
