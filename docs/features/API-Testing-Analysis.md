# 🔌 Análise: Testes Automatizados de API no TAMP

**Data:** 26 de Maio de 2026  
**Tipo:** Análise Técnica — Não Implementado  
**Objetivo:** Documentar o que seria necessário para suportar testes de API na plataforma TAMP

---

## 1. Contexto da Arquitetura Atual

A plataforma já possui uma estrutura extensível baseada em **Hexagonal Architecture** com os seguintes pontos de extensão naturais:

```
ITestExecutor (Port)
    └── PlaywrightTestExecutor  ← testes de UI (atual)
    └── [ApiTestExecutor]       ← testes de API (proposto)

ActionType (tabela no banco)
    └── IDs 1–13 = ações de UI (atual)
    └── IDs 14–N  = ações de API (proposto)

StepResult + Evidence
    └── EvidenceType.Screenshot ← evidência visual (atual)
    └── EvidenceType.ApiRequest ← evidência de request/response (proposto)
```

O `ITestExecutor` já é uma porta de saída (Output Port) com `ExecuteStepAsync(TestStep, object context)`, onde o `context` é genérico (`object`). Isso permite que um executor de API receba um `HttpClient` configurado como contexto, sem alterar o contrato.

---

## 2. Estratégias de Teste de API

### 2.1 Teste de Contrato (Contract Testing)
Verifica se a API responde conforme o contrato definido (status code, schema, campos obrigatórios).

```
Passo 1: HTTP_REQUEST  →  POST /api/login  { body: {...} }
Passo 2: ASSERT_STATUS →  Espera: 200
Passo 3: ASSERT_BODY   →  $.token existe e não é vazio
Passo 4: EXTRACT_VALUE →  Salva $.token em variável "authToken"
```

### 2.2 Teste de Fluxo (API Flow Testing)
Encadeia múltiplas chamadas onde o resultado de uma alimenta a próxima, igual ao que o cenário de testes faz com o browser — mas com HTTP.

```
Passo 1: HTTP_REQUEST  →  POST /api/users   → Cria usuário
Passo 2: EXTRACT_VALUE →  Captura $.id → salva como "userId"
Passo 3: HTTP_REQUEST  →  GET /api/users/{userId}  (usa variável)
Passo 4: ASSERT_BODY   →  $.name == "João Silva"
Passo 5: HTTP_REQUEST  →  DELETE /api/users/{userId}
Passo 6: ASSERT_STATUS →  204
```

### 2.3 Teste de Regressão de API
Executa suite completa de endpoints para garantir que nenhum contrato foi quebrado após um deploy.

### 2.4 Teste Misto UI + API
O cenário de testes já encadeia casos de teste. Um caso pode ser UI (Playwright) e o próximo pode ser API, compartilhando variáveis entre eles — ex: criar dados via API e validar na tela.

---

## 3. Novos Action Types Necessários

Os `ActionTypes` são configurados no banco e lidos pelo executor. Seria necessário inserir novos registros e implementar os `case` correspondentes no `ApiTestExecutor`.

| ID | Code | Nome | Parâmetros |
|----|------|------|------------|
| 14 | `HTTP_REQUEST` | Requisição HTTP | `method`, `url`, `headers` (JSON), `body` (JSON), `timeoutMs` |
| 15 | `ASSERT_STATUS` | Verificar Status Code | `expected` (ex: `200`, `201`, `204`) |
| 16 | `ASSERT_BODY` | Verificar Corpo da Resposta | `path` (JSONPath), `operator` (`equals`, `contains`, `exists`, `notEmpty`), `value` |
| 17 | `ASSERT_HEADER` | Verificar Header da Resposta | `header` (ex: `Content-Type`), `operator`, `value` |
| 18 | `EXTRACT_VALUE` | Extrair Valor da Resposta | `path` (JSONPath ex: `$.data.id`), `variableName` |
| 19 | `SET_VARIABLE` | Definir Variável | `name`, `value` — para constantes reutilizáveis |
| 20 | `USE_VARIABLE` | Usar Variável em Parâmetro | Substituição inline: `{{authToken}}` |
| 21 | `ASSERT_RESPONSE_TIME` | Verificar Tempo de Resposta | `maxMs` — SLA de performance |

### Exemplo de parâmetros para `HTTP_REQUEST`
```json
{
  "method": "POST",
  "url": "https://api.meuapp.com/v1/login",
  "headers": {
    "Content-Type": "application/json",
    "X-Api-Key": "{{apiKey}}"
  },
  "body": {
    "username": "admin",
    "password": "{{adminPassword}}"
  },
  "timeoutMs": 10000
}
```

---

## 4. Mudanças no Domain e Application

### 4.1 Contexto de Execução de API (`ApiExecutionContext`)

Assim como a UI usa `IPage` do Playwright como contexto compartilhado, os testes de API precisam de um contexto que carregue:
- `HttpClient` configurado (base URL, certificados, proxy)
- Dicionário de variáveis da sessão (`Dictionary<string, string>`)
- Última resposta recebida (`HttpResponseMessage + string body`) — para que os passos de assert acessem sem refazer a chamada

```csharp
public class ApiExecutionContext
{
    public HttpClient HttpClient { get; init; }
    public Dictionary<string, string> Variables { get; } = new();
    public ApiResponse? LastResponse { get; set; }
}

public class ApiResponse
{
    public int StatusCode { get; init; }
    public Dictionary<string, string> Headers { get; init; }
    public string Body { get; init; }
    public long DurationMs { get; init; }
}
```

### 4.2 Novo `EvidenceType`

O `EvidenceType` atual suporta `Screenshot` e `Log`. Para API seria necessário adicionar:

```csharp
// Em TAMP.Domain/ValueObjects/TestStatus.cs
public enum EvidenceType
{
    Screenshot = 1,
    Log = 2,
    ApiRequest = 3,   // NOVO: payload enviado + recebido estruturado
}
```

A evidência de `ApiRequest` armazenaria um JSON estruturado em `Base64Data`, contendo:

```json
{
  "request": {
    "method": "POST",
    "url": "https://api.meuapp.com/v1/login",
    "headers": { "Content-Type": "application/json" },
    "body": "{ \"username\": \"admin\" }"
  },
  "response": {
    "statusCode": 200,
    "headers": { "Content-Type": "application/json; charset=utf-8" },
    "body": "{ \"token\": \"eyJhbGci...\" }",
    "durationMs": 243
  },
  "assertions": [
    { "type": "ASSERT_STATUS", "expected": "200", "actual": "200", "passed": true },
    { "type": "ASSERT_BODY",   "path": "$.token", "operator": "notEmpty", "actual": "eyJhbGci...", "passed": true }
  ],
  "variables": {
    "authToken": "eyJhbGci..."
  }
}
```

### 4.3 `IApiTestExecutor` — Porta Separada ou Mesma Porta?

**Opção A — Mesma porta `ITestExecutor` (recomendada)**

Mantém a consistência. O `TestCase` carrega uma propriedade `TestType` (`UI` ou `API`), e o DI resolve o executor correto:

```csharp
// Program.cs
services.AddKeyedScoped<ITestExecutor, PlaywrightTestExecutor>("UI");
services.AddKeyedScoped<ITestExecutor, ApiTestExecutor>("API");
```

```csharp
// ExecuteTestUseCase.cs
var executorKey = testCase.TestType == "API" ? "API" : "UI";
var executor = serviceProvider.GetRequiredKeyedService<ITestExecutor>(executorKey);
```

**Opção B — Porta separada `IApiTestExecutor`**

Mais explícito, mas duplica a interface e os use cases. Indicado somente se os contratos divergirem muito.

**Recomendação:** Opção A. A assinatura de `ExecuteStepAsync(TestStep, object context)` é suficientemente genérica para passar tanto `IPage` quanto `ApiExecutionContext`.

---

## 5. Novo `ApiTestExecutor`

Estrutura geral do executor, análoga ao `PlaywrightTestExecutor`:

```csharp
public class ApiTestExecutor : ITestExecutor
{
    public async Task<object> InitializeSharedContextAsync(bool headless, CancellationToken ct)
    {
        var httpClient = new HttpClient();
        return new ApiExecutionContext { HttpClient = httpClient };
    }

    public async Task<StepResult> ExecuteStepAsync(TestStep step, object context, CancellationToken ct)
    {
        var ctx = (ApiExecutionContext)context;
        var parameters = ParseParameters(step.Parameters);

        return step.ActionTypeId switch
        {
            14 => await ExecuteHttpRequest(ctx, parameters, ct),
            15 => await AssertStatus(ctx, parameters),
            16 => await AssertBody(ctx, parameters),
            17 => await AssertHeader(ctx, parameters),
            18 => await ExtractValue(ctx, parameters),
            19 => await SetVariable(ctx, parameters),
            21 => await AssertResponseTime(ctx, parameters),
            _  => StepResult.CreateFailed(step.Id, $"ActionType {step.ActionTypeId} não suportado pelo ApiTestExecutor")
        };
    }

    private async Task<StepResult> ExecuteHttpRequest(ApiExecutionContext ctx, ...)
    {
        // 1. Substituir variáveis nos parâmetros: {{authToken}} → valor real
        // 2. Fazer a chamada HTTP com HttpClient
        // 3. Medir duração
        // 4. Armazenar em ctx.LastResponse
        // 5. Gerar evidência (EvidenceType.ApiRequest) com request + response
    }

    private async Task<StepResult> AssertBody(ApiExecutionContext ctx, ...)
    {
        // 1. Fazer parse JSON do ctx.LastResponse.Body
        // 2. Avaliar JSONPath (ex: $.data.id)  ← biblioteca Newtonsoft.Json ou System.Text.Json + JsonPath
        // 3. Aplicar operador (equals, contains, exists, notEmpty)
        // 4. Retornar Success ou Failed com mensagem clara do que era esperado vs. atual
    }
}
```

### Biblioteca recomendada para JSONPath
- **`Newtonsoft.Json`** com `SelectToken()` — já amplamente usado no ecossistema .NET, suporte maduro a JSONPath
- Alternativa: **`JsonPath.Net`** (compatível com System.Text.Json, mais moderna)

---

## 6. Mudanças no Banco de Dados

### 6.1 Novo campo `TestType` na tabela `TestCases`

```sql
ALTER TABLE TestCases
ADD TestType NVARCHAR(10) NOT NULL DEFAULT 'UI';
-- Valores: 'UI' | 'API'
```

**Migration EF Core:**
```csharp
migrationBuilder.AddColumn<string>(
    name: "TestType",
    table: "TestCases",
    type: "nvarchar(10)",
    nullable: false,
    defaultValue: "UI");
```

### 6.2 Novos registros em `ActionTypes`

```sql
INSERT INTO ActionTypes (Id, Code, Name, Description) VALUES
(14, 'HTTP_REQUEST',       'Requisição HTTP',              'Executa uma chamada HTTP (GET, POST, PUT, DELETE, PATCH)'),
(15, 'ASSERT_STATUS',      'Verificar Status Code',        'Verifica o status code da última resposta HTTP'),
(16, 'ASSERT_BODY',        'Verificar Corpo da Resposta',  'Verifica valor no corpo JSON usando JSONPath'),
(17, 'ASSERT_HEADER',      'Verificar Header',             'Verifica valor em um header da resposta'),
(18, 'EXTRACT_VALUE',      'Extrair Valor',                'Extrai valor do JSON e salva em variável de sessão'),
(19, 'SET_VARIABLE',       'Definir Variável',             'Define uma variável de sessão com valor fixo'),
(20, 'USE_VARIABLE',       'Usar Variável',                'Referencia variável com sintaxe {{nomeDaVariavel}}'),
(21, 'ASSERT_RESPONSE_TIME','Verificar Tempo de Resposta', 'Falha se a resposta demorar mais que o limite em ms');
```

### 6.3 Campo `TestType` na entidade de domínio

```csharp
// TAMP.Domain/Entities/TestCase.cs
public string TestType { get; private set; } = "UI"; // "UI" | "API"
```

---

## 7. Mudanças no Frontend

### 7.1 Criação de Caso de Teste

Adicionar seletor de tipo no formulário de criação:

```
┌─────────────────────────────────────────────────────┐
│  Tipo de Teste                                      │
│  ○ Interface (UI)   ● API REST                      │
└─────────────────────────────────────────────────────┘
```

### 7.2 Filtro de Action Types no Builder

O `TestCaseBuilder` deve exibir apenas actions compatíveis com o tipo do caso:
- **UI:** ActionTypes 1–13 (atual)
- **API:** ActionTypes 14–21 (novos)

### 7.3 Formulário de parâmetros contextual por Action Type

Cada action de API tem parâmetros complexos. O formulário deve ser específico por tipo:

**HTTP_REQUEST:**
```
Método: [GET ▼]   URL: [https://api.exemplo.com/users/{{userId}}]
Headers: [+ Adicionar Header]  ┌──────────────┬──────────────────────┐
                               │ Authorization │ Bearer {{authToken}} │
                               └──────────────┴──────────────────────┘
Body (JSON):
┌──────────────────────────────────────┐
│ {                                    │
│   "username": "admin",               │
│   "password": "{{adminPassword}}"   │
│ }                                    │
└──────────────────────────────────────┘
```

**ASSERT_BODY:**
```
JSONPath: [$.data.token]
Operador: [não está vazio ▼]
Valor esperado: [______]  ← desabilitado para "exists"/"notEmpty"
```

**EXTRACT_VALUE:**
```
JSONPath: [$.data.id]
Salvar como variável: [userId]
```

### 7.4 Visualização de Evidências de API

Na tela de resultados (equivalente ao screenshot atual), a evidência de API seria exibida como um **painel request/response formatado** — similar ao DevTools ou ao Postman:

```
┌─ 📡 POST https://api.meuapp.com/v1/login ─────── 200 OK  243ms ─┐
│                                                                    │
│  ▶ Request                                                         │
│  ┌────────────────────────────────────────────────────────────┐   │
│  │ Headers: Content-Type: application/json                    │   │
│  │ Body:    { "username": "admin", "password": "***" }        │   │
│  └────────────────────────────────────────────────────────────┘   │
│                                                                    │
│  ▶ Response                                                        │
│  ┌────────────────────────────────────────────────────────────┐   │
│  │ { "token": "eyJhbGciOiJIUzI1NiIs...", "expiresIn": 3600 } │   │
│  └────────────────────────────────────────────────────────────┘   │
│                                                                    │
│  ▶ Assertions (2/2 passaram)                                       │
│  ✅ Status 200 == 200                                              │
│  ✅ $.token não está vazio                                         │
└───────────────────────────────────────────────────────────────────┘
```

---

## 8. Suporte a Variáveis de Sessão

Um ponto central para testes de API encadeados é o **compartilhamento de variáveis entre steps**.

### Mecanismo proposto

O `ApiExecutionContext.Variables` funciona como um dicionário de sessão. Antes de executar qualquer step, o executor percorre todos os parâmetros e substitui ocorrências de `{{nomeDaVariavel}}` pelo valor armazenado.

```csharp
private string ReplaceVariables(string input, Dictionary<string, string> variables)
{
    foreach (var (key, value) in variables)
        input = input.Replace($"{{{{{key}}}}}", value);
    return input;
}
```

### Escopo das variáveis

| Escopo | Abrangência | Como definir |
|--------|-------------|--------------|
| **Step** | Apenas o step atual | Resultado inline do EXTRACT_VALUE |
| **TestCase** | Todos os steps do caso | SET_VARIABLE no primeiro step |
| **Cenário** | Entre casos de teste | Variável passada no `SharedContext` |
| **Global** | Toda a execução | Configuração do sistema (secrets, base URLs) |

---

## 9. Segurança — Dados Sensíveis nas Evidências

Senhas, tokens e chaves não devem aparecer em evidências armazenadas. Seria necessário:

1. **Marcar parâmetros como sensíveis** — campo `isSensitive: true` no JSON de parâmetros
2. **Mascarar no executor** antes de gravar a evidência:
   ```csharp
   body = MaskSensitiveValues(body, sensitiveKeys: ["password", "secret", "token"]);
   // Resultado: { "password": "***", "username": "admin" }
   ```
3. **Variáveis prefixadas com `secret_`** são mascaradas automaticamente nas evidências

---

## 10. Estimativa de Esforço

| Componente | Esforço |
|---|---|
| Migration: campo `TestType` + novos ActionTypes | 0,5 dia |
| `ApiExecutionContext` + `ApiResponse` (Domain) | 0,5 dia |
| `EvidenceType.ApiRequest` (Domain) | 0,5 dia |
| `ApiTestExecutor` — HTTP_REQUEST + ASSERT_STATUS | 2 dias |
| `ApiTestExecutor` — ASSERT_BODY (JSONPath) | 1,5 dias |
| `ApiTestExecutor` — EXTRACT_VALUE + variáveis | 1 dia |
| `ApiTestExecutor` — ASSERT_HEADER + ASSERT_RESPONSE_TIME | 0,5 dia |
| DI — resolução de executor por TestType | 0,5 dia |
| Frontend — seletor UI/API na criação | 0,5 dia |
| Frontend — formulários contextuais por ActionType | 2 dias |
| Frontend — visualizador de evidência de API | 1,5 dias |
| Mascaramento de dados sensíveis | 1 dia |
| **Total estimado** | **~12 dias úteis** |

---

## 11. O que Não Muda

A grande vantagem da arquitetura atual é que os seguintes componentes **não precisam de alteração**:

- ✅ `TestCase` entity — apenas ganha o campo `TestType`
- ✅ `TestExecution`, `StepResult`, `Evidence` — reutilizados sem mudança
- ✅ `ExecuteTestUseCase`, `ExecuteTestScenarioUseCase` — funcionam para UI e API
- ✅ Frontend: tela de resultados, `ExecutionModal`, lógica de cenários — reutilizados
- ✅ Banco de dados — estrutura existente suporta tudo, apenas additive changes
- ✅ Notificações SignalR em tempo real — funcionam para ambos os tipos
- ✅ Evidências e storage — mesmo mecanismo, novo tipo de conteúdo

---

## 12. Próximos Passos Sugeridos

1. Validar este documento com a equipe
2. Decidir Opção A ou B para a porta do executor
3. Escolher biblioteca JSONPath (`Newtonsoft.Json` vs `JsonPath.Net`)
4. Priorizar o escopo do MVP: HTTP_REQUEST + ASSERT_STATUS + ASSERT_BODY + EXTRACT_VALUE cobrem ~80% dos casos de uso
5. Iniciar pelo backend (executor + domínio) antes do frontend
