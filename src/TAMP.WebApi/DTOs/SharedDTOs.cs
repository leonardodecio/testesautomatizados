namespace TAMP.WebApi.DTOs;

public class SystemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? BaseUrl { get; set; }
    public string? Environment { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int TestCaseCount { get; set; }
    public int PageObjectCount { get; set; }
}

public class CreateSystemRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? BaseUrl { get; set; }
    public string? Environment { get; set; }
}

public class UpdateSystemRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? BaseUrl { get; set; }
    public string? Environment { get; set; }
}

public class DashboardStatistics
{
    public int TotalTests { get; set; }
    public int ActiveTests { get; set; }
    public int UiTests { get; set; }
    public int ApiTests { get; set; }
    public int TotalExecutions { get; set; }
    public int UiExecutions { get; set; }
    public int ApiExecutions { get; set; }
    public int ExecutionsToday { get; set; }
    public int SuccessExecutions { get; set; }
    public int FailedExecutions { get; set; }
    public double SuccessRate { get; set; }
    public List<TimelinePoint> Timeline { get; set; } = new();
    public List<RecentExecutionDto> RecentExecutions { get; set; } = new();
    public List<TestTypeStatistic> TestTypeStatistics { get; set; } = new();
    public List<SystemStatistic> SystemStatistics { get; set; } = new();
}

public class TimelinePoint
{
    public string Date { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Success { get; set; }
    public int Failed { get; set; }
    public double SuccessRate { get; set; }
}

public class RecentExecutionDto
{
    public int Id { get; set; }
    public int TestCaseId { get; set; }
    public string TestCaseName { get; set; } = string.Empty;
    public string TestType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public double Duration { get; set; }
    public string? ErrorMessage { get; set; }
}

public class TestTypeStatistic
{
    public string TestType { get; set; } = string.Empty;
    public int TotalTests { get; set; }
    public int ActiveTests { get; set; }
    public int TotalExecutions { get; set; }
    public int SuccessExecutions { get; set; }
    public int FailedExecutions { get; set; }
}

public class ExecutionHistoryDto
{
    public int Id { get; set; }
    public int TestCaseId { get; set; }
    public string TestCaseName { get; set; } = string.Empty;
    public string SystemName { get; set; } = string.Empty;
    public string TestType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public double Duration { get; set; }
    public int TotalSteps { get; set; }
    public int SuccessfulSteps { get; set; }
    public string? ErrorMessage { get; set; }
}

public class PagedExecutionHistoryDto
{
    public List<ExecutionHistoryDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int SuccessCount { get; set; }
    public int FailedCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class SystemStatistic
{
    public int SystemId { get; set; }
    public string SystemName { get; set; } = string.Empty;
    public int TestCount { get; set; }
    public int ActiveTestCount { get; set; }
}
