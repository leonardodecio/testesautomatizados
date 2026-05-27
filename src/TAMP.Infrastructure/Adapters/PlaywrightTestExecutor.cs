using Microsoft.Playwright;
using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.ValueObjects;
using System.Text.Json;

namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// Real Playwright implementation of ITestExecutor.
/// Executes browser automation using Microsoft Playwright.
/// </summary>
public class PlaywrightTestExecutor : ITestExecutor
{
    private readonly IEvidenceCollector _evidenceCollector;
    private readonly INotificationService _notificationService;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public PlaywrightTestExecutor(
        IEvidenceCollector evidenceCollector,
        INotificationService notificationService)
    {
        _evidenceCollector = evidenceCollector;
        _notificationService = notificationService;
    }

    public async Task<TestExecution> ExecuteAsync(
        TestCase testCase,
        ExecutionMode mode,
        CancellationToken cancellationToken = default)
    {
        // Create execution
        var execution = testCase.StartExecution(mode, "chromium");
        execution.Start();

        IPage? page = null;

        try
        {
            // Initialize Playwright
            _playwright = await Playwright.CreateAsync();
            
            // Launch browser - usa o IsHeadless do TestCase
            var launchOptions = new BrowserTypeLaunchOptions
            {
                Headless = testCase.IsHeadless,
                SlowMo = !testCase.IsHeadless ? 500 : 0, // Slow down for visibility when headed
            };

            _browser = await _playwright.Chromium.LaunchAsync(launchOptions);
            var context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
                RecordVideoDir = !testCase.IsHeadless ? "videos/" : null,
            });

            page = await context.NewPageAsync();

            // Execute each step
            foreach (var step in testCase.Steps.OrderBy(s => s.SequenceOrder))
            {
                await _notificationService.NotifyStepCompletedAsync(
                    execution.Id, step.Id, "Running", cancellationToken);

                var stepResult = await ExecuteStepAsync(step, page, cancellationToken);
                execution.AddStepResult(stepResult);

                // SEMPRE captura screenshot após cada step
                // Para SWITCH_FRAME, captura o screenshot da página principal
                try
                {
                    var screenshot = await _evidenceCollector.CaptureScreenshotAsync(page, step);
                    stepResult.AddEvidence(screenshot);
                }
                catch (Exception ex)
                {
                    // Log error but continue execution
                    System.Diagnostics.Debug.WriteLine($"Failed to capture screenshot for step {step.Id}: {ex.Message}");
                }

                // If step failed, stop execution
                if (stepResult.Status == TestStatus.Failed)
                {
                    execution.MarkAsFailed(stepResult.ErrorMessage);
                    await _notificationService.NotifyStepCompletedAsync(
                        execution.Id, step.Id, "Failed", cancellationToken);
                    break;
                }

                await _notificationService.NotifyStepCompletedAsync(
                    execution.Id, step.Id, "Success", cancellationToken);
            }

            // Mark as success if all steps passed
            if (execution.Status == TestStatus.Running)
            {
                execution.MarkAsSuccess();
            }
        }
        catch (Exception ex)
        {
            execution.MarkAsFailed(ex.Message);
        }
        finally
        {
            // Cleanup
            if (page != null)
            {
                await page.CloseAsync();
            }
            if (_browser != null)
            {
                await _browser.CloseAsync();
                await _browser.DisposeAsync();
            }
            if (_playwright != null)
            {
                _playwright.Dispose();
            }
        }

        return execution;
    }

    public async Task<StepResult> ExecuteStepAsync(
        TestStep step,
        object browserContext,
        CancellationToken cancellationToken = default)
    {
        var page = browserContext as IPage;
        if (page == null)
        {
            return StepResult.CreateFailed(step.Id, "Invalid browser context");
        }

        var startTime = DateTime.UtcNow;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            // Parse parameters
            var parameters = ParseParameters(step.Parameters);
            
            // Helper para buscar elemento automaticamente em todos os frames.
            // Prioriza elementos VISÍVEIS para evitar falso positivo com elementos
            // ocultos (ex: modais fechados, templates) que possuem o mesmo seletor.
            async Task<ILocator?> FindElementInAllFrames(string selector)
            {
                // Primeiro tenta na página principal
                var locator = page.Locator(selector);
                try
                {
                    // Tenta primeiro apenas visíveis
                    var visibleLocator = page.Locator(selector).Filter(new LocatorFilterOptions { HasNot = null });
                    var visibleCount = await page.Locator(selector).And(page.Locator(":visible")).CountAsync();
                    if (visibleCount > 0)
                        return page.Locator(selector).And(page.Locator(":visible")).First;

                    // Fallback: qualquer elemento no DOM (visível ou não)
                    var count = await locator.CountAsync();
                    if (count > 0)
                        return locator.First;
                }
                catch
                {
                    // Ignora erro e tenta nos frames
                }
                
                // Se não encontrou na página principal, procura em todos os iframes
                foreach (var frame in page.Frames)
                {
                    if (frame == page.MainFrame) continue;
                    
                    try
                    {
                        var frameLocator = frame.Locator(selector);

                        // Tenta primeiro apenas visíveis no frame
                        var visibleCount = await frame.Locator(selector).And(frame.Locator(":visible")).CountAsync();
                        if (visibleCount > 0)
                            return frame.Locator(selector).And(frame.Locator(":visible")).First;

                        // Fallback: qualquer elemento no frame
                        var count = await frameLocator.CountAsync();
                        if (count > 0)
                            return frameLocator.First;
                    }
                    catch
                    {
                        continue;
                    }
                }
                
                return null;
            }

            // Execute based on action type
            switch (step.ActionTypeId)
            {
                case 1: // OPEN_BROWSER
                    // Already opened, just navigate to blank
                    await page.GotoAsync("about:blank");
                    break;

                case 2: // NAVIGATE
                    var url = parameters.GetValueOrDefault("url", "");
                    if (string.IsNullOrEmpty(url))
                    {
                        throw new InvalidOperationException("URL is required for NAVIGATE action");
                    }
                    
                    // Navega com timeout estendido e aguarda até load completo
                    await page.GotoAsync(url, new PageGotoOptions
                    {
                        Timeout = 60000, // 60 segundos para navegação
                        WaitUntil = WaitUntilState.Load // Aguarda evento 'load'
                    });
                    
                    // Aguarda adicional para garantir que scripts/recursos carregaram
                    await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
                    {
                        Timeout = 30000 // 30 segundos para network idle
                    });
                    break;

                case 3: // CLICK
                    var clickSelector = GetSelector(step, parameters);
                    var clickElement = await FindElementInAllFrames(clickSelector);
                    if (clickElement == null)
                        throw new InvalidOperationException($"Element not found: {clickSelector}");
                    await clickElement.ClickAsync(new LocatorClickOptions { Timeout = 30000 });
                    break;

                case 4: // FILL
                    var fillSelector = GetSelector(step, parameters);
                    var fillText = parameters.GetValueOrDefault("text", parameters.GetValueOrDefault("value", ""));
                    var fillElement = await FindElementInAllFrames(fillSelector);
                    if (fillElement == null)
                        throw new InvalidOperationException($"Element not found: {fillSelector}");
                    await fillElement.FillAsync(fillText, new LocatorFillOptions { Timeout = 30000 });
                    break;

                case 5: // SELECT
                    var selectSelector = GetSelector(step, parameters);
                    var selectValue = parameters.GetValueOrDefault("value", "");
                    await page.SelectOptionAsync(selectSelector, selectValue, new PageSelectOptionOptions
                    {
                        Timeout = 30000 // 30 segundos
                    });
                    break;

                case 6: // CHECK
                    var checkSelector = GetSelector(step, parameters);
                    await page.CheckAsync(checkSelector, new PageCheckOptions
                    {
                        Timeout = 30000 // 30 segundos
                    });
                    break;

                case 7: // UNCHECK
                    var uncheckSelector = GetSelector(step, parameters);
                    await page.UncheckAsync(uncheckSelector, new PageUncheckOptions
                    {
                        Timeout = 30000 // 30 segundos
                    });
                    break;

                case 8: // VERIFY_TEXT
                    var verifySelector = GetSelector(step, parameters);
                    var expectedText = parameters.GetValueOrDefault("text", "");
                    var verifyElement = await FindElementInAllFrames(verifySelector);
                    if (verifyElement == null)
                        throw new InvalidOperationException($"Element not found: {verifySelector}");
                    
                    await verifyElement.WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = 30000,
                        State = WaitForSelectorState.Visible
                    });
                    
                    var elementText = await verifyElement.TextContentAsync();
                    if (!elementText?.Contains(expectedText) ?? true)
                    {
                        throw new InvalidOperationException(
                            $"Expected text '{expectedText}' not found. Actual: '{elementText}'");
                    }
                    break;

                case 9: // VERIFY_VISIBLE
                    var visibleSelector = GetSelector(step, parameters);
                    var visibleElement = await FindElementInAllFrames(visibleSelector);
                    if (visibleElement == null)
                        throw new InvalidOperationException($"Element not found: {visibleSelector}");
                    
                    await visibleElement.WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = 30000,
                        State = WaitForSelectorState.Visible
                    });
                    break;

                case 10: // WAIT
                    var waitMs = int.Parse(parameters.GetValueOrDefault("ms", "1000"));
                    await Task.Delay(waitMs, cancellationToken);
                    break;

                case 11: // UPLOAD_FILE
                    var uploadSelector = GetSelector(step, parameters);
                    var filePath = parameters.GetValueOrDefault("file", "");
                    await page.SetInputFilesAsync(uploadSelector, filePath);
                    break;

                case 12: // SWITCH_FRAME (OBSOLETO - busca automática em frames)
                    // Não é mais necessário - a busca automática já procura em todos os iframes
                    // Mantido apenas para compatibilidade com testes antigos
                    await Task.Delay(100);
                    break;

                case 13: // CUSTOM
                    // Execute custom C# code (would need eval or script execution)
                    var script = parameters.GetValueOrDefault("script", "");
                    await page.EvaluateAsync(script);
                    break;

                default:
                    throw new InvalidOperationException($"Unknown action type: {step.ActionTypeId}");
            }

            stopwatch.Stop();
            return StepResult.CreateSuccess(step.Id, startTime, (int)stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return StepResult.CreateFailed(step.Id, ex.Message, ex.StackTrace);
        }
    }

    public async Task<bool> IsReadyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private Dictionary<string, string> ParseParameters(string? parametersJson)
    {
        if (string.IsNullOrWhiteSpace(parametersJson))
        {
            return new Dictionary<string, string>();
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(parametersJson)
                   ?? new Dictionary<string, string>();
        }
        catch
        {
            return new Dictionary<string, string>();
        }
    }

    private string GetSelector(TestStep step, Dictionary<string, string> parameters)
    {
        // Try to get selector from parameters first
        if (parameters.TryGetValue("selector", out var selector) && !string.IsNullOrEmpty(selector))
        {
            return selector;
        }

        // TODO: Get selector from Element using strategies (ID, CSS, XPath, etc.)
        // For now, require selector in parameters
        throw new InvalidOperationException("Selector is required in parameters or Element must be defined");
    }

    // === Shared Context Methods for Scenario Execution ===

    public async Task<object> InitializeSharedContextAsync(bool headless, CancellationToken cancellationToken = default)
    {
        // Initialize Playwright
        _playwright = await Playwright.CreateAsync();

        // Launch browser
        var launchOptions = new BrowserTypeLaunchOptions
        {
            Headless = headless,
            SlowMo = !headless ? 500 : 0,
        };

        _browser = await _playwright.Chromium.LaunchAsync(launchOptions);
        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            RecordVideoDir = !headless ? "videos/" : null,
        });

        var page = await context.NewPageAsync();

        return page; // Return the page as the shared context
    }

    public async Task<TestExecution> ExecuteWithSharedContextAsync(
        TestCase testCase,
        object sharedContext,
        ExecutionMode mode,
        CancellationToken cancellationToken = default)
    {
        var page = sharedContext as IPage;
        if (page == null)
        {
            throw new InvalidOperationException("Invalid shared context - expected IPage");
        }

        // Create execution
        var execution = testCase.StartExecution(mode, "chromium");
        execution.Start();

        try
        {
            // Execute each step using the shared page context
            foreach (var step in testCase.Steps.OrderBy(s => s.SequenceOrder))
            {
                await _notificationService.NotifyStepCompletedAsync(
                    execution.Id, step.Id, "Running", cancellationToken);

                var stepResult = await ExecuteStepAsync(step, page, cancellationToken);
                execution.AddStepResult(stepResult);

                // Capture screenshot
                try
                {
                    var screenshot = await _evidenceCollector.CaptureScreenshotAsync(page, step);
                    stepResult.AddEvidence(screenshot);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to capture screenshot for step {step.Id}: {ex.Message}");
                }

                // If step failed, stop execution
                if (stepResult.Status == TestStatus.Failed)
                {
                    execution.MarkAsFailed(stepResult.ErrorMessage);
                    await _notificationService.NotifyStepCompletedAsync(
                        execution.Id, step.Id, "Failed", cancellationToken);
                    break;
                }

                await _notificationService.NotifyStepCompletedAsync(
                    execution.Id, step.Id, "Success", cancellationToken);
            }

            // Mark as success if all steps passed
            if (execution.Status == TestStatus.Running)
            {
                execution.MarkAsSuccess();
            }
        }
        catch (Exception ex)
        {
            execution.MarkAsFailed(ex.Message);
        }

        // NOTE: We do NOT close the page/browser here - that's done in CleanupSharedContextAsync

        return execution;
    }

    public async Task CleanupSharedContextAsync(object sharedContext, CancellationToken cancellationToken = default)
    {
        var page = sharedContext as IPage;
        
        try
        {
            if (page != null)
            {
                await page.CloseAsync();
            }

            if (_browser != null)
            {
                await _browser.CloseAsync();
                await _browser.DisposeAsync();
            }

            if (_playwright != null)
            {
                _playwright.Dispose();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error during cleanup: {ex.Message}");
        }
    }
}
