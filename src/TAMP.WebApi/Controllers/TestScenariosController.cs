using Microsoft.AspNetCore.Mvc;
using TAMP.Application.UseCases;

namespace TAMP.WebApi.Controllers;

/// <summary>
/// API Controller for Test Scenario management.
/// Primary Adapter (Input) - HTTP entry point following Hexagonal Architecture.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TestScenariosController : ControllerBase
{
    private readonly CreateTestScenarioUseCase _createTestScenarioUseCase;
    private readonly GetTestScenariosUseCase _getTestScenariosUseCase;
    private readonly AddTestCaseToScenarioUseCase _addTestCaseToScenarioUseCase;
    private readonly ExecuteTestScenarioUseCase _executeTestScenarioUseCase;
    private readonly ILogger<TestScenariosController> _logger;

    public TestScenariosController(
        CreateTestScenarioUseCase createTestScenarioUseCase,
        GetTestScenariosUseCase getTestScenariosUseCase,
        AddTestCaseToScenarioUseCase addTestCaseToScenarioUseCase,
        ExecuteTestScenarioUseCase executeTestScenarioUseCase,
        ILogger<TestScenariosController> logger)
    {
        _createTestScenarioUseCase = createTestScenarioUseCase;
        _getTestScenariosUseCase = getTestScenariosUseCase;
        _addTestCaseToScenarioUseCase = addTestCaseToScenarioUseCase;
        _executeTestScenarioUseCase = executeTestScenarioUseCase;
        _logger = logger;
    }

    /// <summary>
    /// Get all test scenarios with optional filters.
    /// </summary>
    /// <param name="systemId">Optional filter by system</param>
    /// <param name="activeOnly">Optional filter active scenarios only</param>
    /// <returns>List of test scenarios</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int? systemId, [FromQuery] bool activeOnly = false)
    {
        try
        {
            var scenarios = await _getTestScenariosUseCase.ExecuteAsync(systemId, activeOnly);

            var response = scenarios.Select(s => new TestScenarioResponse
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                SystemId = s.SystemId,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt,
                TestCasesCount = s.TestCases.Count,
                TestCases = s.TestCases.Select(stc => 
                {
                    var lastExecution = stc.TestCase?.Executions
                        .OrderByDescending(e => e.StartedAt)
                        .FirstOrDefault();
                    
                    string? status = null;
                    if (lastExecution != null)
                    {
                        // Check if all steps were successful
                        var allStepsSuccess = lastExecution.StepResults.All(sr => sr.Status == TAMP.Domain.ValueObjects.TestStatus.Success);
                        var anyStepFailed = lastExecution.StepResults.Any(sr => sr.Status == TAMP.Domain.ValueObjects.TestStatus.Failed);
                        
                        status = anyStepFailed ? "Failed" : (allStepsSuccess ? "Success" : lastExecution.Status.ToString());
                    }
                    
                    return new TestScenarioTestCaseResponse
                    {
                        TestCaseId = stc.TestCaseId,
                        TestCaseName = stc.TestCase?.Name ?? "Unknown",
                        ExecutionOrder = stc.ExecutionOrder,
                        LastExecutionStatus = status,
                        Steps = stc.TestCase?.Steps.OrderBy(step => step.SequenceOrder).Select(step => 
                        {
                            var stepResult = lastExecution?.StepResults.FirstOrDefault(sr => sr.TestStepId == step.Id);
                            var screenshotEvidence = stepResult?.Evidences
                                .FirstOrDefault(e => e.Type == TAMP.Domain.ValueObjects.EvidenceType.Screenshot);
                            return new TestStepSummary
                            {
                                Id = step.Id,
                                SequenceOrder = step.SequenceOrder,
                                Description = step.Description ?? string.Empty,
                                ActionTypeName = step.ActionType?.Name ?? "Unknown",
                                LastExecutionStatus = stepResult?.Status.ToString(),
                                LastExecutionEvidenceBase64 = screenshotEvidence?.Base64Data
                            };
                        }).ToList() ?? new List<TestStepSummary>()
                    };
                }).OrderBy(tc => tc.ExecutionOrder).ToList(),
                LastExecution = s.Executions.OrderByDescending(e => e.StartedAt).FirstOrDefault() != null
                    ? new TestScenarioExecutionSummary
                    {
                        Status = s.Executions.OrderByDescending(e => e.StartedAt).First().Status.ToString(),
                        StartedAt = s.Executions.OrderByDescending(e => e.StartedAt).First().StartedAt,
                        CompletedAt = s.Executions.OrderByDescending(e => e.StartedAt).First().CompletedAt
                    }
                    : null
            }).ToList();

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving test scenarios");
            return StatusCode(500, new { error = "Error retrieving test scenarios" });
        }
    }

    /// <summary>
    /// Get a specific test scenario by ID.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <returns>Test scenario details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var scenario = await _getTestScenariosUseCase.GetByIdAsync(id);

            if (scenario == null)
            {
                return NotFound(new { error = $"Scenario with ID {id} not found" });
            }

            var response = new TestScenarioResponse
            {
                Id = scenario.Id,
                Name = scenario.Name,
                Description = scenario.Description,
                SystemId = scenario.SystemId,
                IsActive = scenario.IsActive,
                CreatedAt = scenario.CreatedAt,
                UpdatedAt = scenario.UpdatedAt,
                TestCasesCount = scenario.TestCases.Count,
                TestCases = scenario.TestCases.Select(stc => new TestScenarioTestCaseResponse
                {
                    TestCaseId = stc.TestCaseId,
                    TestCaseName = stc.TestCase?.Name ?? "Unknown",
                    ExecutionOrder = stc.ExecutionOrder
                }).OrderBy(tc => tc.ExecutionOrder).ToList(),
                LastExecution = scenario.Executions.OrderByDescending(e => e.StartedAt).FirstOrDefault() != null
                    ? new TestScenarioExecutionSummary
                    {
                        Status = scenario.Executions.OrderByDescending(e => e.StartedAt).First().Status.ToString(),
                        StartedAt = scenario.Executions.OrderByDescending(e => e.StartedAt).First().StartedAt,
                        CompletedAt = scenario.Executions.OrderByDescending(e => e.StartedAt).First().CompletedAt
                    }
                    : null
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving test scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error retrieving test scenario" });
        }
    }

    /// <summary>
    /// Create a new test scenario.
    /// </summary>
    /// <param name="request">Scenario creation request</param>
    /// <returns>Created scenario</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTestScenarioRequest request)
    {
        try
        {
            var scenario = await _createTestScenarioUseCase.ExecuteAsync(
                request.Name,
                request.Description,
                request.SystemId
            );

            var response = new TestScenarioResponse
            {
                Id = scenario.Id,
                Name = scenario.Name,
                Description = scenario.Description,
                SystemId = scenario.SystemId,
                IsActive = scenario.IsActive,
                CreatedAt = scenario.CreatedAt,
                UpdatedAt = scenario.UpdatedAt,
                TestCasesCount = 0,
                TestCases = new List<TestScenarioTestCaseResponse>(),
                LastExecution = null
            };

            return CreatedAtAction(nameof(GetById), new { id = scenario.Id }, response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error creating test scenario");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating test scenario");
            return StatusCode(500, new { error = "Error creating test scenario" });
        }
    }

    /// <summary>
    /// Update an existing test scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <param name="request">Update request</param>
    /// <returns>Updated scenario</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTestScenarioRequest request)
    {
        try
        {
            var scenario = await _getTestScenariosUseCase.GetByIdAsync(id);

            if (scenario == null)
            {
                return NotFound(new { error = $"Scenario with ID {id} not found" });
            }

            scenario.Update(request.Name, request.Description);
            await _getTestScenariosUseCase.SaveAsync(scenario);

            var response = new TestScenarioResponse
            {
                Id = scenario.Id,
                Name = scenario.Name,
                Description = scenario.Description,
                SystemId = scenario.SystemId,
                IsActive = scenario.IsActive,
                CreatedAt = scenario.CreatedAt,
                UpdatedAt = scenario.UpdatedAt,
                TestCasesCount = scenario.TestCases.Count,
                TestCases = scenario.TestCases.Select(stc => new TestScenarioTestCaseResponse
                {
                    TestCaseId = stc.TestCaseId,
                    TestCaseName = stc.TestCase?.Name ?? "Unknown",
                    ExecutionOrder = stc.ExecutionOrder
                }).OrderBy(tc => tc.ExecutionOrder).ToList()
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error updating test scenario");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating test scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error updating test scenario" });
        }
    }

    /// <summary>
    /// Add a test case to a scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <param name="request">Request containing test case ID and optional execution order</param>
    /// <returns>Updated scenario</returns>
    [HttpPost("{id}/testcases")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddTestCase(int id, [FromBody] AddTestCaseToScenarioRequest request)
    {
        try
        {
            var scenario = await _addTestCaseToScenarioUseCase.ExecuteAsync(
                id,
                request.TestCaseId,
                request.ExecutionOrder
            );

            var response = new TestScenarioResponse
            {
                Id = scenario.Id,
                Name = scenario.Name,
                Description = scenario.Description,
                SystemId = scenario.SystemId,
                IsActive = scenario.IsActive,
                CreatedAt = scenario.CreatedAt,
                UpdatedAt = scenario.UpdatedAt,
                TestCasesCount = scenario.TestCases.Count,
                TestCases = scenario.TestCases.Select(stc => new TestScenarioTestCaseResponse
                {
                    TestCaseId = stc.TestCaseId,
                    TestCaseName = stc.TestCase?.Name ?? "Unknown",
                    ExecutionOrder = stc.ExecutionOrder
                }).OrderBy(tc => tc.ExecutionOrder).ToList()
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error adding test case to scenario");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding test case to scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error adding test case to scenario" });
        }
    }

    /// <summary>
    /// Remove a test case from a scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <param name="testCaseId">Test case ID to remove</param>
    /// <returns>Updated scenario</returns>
    [HttpDelete("{id}/testcases/{testCaseId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveTestCase(int id, int testCaseId)
    {
        try
        {
            var scenario = await _getTestScenariosUseCase.GetByIdAsync(id);

            if (scenario == null)
            {
                return NotFound(new { error = $"Scenario with ID {id} not found" });
            }

            scenario.RemoveTestCase(testCaseId);
            await _getTestScenariosUseCase.SaveAsync(scenario);

            var response = new TestScenarioResponse
            {
                Id = scenario.Id,
                Name = scenario.Name,
                Description = scenario.Description,
                SystemId = scenario.SystemId,
                IsActive = scenario.IsActive,
                CreatedAt = scenario.CreatedAt,
                UpdatedAt = scenario.UpdatedAt,
                TestCasesCount = scenario.TestCases.Count,
                TestCases = scenario.TestCases.Select(stc => new TestScenarioTestCaseResponse
                {
                    TestCaseId = stc.TestCaseId,
                    TestCaseName = stc.TestCase?.Name ?? "Unknown",
                    ExecutionOrder = stc.ExecutionOrder
                }).OrderBy(tc => tc.ExecutionOrder).ToList()
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing test case from scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error removing test case from scenario" });
        }
    }

    /// <summary>
    /// Reorder test cases in a scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <param name="request">Ordered list of test case IDs</param>
    /// <returns>Updated scenario</returns>
    [HttpPut("{id}/reorder")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReorderTestCases(int id, [FromBody] ReorderTestCasesRequest request)
    {
        try
        {
            var scenario = await _getTestScenariosUseCase.GetByIdAsync(id);

            if (scenario == null)
            {
                return NotFound(new { error = $"Scenario with ID {id} not found" });
            }

            scenario.ReorderTestCases(request.OrderedTestCaseIds);
            await _getTestScenariosUseCase.SaveAsync(scenario);

            var response = new TestScenarioResponse
            {
                Id = scenario.Id,
                Name = scenario.Name,
                Description = scenario.Description,
                SystemId = scenario.SystemId,
                IsActive = scenario.IsActive,
                CreatedAt = scenario.CreatedAt,
                UpdatedAt = scenario.UpdatedAt,
                TestCasesCount = scenario.TestCases.Count,
                TestCases = scenario.TestCases.Select(stc => new TestScenarioTestCaseResponse
                {
                    TestCaseId = stc.TestCaseId,
                    TestCaseName = stc.TestCase?.Name ?? "Unknown",
                    ExecutionOrder = stc.ExecutionOrder
                }).OrderBy(tc => tc.ExecutionOrder).ToList()
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error reordering test cases");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reordering test cases in scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error reordering test cases" });
        }
    }

    /// <summary>
    /// Execute a test scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <returns>Scenario execution result</returns>
    [HttpPost("{id}/execute")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Execute(int id)
    {
        try
        {
            _logger.LogInformation("Starting execution of scenario {ScenarioId}", id);

            var scenarioExecution = await _executeTestScenarioUseCase.ExecuteAsync(id);

            var response = new TestScenarioExecutionResponse
            {
                Id = scenarioExecution.Id,
                TestScenarioId = scenarioExecution.TestScenarioId,
                Status = scenarioExecution.Status.ToString(),
                StartedAt = scenarioExecution.StartedAt,
                CompletedAt = scenarioExecution.CompletedAt,
                ErrorMessage = scenarioExecution.ErrorMessage,
                ExecutedTestCaseIds = scenarioExecution.ExecutedTestCaseIds
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error executing scenario {ScenarioId}", id);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error executing test scenario" });
        }
    }

    /// <summary>
    /// Get execution history for a scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <returns>List of executions</returns>
    [HttpGet("{id}/executions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetExecutions(int id)
    {
        try
        {
            var scenario = await _getTestScenariosUseCase.GetByIdAsync(id);

            if (scenario == null)
            {
                return NotFound(new { error = $"Scenario with ID {id} not found" });
            }

            var executions = scenario.Executions
                .OrderByDescending(e => e.StartedAt)
                .Select(e => new TestScenarioExecutionResponse
                {
                    Id = e.Id,
                    TestScenarioId = e.TestScenarioId,
                    Status = e.Status.ToString(),
                    StartedAt = e.StartedAt,
                    CompletedAt = e.CompletedAt,
                    ErrorMessage = e.ErrorMessage,
                    ExecutedTestCaseIds = e.ExecutedTestCaseIds
                })
                .ToList();

            return Ok(executions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving executions for scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error retrieving executions" });
        }
    }

    /// <summary>
    /// Activate a scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <returns>Updated scenario</returns>
    [HttpPost("{id}/activate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(int id)
    {
        try
        {
            var scenario = await _getTestScenariosUseCase.GetByIdAsync(id);

            if (scenario == null)
            {
                return NotFound(new { error = $"Scenario with ID {id} not found" });
            }

            scenario.Activate();
            await _getTestScenariosUseCase.SaveAsync(scenario);

            return Ok(new { message = "Scenario activated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error activating scenario" });
        }
    }

    /// <summary>
    /// Deactivate a scenario.
    /// </summary>
    /// <param name="id">Scenario ID</param>
    /// <returns>Updated scenario</returns>
    [HttpPost("{id}/deactivate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            var scenario = await _getTestScenariosUseCase.GetByIdAsync(id);

            if (scenario == null)
            {
                return NotFound(new { error = $"Scenario with ID {id} not found" });
            }

            scenario.Deactivate();
            await _getTestScenariosUseCase.SaveAsync(scenario);

            return Ok(new { message = "Scenario deactivated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating scenario {ScenarioId}", id);
            return StatusCode(500, new { error = "Error deactivating scenario" });
        }
    }
}

// DTOs
public record CreateTestScenarioRequest(string Name, string Description, int SystemId);
public record UpdateTestScenarioRequest(string Name, string Description);
public record AddTestCaseToScenarioRequest(int TestCaseId, int? ExecutionOrder);
public record ReorderTestCasesRequest(List<int> OrderedTestCaseIds);

public class TestScenarioResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SystemId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int TestCasesCount { get; set; }
    public List<TestScenarioTestCaseResponse> TestCases { get; set; } = new();
    public TestScenarioExecutionSummary? LastExecution { get; set; }
}

public class TestScenarioTestCaseResponse
{
    public int TestCaseId { get; set; }
    public string TestCaseName { get; set; } = string.Empty;
    public int ExecutionOrder { get; set; }
    public string? LastExecutionStatus { get; set; }
    public List<TestStepSummary> Steps { get; set; } = new();
}

public class TestStepSummary
{
    public int Id { get; set; }
    public int SequenceOrder { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ActionTypeName { get; set; } = string.Empty;
    public string? LastExecutionStatus { get; set; }
    public string? LastExecutionEvidenceBase64 { get; set; }
}

public class TestScenarioExecutionResponse
{
    public int Id { get; set; }
    public int TestScenarioId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public IReadOnlyList<int> ExecutedTestCaseIds { get; set; } = new List<int>();
}

public class TestScenarioExecutionSummary
{
    public string Status { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
