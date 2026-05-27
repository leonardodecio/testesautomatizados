namespace TAMP.Domain.ValueObjects;

public enum TestStatus
{
    Pending = 1,
    Running = 2,
    Success = 3,
    Failed = 4
}

public enum EvidenceType
{
    Screenshot = 1,
    Log = 2,
    ApiRequest = 3
}
