using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// MOCK implementation of IEvidenceCollector.
/// </summary>
public class MockEvidenceCollector : IEvidenceCollector
{
    public Task<Evidence> CaptureScreenshotAsync(object page, TestStep step)
    {
        var evidence = Evidence.CreateScreenshot(
            filePath: $"evidence/screenshot-{step.Id}.png",
            base64Data: "MOCK_BASE64_SCREENSHOT_DATA");

        return Task.FromResult(evidence);
    }

    public Task<Evidence> CaptureLogAsync(string logData, TestStep step)
    {
        var evidence = Evidence.CreateLog(logData);
        return Task.FromResult(evidence);
    }

    public Task SaveAsync(Evidence evidence, CancellationToken cancellationToken = default)
    {
        // Mock save - do nothing
        return Task.CompletedTask;
    }
}
