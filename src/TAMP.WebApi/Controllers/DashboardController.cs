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
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            // Query base de test cases
            var testCasesQuery = _context.TestCases
                .Include(tc => tc.Executions)
                .AsQueryable();

            // Aplicar filtro de sistema se fornecido
            if (systemId.HasValue)
            {
                testCasesQuery = testCasesQuery.Where(tc => tc.SystemId == systemId.Value);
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

            var executionsList = allExecutions.OrderByDescending(e => e.StartedAt).ToList();

            // Calcular estatísticas
            var totalTests = testCases.Count;
            var activeTests = testCases.Count(tc => tc.IsActive);
            var totalExecutions = executionsList.Count;
            var successExecutions = executionsList.Count(e => e.Status == TestStatus.Success);
            var failedExecutions = executionsList.Count(e => e.Status == TestStatus.Failed);
            var successRate = totalExecutions > 0 
                ? Math.Round((double)successExecutions / totalExecutions * 100, 2) 
                : 0;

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
                    TestCaseName = testCases.FirstOrDefault(tc => tc.Id == e.TestCaseId)?.Name ?? "Unknown",
                    Status = e.Status.ToString(),
                    StartedAt = e.StartedAt,
                    Duration = e.FinishedAt.HasValue
                        ? (e.FinishedAt.Value - e.StartedAt).TotalSeconds
                        : 0,
                    ErrorMessage = e.ErrorMessage
                })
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
                TotalExecutions = totalExecutions,
                ExecutionsToday = executionsToday,
                SuccessExecutions = successExecutions,
                FailedExecutions = failedExecutions,
                SuccessRate = successRate,
                Timeline = timelineData,
                RecentExecutions = recentExecutions,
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
}
