namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// Contexto de execução compartilhado entre steps de teste de API.
/// Análogo ao IPage do Playwright para testes de UI.
/// Carrega o HttpClient, variáveis de sessão e a última resposta HTTP recebida.
/// </summary>
public class ApiExecutionContext : IDisposable
{
    public HttpClient HttpClient { get; init; } = new();

    /// <summary>
    /// Variáveis de sessão extraídas de responses anteriores via EXTRACT_VALUE
    /// ou definidas manualmente via SET_VARIABLE.
    /// Sintaxe de substituição nos parâmetros: {{nomeDaVariavel}}
    /// </summary>
    public Dictionary<string, string> Variables { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Resposta da última chamada HTTP executada (action HTTP_REQUEST).
    /// Acessada pelos steps ASSERT_STATUS, ASSERT_BODY, ASSERT_HEADER,
    /// EXTRACT_VALUE e ASSERT_RESPONSE_TIME.
    /// </summary>
    public ApiResponse? LastResponse { get; set; }

    public void Dispose() => HttpClient.Dispose();
}

/// <summary>
/// Dados estruturados de uma resposta HTTP capturada durante a execução.
/// Armazenada em ApiExecutionContext.LastResponse após cada HTTP_REQUEST.
/// </summary>
public class ApiResponse
{
    public int StatusCode { get; init; }
    public Dictionary<string, string> Headers { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public string Body { get; init; } = string.Empty;
    public long DurationMs { get; init; }

    // Dados do request — usados para montar a evidência
    public string RequestMethod { get; init; } = string.Empty;
    public string RequestUrl { get; init; } = string.Empty;
    public string? RequestBody { get; init; }
    public Dictionary<string, string> RequestHeaders { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
