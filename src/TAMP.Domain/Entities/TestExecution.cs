using TAMP.Domain.Exceptions;
using TAMP.Domain.ValueObjects;

namespace TAMP.Domain.Entities;

/// <summary>
/// Represents the result of a test case execution.
/// Contains steps results and overall status.
/// </summary>
public class TestExecution : Entity
{
    private readonly List<StepResult> _stepResults = new();

    public int TestCaseId { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? FinishedAt { get; private set; }
    public TestStatus Status { get; private set; }
    public ExecutionMode ExecutionMode { get; private set; }
    public string BrowserType { get; private set; } = string.Empty;
    public string? ErrorMessage { get; private set; }

    public IReadOnlyList<StepResult> StepResults => _stepResults.AsReadOnly();

    private TestExecution() { }

    public static TestExecution Create(int testCaseId, ExecutionMode mode, string browserType)
    {
        if (testCaseId <= 0)
            throw new DomainException("Invalid TestCaseId");

        if (string.IsNullOrWhiteSpace(browserType))
            throw new DomainException("Browser type is required");

        return new TestExecution
        {
            TestCaseId = testCaseId,
            ExecutionMode = mode,
            BrowserType = browserType.ToLowerInvariant(),
            Status = TestStatus.Pending,
            StartedAt = DateTime.UtcNow
        };
    }

    public void Start()
    {
        Status = TestStatus.Running;
    }

    public void AddStepResult(StepResult result)
    {
        _stepResults.Add(result);
    }

    public void MarkAsSuccess()
    {
        Status = TestStatus.Success;
        FinishedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string? errorMessage = null)
    {
        Status = TestStatus.Failed;
        ErrorMessage = errorMessage;
        FinishedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status == TestStatus.Running)
        {
            Status = TestStatus.Success;
        }
        FinishedAt = DateTime.UtcNow;
    }
}

public class StepResult : Entity
{
    public int TestExecutionId { get; private set; }
    public int TestStepId { get; private set; }
    public TestStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? StackTrace { get; private set; }
    public int DurationMs { get; private set; }
    public DateTime ExecutedAt { get; private set; }

    // Navigation properties
    public TestStep? TestStep { get; private set; }

    private readonly List<Evidence> _evidences = new();
    public IReadOnlyList<Evidence> Evidences => _evidences.AsReadOnly();

    private StepResult() { }

    public static StepResult CreateSuccess(int testStepId, DateTime executedAt, int durationMs = 0)
    {
        return new StepResult
        {
            TestStepId = testStepId,
            Status = TestStatus.Success,
            ExecutedAt = executedAt,
            DurationMs = durationMs
        };
    }

    public static StepResult CreateFailed(int testStepId, string errorMessage, string? stackTrace = null)
    {
        return new StepResult
        {
            TestStepId = testStepId,
            Status = TestStatus.Failed,
            ErrorMessage = errorMessage,
            StackTrace = stackTrace,
            ExecutedAt = DateTime.UtcNow
        };
    }

    public void AddEvidence(Evidence evidence)
    {
        _evidences.Add(evidence);
    }
}

public class Evidence : Entity
{
    public int StepResultId { get; private set; }
    public EvidenceType Type { get; private set; }
    public string? FilePath { get; private set; }
    public string? Base64Data { get; private set; }
    public DateTime CapturedAt { get; private set; }

    private Evidence() { }

    public static Evidence CreateScreenshot(string? filePath, string? base64Data)
    {
        return new Evidence
        {
            Type = EvidenceType.Screenshot,
            FilePath = filePath,
            Base64Data = base64Data,
            CapturedAt = DateTime.UtcNow
        };
    }

    public static Evidence CreateLog(string logData)
    {
        return new Evidence
        {
            Type = EvidenceType.Log,
            Base64Data = logData,
            CapturedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Cria evidência de chamada HTTP (request + response estruturados em JSON Base64).
    /// Usado pelo ApiTestExecutor.
    /// </summary>
    public static Evidence CreateApiRequest(string base64Json)
    {
        return new Evidence
        {
            Type = EvidenceType.ApiRequest,
            Base64Data = base64Json,
            CapturedAt = DateTime.UtcNow
        };
    }
}
