using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// Real implementation of IEvidenceCollector.
/// Saves screenshots to disk and logs to database.
/// </summary>
public class FileSystemEvidenceCollector : IEvidenceCollector
{
    private readonly string _evidenceBasePath;

    public FileSystemEvidenceCollector()
    {
        _evidenceBasePath = Path.Combine(Directory.GetCurrentDirectory(), "evidence");
        Directory.CreateDirectory(_evidenceBasePath);
    }

    public async Task<Evidence> CaptureScreenshotAsync(object page, TestStep step)
    {
        var playwrightPage = page as Microsoft.Playwright.IPage;
        if (playwrightPage == null)
        {
            throw new InvalidOperationException("Invalid page object");
        }

        // Generate filename
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var fileName = $"step_{step.Id}_{timestamp}.png";
        var filePath = Path.Combine(_evidenceBasePath, fileName);

        try
        {
            // CRITICAL: Wait for page to be fully loaded with all resources
            await playwrightPage.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle, 
                new Microsoft.Playwright.PageWaitForLoadStateOptions { Timeout = 10000 });
            
            // Extra wait for any JavaScript rendering
            await Task.Delay(1000);
            
            // Scroll to top to ensure we start from beginning
            await playwrightPage.EvaluateAsync("window.scrollTo(0, 0)");
            await Task.Delay(300);
        }
        catch
        {
            // If wait fails, still try to capture with a basic delay
            await Task.Delay(2000);
        }

        // Highlight element if this is a "Verify Visible" action (ActionTypeId = 9)
        const int VERIFY_VISIBLE_ACTION_ID = 9;
        Microsoft.Playwright.ILocator? targetElement = null;
        
        if (step.ActionTypeId == VERIFY_VISIBLE_ACTION_ID && step.Element != null)
        {
            try
            {
                // Build selector based on element type
                string selector = step.Element.ElementType?.ToLower() switch
                {
                    "id" => $"#{step.Element.Name}",
                    "name" => $"[name='{step.Element.Name}']",
                    "xpath" => step.Element.Name,
                    "css" => step.Element.Name,
                    _ => step.Element.Name
                };

                // Get the element using Playwright Locator
                targetElement = step.Element.ElementType?.ToLower() == "xpath" 
                    ? playwrightPage.Locator(selector)
                    : playwrightPage.Locator(selector);

                // Wait for element to be visible
                await targetElement.WaitForAsync(new Microsoft.Playwright.LocatorWaitForOptions 
                { 
                    State = Microsoft.Playwright.WaitForSelectorState.Visible,
                    Timeout = 5000 
                });

                // Scroll element into view
                await targetElement.ScrollIntoViewIfNeededAsync();
                await Task.Delay(300);

                // Apply highlight using Playwright's evaluate on the element
                await targetElement.EvaluateAsync(@"
                    element => {
                        // Store original styles
                        element.setAttribute('data-original-outline', element.style.outline || '');
                        element.setAttribute('data-original-box-shadow', element.style.boxShadow || '');
                        element.setAttribute('data-original-z-index', element.style.zIndex || '');
                        element.setAttribute('data-original-position', element.style.position || '');
                        
                        // Apply highlight
                        element.style.outline = '5px solid #FF0000';
                        element.style.boxShadow = '0 0 0 5px rgba(255, 0, 0, 0.4), 0 0 30px rgba(255, 0, 0, 0.6)';
                        element.style.position = 'relative';
                        element.style.zIndex = '999999';
                    }
                ");
                
                // Wait for styles to be applied
                await Task.Delay(500);
            }
            catch (Exception ex)
            {
                // Log the error but continue with normal screenshot
                System.Diagnostics.Debug.WriteLine($"Failed to highlight element: {ex.Message}");
                targetElement = null;
            }
        }

        // Capture screenshot with full page option
        await playwrightPage.ScreenshotAsync(new Microsoft.Playwright.PageScreenshotOptions
        {
            Path = filePath,
            FullPage = true,
        });

        // Remove highlight if it was added
        if (targetElement != null)
        {
            try
            {
                await targetElement.EvaluateAsync(@"
                    element => {
                        element.style.outline = element.getAttribute('data-original-outline') || '';
                        element.style.boxShadow = element.getAttribute('data-original-box-shadow') || '';
                        element.style.zIndex = element.getAttribute('data-original-z-index') || '';
                        element.style.position = element.getAttribute('data-original-position') || '';
                        element.removeAttribute('data-original-outline');
                        element.removeAttribute('data-original-box-shadow');
                        element.removeAttribute('data-original-z-index');
                        element.removeAttribute('data-original-position');
                    }
                ");
            }
            catch
            {
                // Ignore cleanup errors
            }
        }

        // Convert to base64 for storage
        var bytes = await File.ReadAllBytesAsync(filePath);
        var base64 = Convert.ToBase64String(bytes);

        return Evidence.CreateScreenshot(filePath, base64);
    }

    public Task<Evidence> CaptureLogAsync(string logData, TestStep step)
    {
        // Just create log evidence with the data
        return Task.FromResult(Evidence.CreateLog(logData));
    }

    public Task SaveAsync(Evidence evidence, CancellationToken cancellationToken = default)
    {
        // Evidence is already saved during capture
        // This could be used to save to database or cloud storage
        return Task.CompletedTask;
    }
}
