using TAMP.Domain.Entities;

namespace TAMP.Application.Ports.Output;

/// <summary>
/// Port for evidence collection (screenshots, logs).
/// </summary>
public interface IEvidenceCollector
{
    /// <summary>
    /// Captures screenshot evidence.
    /// </summary>
    /// <param name="page">Browser page (opaque type)</param>
    /// <param name="step">Test step being captured</param>
    /// <returns>Evidence entity</returns>
    Task<Evidence> CaptureScreenshotAsync(object page, TestStep step);

    /// <summary>
    /// Captures log evidence.
    /// </summary>
    /// <param name="logData">Log data in JSON format</param>
    /// <param name="step">Test step</param>
    /// <returns>Evidence entity</returns>
    Task<Evidence> CaptureLogAsync(string logData, TestStep step);

    /// <summary>
    /// Saves evidence to storage (file system or database).
    /// </summary>
    Task SaveAsync(Evidence evidence, CancellationToken cancellationToken = default);
}
