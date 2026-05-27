using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TAMP.Infrastructure.Persistence;
using TAMP.Domain.Entities;
using TAMP.Domain.ValueObjects;
using TAMP.WebApi.DTOs;

namespace TAMP.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly TampDbContext _context;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(TampDbContext context, ILogger<DashboardController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<DashboardStatistics>> GetStatistics(
        [FromQuery] int? systemId = null,
        [FromQuery] string? testType = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            // Query base de test cases
            var resolvedTestType = string.IsNullOrWhiteSpace(testType) ? null : testType.Trim().ToUpperInvariant();
            var resolvedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim();

            var testCasesQuery = _context.TestCases
                .Include(tc => tc.Executions)
                .AsQueryable();

            // Aplicar filtro de sistema se fornecido
            if (systemId.HasValue)
            {
                testCasesQuery = testCasesQuery.Where(tc => tc.SystemId == systemId.Value);
            }

            if (!string.IsNullOrWhiteSpace(resolvedTestType))
            {
                testCasesQuery = testCasesQuery.Where(tc => tc.TestType == resolvedTestType);
            }

            var testCases = await testCasesQuery.ToListAsync();

            // Filtrar execuções por data
            var allExecutions = testCases
                .SelectMany(tc => tc.Executions ?? Enumerable.Empty<TestExecution>());

            if (startDate.HasValue)
            {
                allExecutions = allExecutions.Where(exec => exec.StartedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                allExecutions = allExecutions.Where(exec => exec.StartedAt <= endDate.Value.AddDays(1));
            }

            if (!string.IsNullOrWhiteSpace(resolvedStatus) && Enum.TryParse<TestStatus>(resolvedStatus, true, out var parsedStatus))
            {
                allExecutions = allExecutions.Where(exec => exec.Status == parsedStatus);
            }

            var executionsList = allExecutions.OrderByDescending(e => e.StartedAt).ToList();
            var testCaseMap = testCases.ToDictionary(tc => tc.Id, tc => tc);

            // Calcular estatísticas
            var totalTests = testCases.Count;
            var activeTests = testCases.Count(tc => tc.IsActive);
            var totalExecutions = executionsList.Count;
            var successExecutions = executionsList.Count(e => e.Status == TestStatus.Success);
            var failedExecutions = executionsList.Count(e => e.Status == TestStatus.Failed);
            var successRate = totalExecutions > 0 
                ? Math.Round((double)successExecutions / totalExecutions * 100, 2) 
                : 0;

            var uiTests = testCases.Count(tc => string.Equals(tc.TestType, "UI", StringComparison.OrdinalIgnoreCase));
            var apiTests = testCases.Count(tc => string.Equals(tc.TestType, "API", StringComparison.OrdinalIgnoreCase));

            var uiExecutions = executionsList.Count(e =>
                testCaseMap.TryGetValue(e.TestCaseId, out var testCase) &&
                string.Equals(testCase.TestType, "UI", StringComparison.OrdinalIgnoreCase));

            var apiExecutions = executionsList.Count(e =>
                testCaseMap.TryGetValue(e.TestCaseId, out var testCase) &&
                string.Equals(testCase.TestType, "API", StringComparison.OrdinalIgnoreCase));

            // Execuções hoje
            var today = DateTime.Today;
            var executionsToday = executionsList.Count(e => e.StartedAt.Date == today);

            // Timeline (últimos 7 dias)
            var timelineData = new List<TimelinePoint>();
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Today.AddDays(-i);
                var dayExecutions = executionsList.Where(e => e.StartedAt.Date == date).ToList();
                
                var daySuccess = dayExecutions.Count(e => e.Status == TestStatus.Success);
                var dayFailed = dayExecutions.Count(e => e.Status == TestStatus.Failed);
                var dayTotal = dayExecutions.Count;
                var daySuccessRate = dayTotal > 0 ? Math.Round((double)daySuccess / dayTotal * 100, 2) : 0;

                timelineData.Add(new TimelinePoint
                {
                    Date = date.ToString("dd/MM"),
                    Total = dayTotal,
                    Success = daySuccess,
                    Failed = dayFailed,
                    SuccessRate = daySuccessRate
                });
            }

            // Últimas execuções
            var recentExecutions = executionsList
                .Take(10)
                .Select(e => new RecentExecutionDto
                {
                    Id = e.Id,
                    TestCaseId = e.TestCaseId,
                    TestCaseName = testCaseMap.TryGetValue(e.TestCaseId, out var testCase) ? testCase.Name : "Unknown",
                    TestType = testCaseMap.TryGetValue(e.TestCaseId, out var recentTestCase) ? recentTestCase.TestType : "Unknown",
                    Status = e.Status.ToString(),
                    StartedAt = e.StartedAt,
                    Duration = e.FinishedAt.HasValue
                        ? (e.FinishedAt.Value - e.StartedAt).TotalSeconds
                        : 0,
                    ErrorMessage = e.ErrorMessage
                })
                .ToList();

            var testTypeStatistics = testCases
                .GroupBy(tc => string.Equals(tc.TestType, "API", StringComparison.OrdinalIgnoreCase) ? "API" : "UI")
                .Select(group => new TestTypeStatistic
                {
                    TestType = group.Key,
                    TotalTests = group.Count(),
                    ActiveTests = group.Count(tc => tc.IsActive),
                    TotalExecutions = executionsList.Count(e => group.Select(tc => tc.Id).Contains(e.TestCaseId)),
                    SuccessExecutions = executionsList.Count(e => group.Select(tc => tc.Id).Contains(e.TestCaseId) && e.Status == TestStatus.Success),
                    FailedExecutions = executionsList.Count(e => group.Select(tc => tc.Id).Contains(e.TestCaseId) && e.Status == TestStatus.Failed)
                })
                .OrderByDescending(stat => stat.TotalTests)
                .ToList();

            // Estatísticas por sistema
            var systemStats = await _context.Systems
                .Include(s => s.TestCases)
                .Select(s => new SystemStatistic
                {
                    SystemId = s.Id,
                    SystemName = s.Name,
                    TestCount = s.TestCases.Count,
                    ActiveTestCount = s.TestCases.Count(tc => tc.IsActive)
                })
                .Where(s => s.TestCount > 0)
                .OrderByDescending(s => s.TestCount)
                .ToListAsync();

            var statistics = new DashboardStatistics
            {
                TotalTests = totalTests,
                ActiveTests = activeTests,
                UiTests = uiTests,
                ApiTests = apiTests,
                TotalExecutions = totalExecutions,
                UiExecutions = uiExecutions,
                ApiExecutions = apiExecutions,
                ExecutionsToday = executionsToday,
                SuccessExecutions = successExecutions,
                FailedExecutions = failedExecutions,
                SuccessRate = successRate,
                Timeline = timelineData,
                RecentExecutions = recentExecutions,
                TestTypeStatistics = testTypeStatistics,
                SystemStatistics = systemStats
            };

            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting dashboard statistics");
            return StatusCode(500, new { message = "Error retrieving statistics", error = ex.Message });
        }
    }

    [HttpGet("systems")]
    public async Task<ActionResult<List<SystemDto>>> GetSystems()
    {
        try
        {
            var systems = await _context.Systems
                .Select(s => new SystemDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description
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

    [HttpGet("executions")]
    public async Task<ActionResult<PagedExecutionHistoryDto>> GetExecutions(
        [FromQuery] int? systemId = null,
        [FromQuery] string? testType = null,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var resolvedTestType = string.IsNullOrWhiteSpace(testType) ? null : testType.Trim().ToUpperInvariant();
            var resolvedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim();
            var resolvedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

            var testCasesQuery = _context.TestCases.AsNoTracking();

            if (systemId.HasValue)
            {
                testCasesQuery = testCasesQuery.Where(tc => tc.SystemId == systemId.Value);
            }

            if (!string.IsNullOrWhiteSpace(resolvedTestType))
            {
                testCasesQuery = testCasesQuery.Where(tc => tc.TestType == resolvedTestType);
            }

            var testCases = await testCasesQuery
                .Join(
                    _context.Systems.AsNoTracking(),
                    tc => tc.SystemId,
                    system => system.Id,
                    (tc, system) => new
                {
                    tc.Id,
                    tc.Name,
                    tc.SystemId,
                    tc.TestType,
                    SystemName = system.Name
                })
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(resolvedSearch))
            {
                testCases = testCases
                    .Where(tc =>
                        tc.Name.Contains(resolvedSearch, StringComparison.OrdinalIgnoreCase) ||
                        tc.SystemName.Contains(resolvedSearch, StringComparison.OrdinalIgnoreCase) ||
                        tc.TestType.Contains(resolvedSearch, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var testCaseMap = testCases.ToDictionary(tc => tc.Id, tc => tc);

            var testCaseIds = testCases.Select(tc => tc.Id).ToList();

            if (testCaseIds.Count == 0)
            {
                return Ok(new PagedExecutionHistoryDto
                {
                    Items = new List<ExecutionHistoryDto>(),
                    TotalCount = 0,
                    SuccessCount = 0,
                    FailedCount = 0,
                    Page = Math.Max(page, 1),
                    PageSize = Math.Clamp(pageSize, 1, 100),
                    TotalPages = 0
                });
            }

            var executionsQuery = _context.TestExecutions
                .Include(te => te.StepResults)
                .AsNoTracking()
                .Where(te => testCaseIds.Contains(te.TestCaseId));

            if (startDate.HasValue)
            {
                executionsQuery = executionsQuery.Where(te => te.StartedAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                executionsQuery = executionsQuery.Where(te => te.StartedAt <= endDate.Value.AddDays(1));
            }

            if (!string.IsNullOrWhiteSpace(resolvedStatus))
            {
                if (Enum.TryParse<TestStatus>(resolvedStatus, true, out var parsedStatus))
                {
                    executionsQuery = executionsQuery.Where(te => te.Status == parsedStatus);
                }
            }

            if (!string.IsNullOrWhiteSpace(resolvedSearch))
            {
                executionsQuery = executionsQuery.Where(te => te.ErrorMessage != null && te.ErrorMessage.Contains(resolvedSearch));
            }

            var normalizedPage = Math.Max(page, 1);
            var normalizedPageSize = Math.Clamp(pageSize, 1, 100);

            var totalCount = await executionsQuery.CountAsync();
            var successCount = await executionsQuery.CountAsync(te => te.Status == TestStatus.Success);
            var failedCount = await executionsQuery.CountAsync(te => te.Status == TestStatus.Failed);

            var executions = await executionsQuery
                .OrderByDescending(te => te.StartedAt)
                .Skip((normalizedPage - 1) * normalizedPageSize)
                .Take(normalizedPageSize)
                .ToListAsync();

            var executionHistory = executions
                .Select(execution =>
                {
                    var testCase = testCaseMap[execution.TestCaseId];
                    var successfulSteps = execution.StepResults.Count(step => step.Status == TestStatus.Success);

                    return new ExecutionHistoryDto
                    {
                        Id = execution.Id,
                        TestCaseId = execution.TestCaseId,
                        TestCaseName = testCase.Name,
                        SystemName = testCase.SystemName,
                        TestType = testCase.TestType,
                        Status = execution.Status.ToString(),
                        StartedAt = execution.StartedAt,
                        FinishedAt = execution.FinishedAt,
                        Duration = execution.FinishedAt.HasValue
                            ? (execution.FinishedAt.Value - execution.StartedAt).TotalSeconds
                            : 0,
                        TotalSteps = execution.StepResults.Count,
                        SuccessfulSteps = successfulSteps,
                        ErrorMessage = execution.ErrorMessage
                    };
                })
                .ToList();

            var response = new PagedExecutionHistoryDto
            {
                Items = executionHistory,
                TotalCount = totalCount,
                SuccessCount = successCount,
                FailedCount = failedCount,
                Page = normalizedPage,
                PageSize = normalizedPageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize)
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting execution history");
            return StatusCode(500, new { message = "Error retrieving execution history", error = ex.Message });
        }
    }
}
