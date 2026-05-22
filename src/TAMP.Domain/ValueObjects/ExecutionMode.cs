namespace TAMP.Domain.ValueObjects;

/// <summary>
/// Value Object representing test execution mode.
/// Determines how the test runs and what evidence is captured.
/// </summary>
public enum ExecutionMode
{
    /// <summary>
    /// Runs with visible browser (headed mode).
    /// Captures screenshots at each step.
    /// Slower but provides rich visual evidence.
    /// </summary>
    Headed = 1,

    /// <summary>
    /// Runs without visible browser (headless mode).
    /// Captures only logs.
    /// Faster for CI/CD and regression suites.
    /// </summary>
    Headless = 2
}
