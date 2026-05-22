namespace TAMP.Application.Ports.Output;

/// <summary>
/// Port for real-time notifications (SignalR).
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Notifies clients about test execution start.
    /// </summary>
    Task NotifyExecutionStartedAsync(int executionId, int testCaseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Notifies clients about test step completion.
    /// </summary>
    Task NotifyStepCompletedAsync(int executionId, int stepId, string status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Notifies clients about test execution completion.
    /// </summary>
    Task NotifyExecutionCompletedAsync(int executionId, string status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Notifies clients about progress update.
    /// </summary>
    Task NotifyProgressAsync(int executionId, int currentStep, int totalSteps, CancellationToken cancellationToken = default);
}
