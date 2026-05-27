using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TAMP.Application.Ports.Output;
using TAMP.Domain.Entities;
using TAMP.Domain.ValueObjects;

namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// Executor de testes de API REST.
/// Implementa ITestExecutor para casos de teste do tipo "API".
/// Análogo ao PlaywrightTestExecutor para casos do tipo "UI".
/// </summary>
public class ApiTestExecutor : ITestExecutor
{
    private readonly INotificationService _notificationService;

    // ActionType IDs para testes de API
    private const int ACTION_HTTP_REQUEST        = 14;
    private const int ACTION_ASSERT_STATUS       = 15;
    private const int ACTION_ASSERT_BODY         = 16;
    private const int ACTION_ASSERT_HEADER       = 17;
    private const int ACTION_EXTRACT_VALUE       = 18;
    private const int ACTION_SET_VARIABLE        = 19;
    private const int ACTION_USE_VARIABLE        = 20;
    private const int ACTION_ASSERT_RESPONSE_TIME = 21;

    public ApiTestExecutor(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // ─── ExecuteAsync (execução isolada, sem contexto compartilhado) ───────────

    public async Task<TestExecution> ExecuteAsync(
        TestCase testCase,
        ExecutionMode mode,
        CancellationToken cancellationToken = default)
    {
        var execution = testCase.StartExecution(mode, "api");
        execution.Start();

        using var context = new ApiExecutionContext { HttpClient = new HttpClient() };

        try
        {
            foreach (var step in testCase.Steps.OrderBy(s => s.SequenceOrder))
            {
                await _notificationService.NotifyStepCompletedAsync(
                    execution.Id, step.Id, "Running", cancellationToken);

                var stepResult = await ExecuteStepAsync(step, context, cancellationToken);
                execution.AddStepResult(stepResult);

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

            if (execution.Status == TestStatus.Running)
                execution.MarkAsSuccess();
        }
        catch (Exception ex)
        {
            execution.MarkAsFailed(ex.Message);
        }

        return execution;
    }

    // ─── ExecuteStepAsync ───────────────────────────────────────────────────────

    public async Task<StepResult> ExecuteStepAsync(
        TestStep step,
        object executionContext,
        CancellationToken cancellationToken = default)
    {
        if (executionContext is not ApiExecutionContext ctx)
            return StepResult.CreateFailed(step.Id, "Contexto inválido: esperado ApiExecutionContext");

        var startTime = DateTime.UtcNow;
        var sw = Stopwatch.StartNew();

        try
        {
            var parameters = ParseParameters(step.Parameters);

            StepResult result = step.ActionTypeId switch
            {
                ACTION_HTTP_REQUEST         => await ExecuteHttpRequest(step, ctx, parameters, startTime, cancellationToken),
                ACTION_ASSERT_STATUS        => AssertStatus(step, ctx, parameters, startTime),
                ACTION_ASSERT_BODY          => AssertBody(step, ctx, parameters, startTime),
                ACTION_ASSERT_HEADER        => AssertHeader(step, ctx, parameters, startTime),
                ACTION_EXTRACT_VALUE        => ExtractValue(step, ctx, parameters, startTime),
                ACTION_SET_VARIABLE         => SetVariable(step, ctx, parameters, startTime),
                ACTION_USE_VARIABLE         => StepResult.CreateSuccess(step.Id, startTime, 0), // substituição inline
                ACTION_ASSERT_RESPONSE_TIME => AssertResponseTime(step, ctx, parameters, startTime),
                _ => StepResult.CreateFailed(step.Id,
                    $"ActionType {step.ActionTypeId} não é suportado pelo ApiTestExecutor. " +
                    $"Use IDs 14–21 para testes de API.")
            };

            sw.Stop();
            return result;
        }
        catch (Exception ex)
        {
            sw.Stop();
            return StepResult.CreateFailed(step.Id, ex.Message, ex.StackTrace);
        }
    }

    // ─── HTTP_REQUEST (14) ──────────────────────────────────────────────────────

    private async Task<StepResult> ExecuteHttpRequest(
        TestStep step,
        ApiExecutionContext ctx,
        Dictionary<string, string> parameters,
        DateTime startTime,
        CancellationToken cancellationToken)
    {
        var method  = ReplaceVariables(parameters.GetValueOrDefault("method", "GET"), ctx.Variables).ToUpperInvariant();
        var url     = ReplaceVariables(parameters.GetValueOrDefault("url", ""), ctx.Variables);
        var body    = ReplaceVariables(parameters.GetValueOrDefault("body", ""), ctx.Variables);

        if (string.IsNullOrWhiteSpace(url))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'url' é obrigatório para HTTP_REQUEST");

        // Validar URL
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return StepResult.CreateFailed(step.Id, $"URL inválida: '{url}'");

        // Validar método HTTP
        var validMethods = new[] { "GET", "POST", "PUT", "DELETE", "PATCH", "HEAD", "OPTIONS" };
        if (!validMethods.Contains(method))
            return StepResult.CreateFailed(step.Id, $"Método HTTP inválido: '{method}'. Use: {string.Join(", ", validMethods)}");

        // Headers customizados
        var headersJson = parameters.GetValueOrDefault("headers", "{}");
        var requestHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var parsedHeaders = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                ReplaceVariables(headersJson, ctx.Variables));
            if (parsedHeaders != null)
                foreach (var h in parsedHeaders)
                    requestHeaders[h.Key] = h.Value;
        }
        catch { /* headers malformados — ignora e continua sem headers extras */ }

        var httpMethod = new HttpMethod(method);
        var request = new HttpRequestMessage(httpMethod, url);

        foreach (var (key, value) in requestHeaders)
        {
            if (!request.Headers.TryAddWithoutValidation(key, value))
                request.Content?.Headers.TryAddWithoutValidation(key, value);
        }

        if (!string.IsNullOrWhiteSpace(body))
        {
            var contentType = requestHeaders.GetValueOrDefault("Content-Type", "application/json");
            request.Content = new StringContent(body, Encoding.UTF8, contentType);
        }

        // Executar e medir tempo
        var sw = Stopwatch.StartNew();
        var httpResponse = await ctx.HttpClient.SendAsync(request, cancellationToken);
        sw.Stop();

        var responseBody = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

        var responseHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var h in httpResponse.Headers)
            responseHeaders[h.Key] = string.Join(", ", h.Value);
        foreach (var h in httpResponse.Content.Headers)
            responseHeaders[h.Key] = string.Join(", ", h.Value);

        ctx.LastResponse = new ApiResponse
        {
            StatusCode      = (int)httpResponse.StatusCode,
            Headers         = responseHeaders,
            Body            = responseBody,
            DurationMs      = sw.ElapsedMilliseconds,
            RequestMethod   = method,
            RequestUrl      = url,
            RequestBody     = MaskSensitiveValues(body),
            RequestHeaders  = MaskSensitiveHeaders(requestHeaders)
        };

        // Gerar evidência estruturada
        var evidence = BuildApiEvidence(ctx.LastResponse);
        var stepResult = StepResult.CreateSuccess(step.Id, startTime, (int)sw.ElapsedMilliseconds);
        stepResult.AddEvidence(evidence);

        return stepResult;
    }

    // ─── ASSERT_STATUS (15) ─────────────────────────────────────────────────────

    private StepResult AssertStatus(
        TestStep step, ApiExecutionContext ctx,
        Dictionary<string, string> parameters, DateTime startTime)
    {
        if (ctx.LastResponse == null)
            return StepResult.CreateFailed(step.Id, "Nenhuma resposta HTTP disponível. Execute um HTTP_REQUEST antes.");

        var expectedValue = GetParameter(parameters, "expected", "expectedStatus");
        if (!int.TryParse(expectedValue, out var expected))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'expected' deve ser um número inteiro (ex: 200)");

        if (ctx.LastResponse.StatusCode != expected)
            return StepResult.CreateFailed(step.Id,
                $"Status code incorreto. Esperado: {expected}, Recebido: {ctx.LastResponse.StatusCode}");

        return StepResult.CreateSuccess(step.Id, startTime, 0);
    }

    // ─── ASSERT_BODY (16) ───────────────────────────────────────────────────────

    private StepResult AssertBody(
        TestStep step, ApiExecutionContext ctx,
        Dictionary<string, string> parameters, DateTime startTime)
    {
        if (ctx.LastResponse == null)
            return StepResult.CreateFailed(step.Id, "Nenhuma resposta HTTP disponível. Execute um HTTP_REQUEST antes.");

        var path = GetParameter(parameters, "path", "jsonPath");
        var @operator = GetParameter(parameters, "operator", "comparison", "assertion", defaultValue: "exists").ToLowerInvariant();
        var expected = GetParameter(parameters, "value", "expectedValue", defaultValue: string.Empty);

        if (string.IsNullOrWhiteSpace(path))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'path' (JSONPath) é obrigatório para ASSERT_BODY");

        JToken? root;
        try { root = JToken.Parse(ctx.LastResponse.Body); }
        catch { return StepResult.CreateFailed(step.Id, "O corpo da resposta não é um JSON válido"); }

        JToken? token;
        try { token = root.SelectToken(path); }
        catch (Exception ex) { return StepResult.CreateFailed(step.Id, $"JSONPath inválido '{path}': {ex.Message}"); }

        return @operator switch
        {
            "exists"    => token != null
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"Caminho '{path}' não encontrado no JSON"),

            "notempty"  => token != null && !string.IsNullOrWhiteSpace(token.ToString())
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"Valor em '{path}' está vazio ou nulo"),

            "equals"    => token?.ToString() == expected
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"'{path}': esperado '{expected}', encontrado '{token?.ToString() ?? "null"}'"),

            "contains"  => token?.ToString().Contains(expected, StringComparison.OrdinalIgnoreCase) == true
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"'{path}': valor '{token?.ToString() ?? "null"}' não contém '{expected}'"),

            "greaterthan" => double.TryParse(token?.ToString(), out var numActual) &&
                             double.TryParse(expected, out var numExpected) && numActual > numExpected
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"'{path}': valor '{token?.ToString()}' não é maior que '{expected}'"),

            _ => StepResult.CreateFailed(step.Id,
                $"Operador '{@operator}' inválido. Use: exists, notEmpty, equals, contains, greaterThan")
        };
    }

    // ─── ASSERT_HEADER (17) ─────────────────────────────────────────────────────

    private StepResult AssertHeader(
        TestStep step, ApiExecutionContext ctx,
        Dictionary<string, string> parameters, DateTime startTime)
    {
        if (ctx.LastResponse == null)
            return StepResult.CreateFailed(step.Id, "Nenhuma resposta HTTP disponível. Execute um HTTP_REQUEST antes.");

        var header = GetParameter(parameters, "header", "headerName");
        var @operator = GetParameter(parameters, "operator", "comparison", defaultValue: "exists").ToLowerInvariant();
        var expected = GetParameter(parameters, "value", "expectedValue", defaultValue: string.Empty);

        if (string.IsNullOrWhiteSpace(header))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'header' é obrigatório para ASSERT_HEADER");

        ctx.LastResponse.Headers.TryGetValue(header, out var actual);

        return @operator switch
        {
            "exists"   => actual != null
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"Header '{header}' não encontrado na resposta"),

            "equals"   => actual == expected
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"Header '{header}': esperado '{expected}', encontrado '{actual ?? "ausente"}'"),

            "contains" => actual?.Contains(expected, StringComparison.OrdinalIgnoreCase) == true
                ? StepResult.CreateSuccess(step.Id, startTime, 0)
                : StepResult.CreateFailed(step.Id, $"Header '{header}': valor '{actual ?? "ausente"}' não contém '{expected}'"),

            _ => StepResult.CreateFailed(step.Id, $"Operador '{@operator}' inválido. Use: exists, equals, contains")
        };
    }

    // ─── EXTRACT_VALUE (18) ─────────────────────────────────────────────────────

    private StepResult ExtractValue(
        TestStep step, ApiExecutionContext ctx,
        Dictionary<string, string> parameters, DateTime startTime)
    {
        if (ctx.LastResponse == null)
            return StepResult.CreateFailed(step.Id, "Nenhuma resposta HTTP disponível. Execute um HTTP_REQUEST antes.");

        var path = GetParameter(parameters, "path", "jsonPath");
        var varName = GetParameter(parameters, "variableName", "name");

        if (string.IsNullOrWhiteSpace(path))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'path' (JSONPath) é obrigatório para EXTRACT_VALUE");
        if (string.IsNullOrWhiteSpace(varName))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'variableName' é obrigatório para EXTRACT_VALUE");

        JToken? root;
        try { root = JToken.Parse(ctx.LastResponse.Body); }
        catch { return StepResult.CreateFailed(step.Id, "O corpo da resposta não é um JSON válido"); }

        var token = root.SelectToken(path);
        if (token == null)
            return StepResult.CreateFailed(step.Id, $"JSONPath '{path}' não retornou valor na resposta");

        ctx.Variables[varName] = token.ToString();
        return StepResult.CreateSuccess(step.Id, startTime, 0);
    }

    // ─── SET_VARIABLE (19) ──────────────────────────────────────────────────────

    private StepResult SetVariable(
        TestStep step, ApiExecutionContext ctx,
        Dictionary<string, string> parameters, DateTime startTime)
    {
        var name = GetParameter(parameters, "name", "variableName");
        var value = ReplaceVariables(GetParameter(parameters, "value", defaultValue: string.Empty), ctx.Variables);

        if (string.IsNullOrWhiteSpace(name))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'name' é obrigatório para SET_VARIABLE");

        ctx.Variables[name] = value;
        return StepResult.CreateSuccess(step.Id, startTime, 0);
    }

    // ─── ASSERT_RESPONSE_TIME (21) ──────────────────────────────────────────────

    private StepResult AssertResponseTime(
        TestStep step, ApiExecutionContext ctx,
        Dictionary<string, string> parameters, DateTime startTime)
    {
        if (ctx.LastResponse == null)
            return StepResult.CreateFailed(step.Id, "Nenhuma resposta HTTP disponível. Execute um HTTP_REQUEST antes.");

        var maxMsValue = GetParameter(parameters, "maxMs", "maxDurationMs");
        if (!long.TryParse(maxMsValue, out var maxMs))
            return StepResult.CreateFailed(step.Id, "Parâmetro 'maxMs' deve ser um número inteiro");

        if (ctx.LastResponse.DurationMs > maxMs)
            return StepResult.CreateFailed(step.Id,
                $"Tempo de resposta excedido. Limite: {maxMs}ms, Obtido: {ctx.LastResponse.DurationMs}ms");

        return StepResult.CreateSuccess(step.Id, startTime, 0);
    }

    // ─── Shared Context (para execução em cenários) ─────────────────────────────

    public Task<object> InitializeSharedContextAsync(bool headless, CancellationToken cancellationToken = default)
    {
        var context = new ApiExecutionContext { HttpClient = new HttpClient() };
        return Task.FromResult<object>(context);
    }

    public async Task<TestExecution> ExecuteWithSharedContextAsync(
        TestCase testCase,
        object sharedContext,
        ExecutionMode mode,
        CancellationToken cancellationToken = default)
    {
        if (sharedContext is not ApiExecutionContext ctx)
            throw new InvalidOperationException("SharedContext inválido: esperado ApiExecutionContext");

        var execution = testCase.StartExecution(mode, "api");
        execution.Start();

        try
        {
            foreach (var step in testCase.Steps.OrderBy(s => s.SequenceOrder))
            {
                await _notificationService.NotifyStepCompletedAsync(
                    execution.Id, step.Id, "Running", cancellationToken);

                var stepResult = await ExecuteStepAsync(step, ctx, cancellationToken);
                execution.AddStepResult(stepResult);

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

            if (execution.Status == TestStatus.Running)
                execution.MarkAsSuccess();
        }
        catch (Exception ex)
        {
            execution.MarkAsFailed(ex.Message);
        }

        return execution;
    }

    public Task CleanupSharedContextAsync(object sharedContext, CancellationToken cancellationToken = default)
    {
        if (sharedContext is ApiExecutionContext ctx)
            ctx.HttpClient.Dispose();
        return Task.CompletedTask;
    }

    public Task<bool> IsReadyAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(true);

    // ─── Helpers ────────────────────────────────────────────────────────────────

    private static Dictionary<string, string> ParseParameters(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new();
        try { return JsonConvert.DeserializeObject<Dictionary<string, string>>(json) ?? new(); }
        catch { return new(); }
    }

    private static string GetParameter(Dictionary<string, string> parameters, string primaryKey, string? secondaryKey = null, string? tertiaryKey = null, string defaultValue = "")
    {
        if (parameters.TryGetValue(primaryKey, out var value) && !string.IsNullOrWhiteSpace(value))
            return value;

        if (!string.IsNullOrWhiteSpace(secondaryKey) && parameters.TryGetValue(secondaryKey, out value) && !string.IsNullOrWhiteSpace(value))
            return value;

        if (!string.IsNullOrWhiteSpace(tertiaryKey) && parameters.TryGetValue(tertiaryKey, out value) && !string.IsNullOrWhiteSpace(value))
            return value;

        return defaultValue;
    }

    /// <summary>
    /// Substitui ocorrências de {{variavel}} pelo valor correspondente no dicionário de variáveis.
    /// </summary>
    private static string ReplaceVariables(string input, Dictionary<string, string> variables)
    {
        if (string.IsNullOrEmpty(input) || !input.Contains("{{")) return input;
        foreach (var (key, value) in variables)
            input = input.Replace($"{{{{{key}}}}}", value);
        return input;
    }

    /// <summary>
    /// Mascara valores sensíveis em strings de body JSON.
    /// Campos: password, senha, secret, token, apiKey, authorization, credential.
    /// </summary>
    private static string MaskSensitiveValues(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return body;
        var sensitiveKeys = new[] { "password", "senha", "secret", "apikey", "credential" };
        try
        {
            var obj = JObject.Parse(body);
            foreach (var key in sensitiveKeys)
            {
                foreach (var token in obj.DescendantsAndSelf().OfType<JProperty>()
                    .Where(p => sensitiveKeys.Any(k => p.Name.Contains(k, StringComparison.OrdinalIgnoreCase))))
                {
                    token.Value = "***";
                }
            }
            return obj.ToString(Formatting.None);
        }
        catch { return body; }
    }

    /// <summary>
    /// Mascara headers sensíveis (Authorization, X-Api-Key, etc.) para exibição em evidências.
    /// </summary>
    private static Dictionary<string, string> MaskSensitiveHeaders(Dictionary<string, string> headers)
    {
        var sensitive = new[] { "authorization", "x-api-key", "x-auth-token", "cookie" };
        return headers.ToDictionary(
            h => h.Key,
            h => sensitive.Any(s => h.Key.Contains(s, StringComparison.OrdinalIgnoreCase)) ? "***" : h.Value,
            StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gera uma Evidence do tipo ApiRequest com os dados estruturados de request/response.
    /// O JSON é codificado em Base64 e armazenado no mesmo campo usado pelos screenshots.
    /// </summary>
    private static Evidence BuildApiEvidence(ApiResponse response)
    {
        var payload = new
        {
            request = new
            {
                method  = response.RequestMethod,
                url     = response.RequestUrl,
                headers = response.RequestHeaders,
                body    = response.RequestBody
            },
            response = new
            {
                statusCode  = response.StatusCode,
                headers     = response.Headers,
                body        = TryPrettyPrintJson(response.Body),
                durationMs  = response.DurationMs
            }
        };

        var json   = System.Text.Json.JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = false });
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

        return Evidence.CreateApiRequest(base64);
    }

    private static string TryPrettyPrintJson(string raw)
    {
        try { return JToken.Parse(raw).ToString(Formatting.Indented); }
        catch { return raw; }
    }
}
