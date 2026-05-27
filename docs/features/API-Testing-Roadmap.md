# 🗺️ Roteiro de Implementação — Testes Automatizados de API

**Data:** 26 de Maio de 2026  
**Base:** [API-Testing-Analysis.md](./API-Testing-Analysis.md)  
**Princípio:** Cada etapa é independente, entregável e não quebra o funcionamento atual

---

## Estratégia Geral

A implementação é organizada em **5 etapas sequenciais**, onde cada etapa:
- Compila e funciona isoladamente
- Não altera o comportamento de testes de UI já existentes
- Pode ser pausada e retomada sem perda de progresso
- Tem critérios de validação claros antes de avançar

```
Etapa 1 — Fundação do Domain          (sem UI, sem execução ainda)
Etapa 2 — Executor de API             (roda via API REST, sem frontend)
Etapa 3 — Persistência e Migração     (dados salvos corretamente)
Etapa 4 — Frontend: Criação           (criar casos de teste de API na UI)
Etapa 5 — Frontend: Resultados        (visualizar evidências de API na UI)
```

---

## ✅ Status de Execução do Roteiro (Atualizado em 26/05/2026)

### Etapas concluídas

- [x] **Etapa 1 — Fundação do Domain**
- [x] **Etapa 2 — Executor de API**
- [x] **Etapa 3 — Persistência e Migração**
- [x] **Etapa 4 — Frontend: Criação**
- [x] **Etapa 5 — Frontend: Resultados**

### Complementos entregues após a etapa 5

- [x] Compatibilidade de parâmetros (aliases) no executor de API
- [x] Validações adicionais de método/URL para requisições HTTP
- [x] Evidência de API integrada na visualização de execução
- [x] Dashboard com segmentação UI/API
- [x] Histórico de execuções com endpoint dedicado, filtros avançados e paginação

### Próximo foco sugerido

- [ ] Exportação de histórico/relatórios (CSV, Excel ou PDF)
- [ ] Busca textual no histórico de execuções
- [ ] Persistência do estado de filtros por rota

---

## Etapa 1 — Fundação do Domain

> **Objetivo:** Criar os tipos e contratos que as demais etapas dependem.  
> **Impacto no código atual:** Zero. Apenas adições.  
> **Estimativa:** 1 dia

### 1.1 Novo `EvidenceType` em `TestStatus.cs`

**Arquivo:** `src/TAMP.Domain/ValueObjects/TestStatus.cs`

Adicionar o valor `ApiRequest` ao enum existente:

```csharp
public enum EvidenceType
{
    Screenshot = 1,
    Log = 2,
    ApiRequest = 3   // NOVO — payload request/response estruturado em JSON
}
```

> ⚠️ Não altera os valores existentes. EF Core não exige migration para mudança de enum em C# — apenas ao adicionar coluna no banco.

---

### 1.2 Novo campo `TestType` na entidade `TestCase`

**Arquivo:** `src/TAMP.Domain/Entities/TestCase.cs`

Adicionar propriedade e parâmetro opcional no factory `Create`:

```csharp
/// <summary>
/// Type of test: "UI" for browser automation, "API" for HTTP testing.
/// Default: "UI" (preserves all existing behavior)
/// </summary>
public string TestType { get; private set; } = "UI";
```

No factory method `Create`, adicionar o parâmetro com default `"UI"`:

```csharp
public static TestCase Create(string name, string description, int systemId,
    bool isHeadless = true, string testType = "UI")
{
    // validação existente ...
    return new TestCase
    {
        // campos existentes ...
        TestType = testType.ToUpperInvariant()
    };
}
```

Adicionar método de atualização:

```csharp
public void UpdateTestType(string testType)
{
    if (testType != "UI" && testType != "API")
        throw new DomainException("TestType must be 'UI' or 'API'");
    TestType = testType;
    UpdatedAt = DateTime.UtcNow;
}
```

> ✅ O factory `Create` sem `testType` continua funcionando exatamente como antes.

---

### 1.3 Novo `ApiExecutionContext`

**Arquivo novo:** `src/TAMP.Infrastructure/Adapters/ApiExecutionContext.cs`

```csharp
namespace TAMP.Infrastructure.Adapters;

/// <summary>
/// Contexto de execução compartilhado entre steps de teste de API.
/// Análogo ao IPage do Playwright para testes de UI.
/// </summary>
public class ApiExecutionContext
{
    public HttpClient HttpClient { get; init; } = new();

    /// <summary>
    /// Variáveis de sessão extraídas de responses anteriores.
    /// Sintaxe de uso nos parâmetros: {{nomeDaVariavel}}
    /// </summary>
    public Dictionary<string, string> Variables { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Resposta da última chamada HTTP executada.
    /// Acessada pelos steps ASSERT_STATUS, ASSERT_BODY, EXTRACT_VALUE.
    /// </summary>
    public ApiResponse? LastResponse { get; set; }
}

public class ApiResponse
{
    public int StatusCode { get; init; }
    public Dictionary<string, string> Headers { get; init; } = new();
    public string Body { get; init; } = string.Empty;
    public long DurationMs { get; init; }
    public string RequestMethod { get; init; } = string.Empty;
    public string RequestUrl { get; init; } = string.Empty;
    public string? RequestBody { get; init; }
    public Dictionary<string, string> RequestHeaders { get; init; } = new();
}
```

---

### ✅ Critério de conclusão da Etapa 1
- `dotnet build` sem erros em todos os projetos
- Testes de UI existentes continuam passando
- Nenhuma migration criada ainda (campo `TestType` ainda não está no banco)

---

## Etapa 2 — Executor de API

> **Objetivo:** Implementar o `ApiTestExecutor` completo e registrá-lo no DI.  
> **Impacto no código atual:** O `PlaywrightTestExecutor` não é alterado. A resolução de executor por tipo é adicionada ao `ExecuteTestUseCase`.  
> **Estimativa:** 3 dias

### 2.1 `ApiTestExecutor` — arquivo principal

**Arquivo novo:** `src/TAMP.Infrastructure/Adapters/ApiTestExecutor.cs`

O executor implementa `ITestExecutor` integralmente. Os ActionType IDs 14–21 são tratados aqui; qualquer outro ID retorna falha imediata com mensagem explicativa.

**Estrutura dos métodos por ActionType:**

```
case 14 (HTTP_REQUEST):
    1. Substituir variáveis nos parâmetros com ReplaceVariables()
    2. Montar HttpRequestMessage (method, url, headers, body)
    3. Executar com HttpClient, medir duração com Stopwatch
    4. Armazenar resultado em ctx.LastResponse
    5. Gerar Evidence do tipo ApiRequest com JSON estruturado
    6. Retornar StepResult.CreateSuccess ou CreateFailed

case 15 (ASSERT_STATUS):
    1. Verificar se ctx.LastResponse existe
    2. Comparar StatusCode com parâmetro "expected"
    3. Se diferente: StepResult.CreateFailed com mensagem "Esperado: 200, Recebido: 404"

case 16 (ASSERT_BODY):
    1. Parse do ctx.LastResponse.Body como JSON
    2. Avaliar expressão JSONPath do parâmetro "path" via Newtonsoft.Json SelectToken()
    3. Aplicar operador: equals | contains | exists | notEmpty | greaterThan
    4. Retornar Success ou Failed com detalhes do valor encontrado

case 17 (ASSERT_HEADER):
    1. Buscar header no ctx.LastResponse.Headers
    2. Aplicar operador igual ao ASSERT_BODY

case 18 (EXTRACT_VALUE):
    1. Parse JSON do body
    2. Avaliar JSONPath
    3. Armazenar em ctx.Variables["nomeDaVariavel"]

case 19 (SET_VARIABLE):
    1. Armazenar ctx.Variables["name"] = "value"
    2. Suporta variáveis compostas: "Bearer {{token}}"

case 21 (ASSERT_RESPONSE_TIME):
    1. Comparar ctx.LastResponse.DurationMs com parâmetro "maxMs"
```

**Método `ReplaceVariables`:**
```csharp
private string ReplaceVariables(string input, Dictionary<string, string> variables)
{
    foreach (var (key, value) in variables)
        input = input.Replace($"{{{{{key}}}}}", value);
    return input;
}
```

**Formato do JSON de evidência (EvidenceType.ApiRequest):**
```json
{
  "request":  { "method": "POST", "url": "...", "headers": {}, "body": "..." },
  "response": { "statusCode": 200, "headers": {}, "body": "...", "durationMs": 243 },
  "stepType": "HTTP_REQUEST"
}
```

> O JSON é serializado, convertido para Base64 e armazenado em `Evidence.Base64Data` — o mesmo campo usado pelos screenshots.

---

### 2.2 Adicionar dependência `Newtonsoft.Json` ao Infrastructure

**Arquivo:** `src/TAMP.Infrastructure/TAMP.Infrastructure.csproj`

```xml
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```

> Usado para `JToken.Parse()` + `SelectToken()` (JSONPath). Alternativa: `JsonPath.Net` se preferir System.Text.Json puro.

---

### 2.3 Resolver executor por `TestType` no `ExecuteTestUseCase`

**Arquivo:** `src/TAMP.Application/UseCases/ExecuteTestUseCase.cs`

A porta `ITestExecutor` permanece única. A resolução do executor correto acontece no use case, injetando `IServiceProvider`:

```csharp
// Injetar IServiceProvider no construtor (já disponível no DI)
private readonly IServiceProvider _serviceProvider;

// No método ExecuteAsync:
var executorKey = testCase.TestType == "API" ? "API" : "UI";
var executor = _serviceProvider.GetRequiredKeyedService<ITestExecutor>(executorKey);
```

> ⚠️ Requer mudança no `Program.cs` — ver 2.4 abaixo.

---

### 2.4 Registrar executores com chave no DI

**Arquivo:** `src/TAMP.WebApi/Program.cs`

Substituir:
```csharp
// ANTES:
builder.Services.AddScoped<ITestExecutor, PlaywrightTestExecutor>();
```

Por:
```csharp
// DEPOIS:
builder.Services.AddKeyedScoped<ITestExecutor, PlaywrightTestExecutor>("UI");
builder.Services.AddKeyedScoped<ITestExecutor, ApiTestExecutor>("API");
// Manter também sem chave para compatibilidade com outros pontos de injeção:
builder.Services.AddScoped<ITestExecutor, PlaywrightTestExecutor>();
```

> O registro sem chave garante que `ExecuteTestScenarioUseCase` e qualquer outro lugar que injete `ITestExecutor` diretamente continue funcionando sem alteração.

---

### ✅ Critério de conclusão da Etapa 2
- `dotnet build` sem erros
- Via Swagger/curl: criar um caso de teste com `testType: "API"`, adicionar steps de API e executar — o executor de API é chamado
- Casos de teste de UI existentes continuam executando com Playwright sem alteração
- Evidências de API são geradas e armazenadas (mesmo que ainda não visualizadas no frontend)

---

## Etapa 3 — Persistência e Migração

> **Objetivo:** Persistir `TestType` no banco e inserir os novos ActionTypes.  
> **Impacto no código atual:** Migration é additive — `DEFAULT 'UI'` preserva todos os registros existentes.  
> **Estimativa:** 0,5 dia

### 3.1 Configurar `TestType` no EF Core

**Arquivo:** `src/TAMP.Infrastructure/Persistence/Configurations/TestCaseConfiguration.cs`

Adicionar ao `Configure`:
```csharp
builder.Property(tc => tc.TestType)
    .HasMaxLength(10)
    .HasDefaultValue("UI")
    .IsRequired();
```

### 3.2 Gerar e aplicar migration

```bash
dotnet ef migrations add AddTestTypeAndApiActionTypes \
  --project src/TAMP.Infrastructure \
  --startup-project src/TAMP.WebApi

dotnet ef database update \
  --project src/TAMP.Infrastructure \
  --startup-project src/TAMP.WebApi
```

### 3.3 Script SQL para novos ActionTypes

**Arquivo novo:** `scripts/insert-api-action-types.sql`

```sql
SET IDENTITY_INSERT ActionTypes ON;

INSERT INTO ActionTypes (Id, Code, Name, Description)
SELECT Id, Code, Name, Description FROM (VALUES
  (14, 'HTTP_REQUEST',        'Requisição HTTP',             'Executa GET, POST, PUT, DELETE ou PATCH'),
  (15, 'ASSERT_STATUS',       'Verificar Status Code',       'Verifica o HTTP status code da última resposta'),
  (16, 'ASSERT_BODY',         'Verificar Corpo da Resposta', 'Verifica valor no JSON usando JSONPath'),
  (17, 'ASSERT_HEADER',       'Verificar Header',            'Verifica valor de um header HTTP da resposta'),
  (18, 'EXTRACT_VALUE',       'Extrair Valor',               'Extrai valor do JSON e salva em variável de sessão'),
  (19, 'SET_VARIABLE',        'Definir Variável',            'Define variável de sessão com valor fixo ou composto'),
  (20, 'USE_VARIABLE',        'Usar Variável',               'Referencia variável com sintaxe {{nomeDaVariavel}}'),
  (21, 'ASSERT_RESPONSE_TIME','Verificar Tempo de Resposta', 'Falha se a resposta demorar mais que o limite em ms')
) AS v(Id, Code, Name, Description)
WHERE NOT EXISTS (SELECT 1 FROM ActionTypes WHERE Id = v.Id);

SET IDENTITY_INSERT ActionTypes OFF;
```

> O script usa `WHERE NOT EXISTS` — pode ser re-executado com segurança.

### 3.4 Expor `TestType` nas respostas existentes da API

**Arquivo:** `src/TAMP.WebApi/Controllers/TestCasesController.cs`

Adicionar `TestType` ao DTO de resposta e ao mapeamento — sem alterar o contrato existente (campo novo, não quebra clientes):

```csharp
// No DTO de resposta (ou record anônimo):
TestType = tc.TestType  // "UI" | "API"

// No endpoint de criação — aceitar o campo opcional:
public string TestType { get; set; } = "UI";
```

---

### ✅ Critério de conclusão da Etapa 3
- `dotnet ef database update` executa sem erros
- Todos os registros existentes de `TestCases` têm `TestType = 'UI'`
- Script SQL de ActionTypes executado — IDs 14–21 presentes na tabela
- `GET /api/testcases` retorna campo `testType` em cada item

---

## Etapa 4 — Frontend: Criação de Casos de Teste de API

> **Objetivo:** Permitir criar e configurar casos de teste de API na interface.  
> **Impacto no código atual:** Componentes existentes não são alterados. Apenas adições e extensões com guards de tipo.  
> **Estimativa:** 2,5 dias

### 4.1 Atualizar tipos TypeScript

**Arquivo:** `frontend/src/types/index.ts`

```typescript
export interface CreateTestCaseRequest {
  name: string
  description: string
  systemId: number
  isHeadless?: boolean
  testType?: 'UI' | 'API'    // NOVO — opcional, default 'UI' no backend
}

// TestCase já retorna testType da API após Etapa 3
export interface TestCase {
  // campos existentes ...
  testType: 'UI' | 'API'     // NOVO
}
```

### 4.2 Seletor UI/API no formulário de criação

**Arquivo:** `frontend/src/pages/TestCaseBuilder.tsx`

Adicionar campo de seleção antes dos campos existentes do formulário. O campo é opcional — se não selecionado, o backend usa `"UI"` como default.

```tsx
// Novo campo no estado do formulário
const [testType, setTestType] = useState<'UI' | 'API'>('UI')

// Novo campo visual — inserir antes do campo "Nome"
<div>
  <label className="block text-sm font-medium text-gray-700 mb-1">
    Tipo de Teste
  </label>
  <div className="flex gap-3">
    <button
      type="button"
      onClick={() => setTestType('UI')}
      className={`flex-1 py-2 px-4 rounded-lg border text-sm font-medium transition-colors ${
        testType === 'UI'
          ? 'bg-indigo-600 text-white border-indigo-600'
          : 'bg-white text-gray-600 border-gray-300 hover:border-indigo-400'
      }`}
    >
      🖥️ Interface (UI)
    </button>
    <button
      type="button"
      onClick={() => setTestType('API')}
      className={`flex-1 py-2 px-4 rounded-lg border text-sm font-medium transition-colors ${
        testType === 'API'
          ? 'bg-emerald-600 text-white border-emerald-600'
          : 'bg-white text-gray-600 border-gray-300 hover:border-emerald-400'
      }`}
    >
      🔌 API REST
    </button>
  </div>
</div>
```

### 4.3 Filtrar ActionTypes por tipo de teste no Builder

**Arquivo:** `frontend/src/pages/TestCaseBuilder.tsx`

O `TestCaseBuilder` já carrega `actionTypes`. Adicionar filtro baseado no `testType` do caso:

```typescript
// ActionTypes disponíveis por tipo de teste
const availableActionTypes = actionTypes.filter(at =>
  testType === 'API'
    ? at.id >= 14   // apenas actions de API
    : at.id <= 13   // apenas actions de UI
)
```

O select de ActionType no `SortableStepItem` usa `availableActionTypes` em vez de `actionTypes`.

### 4.4 Formulário de parâmetros contextual por ActionType de API

**Arquivo novo:** `frontend/src/components/ApiStepParameterForm.tsx`

Componente dedicado para edição de parâmetros de steps de API. Substituído condicionalmente no `SortableStepItem` quando `actionTypeId >= 14`.

Cada ActionType tem seu próprio sub-formulário:

| ActionType | Campos do formulário |
|---|---|
| `HTTP_REQUEST` (14) | Dropdown método, input URL, editor de headers (pares chave/valor), textarea body JSON |
| `ASSERT_STATUS` (15) | Input numérico "Status esperado" |
| `ASSERT_BODY` (16) | Input JSONPath, dropdown operador, input valor (desabilitado para `exists`/`notEmpty`) |
| `ASSERT_HEADER` (17) | Input nome do header, dropdown operador, input valor |
| `EXTRACT_VALUE` (18) | Input JSONPath, input nome da variável |
| `SET_VARIABLE` (19) | Input nome da variável, input valor (suporta `{{outraVar}}`) |
| `ASSERT_RESPONSE_TIME` (21) | Input numérico em ms |

O formulário serializa para o mesmo campo `parameters` (JSON string) já usado pelos steps de UI — sem mudança de schema.

### 4.5 Badge de tipo na listagem de casos de teste

**Arquivo:** `frontend/src/pages/TestCaseList.tsx`

Adicionar badge visual junto ao nome do caso de teste — sem remover ou alterar nenhum elemento existente:

```tsx
{testCase.testType === 'API' && (
  <span className="text-xs px-2 py-0.5 rounded-full bg-emerald-100 text-emerald-700 font-medium">
    API
  </span>
)}
```

---

### ✅ Critério de conclusão da Etapa 4
- Criar caso de teste do tipo "API" na UI
- Adicionar step `HTTP_REQUEST` e configurar URL + método
- Adicionar step `ASSERT_STATUS` com valor 200
- Executar via botão "Executar" — execução ocorre sem erro
- Casos de teste de UI existentes não mostram os novos ActionTypes de API

---

## Etapa 5 — Frontend: Visualização de Evidências de API

> **Objetivo:** Exibir as evidências de request/response de forma legível, tanto na tela de casos quanto na de cenários.  
> **Impacto no código atual:** O componente `ExecutionModal` recebe extensão condicional. O botão 📸 existente não é alterado.  
> **Estimativa:** 1,5 dia

### 5.1 Novo componente `ApiEvidenceViewer`

**Arquivo novo:** `frontend/src/components/ApiEvidenceViewer.tsx`

Recebe `evidence.base64Data`, decodifica e renderiza o JSON estruturado (formato definido na Etapa 2.1) como um painel request/response:

```
┌─ 📡 POST  https://api.meuapp.com/v1/login ──────── 200 OK  243ms ─┐
│ ─── Request ────────────────────────────────────────────────────── │
│ Content-Type: application/json                                      │
│ { "username": "admin", "password": "***" }                         │
│                                                                     │
│ ─── Response ───────────────────────────────────────────────────── │
│ { "token": "eyJhbGci...", "expiresIn": 3600 }                      │
└─────────────────────────────────────────────────────────────────── ┘
```

Comportamento:
- JSON do body é formatado com indentação (pretty-print)
- Status code colore a badge: verde (2xx), amarelo (3xx/4xx), vermelho (5xx)
- Tempo de resposta colore conforme SLA: verde (<500ms), amarelo (<2s), vermelho (>2s)
- Body longo é truncado com botão "Ver completo" que abre em nova aba

### 5.2 Integrar viewer condicional no `ExecutionModal`

**Arquivo:** `frontend/src/components/ExecutionModal.tsx`

A lógica atual mostra o botão 📸 para `EvidenceType.Screenshot`. Adicionar condicional para `EvidenceType.ApiRequest`:

```tsx
{evidence.type === EvidenceType.ApiRequest ? (
  <ApiEvidenceViewer base64Data={evidence.base64Data} />
) : evidence.type === EvidenceType.Screenshot && evidence.base64Data ? (
  <button onClick={...}>📸 Screenshot {evidenceIndex + 1}</button>
) : null}
```

### 5.3 Integrar viewer na tela de cenários (`TestScenarioList`)

**Arquivo:** `frontend/src/pages/TestScenarioList.tsx`

O botão 📸 adicionado na melhoria anterior já detecta `lastExecutionEvidenceBase64`. Adicionar a mesma condicionalidade: se a evidência for de API, usar o `ApiEvidenceViewer` inline (sem abrir nova aba).

### 5.4 Atualizar constantes de `EvidenceType` no frontend

**Arquivo:** `frontend/src/types/index.ts`

```typescript
export const EvidenceType = {
  Screenshot: 1,
  Log: 2,
  ApiRequest: 3,   // NOVO
} as const
```

---

### ✅ Critério de conclusão da Etapa 5
- Executar caso de teste de API criado na Etapa 4
- No modal de resultados, o step de `HTTP_REQUEST` exibe o painel request/response
- Steps de `ASSERT_STATUS` e `ASSERT_BODY` mostram o resultado da assertion
- Screenshots de testes de UI continuam funcionando normalmente

---

## Resumo das Dependências entre Etapas

```
Etapa 1 (Domain)
    │
    ├──► Etapa 2 (Executor)    — depende dos tipos criados na Etapa 1
    │        │
    │        └──► Etapa 3 (Banco)   — depende do campo TestType da Etapa 1
    │                  │
    │                  └──► Etapa 4 (Frontend Criação)   — depende da API expor TestType (Etapa 3)
    │                             │
    │                             └──► Etapa 5 (Frontend Resultados)  — depende da execução funcionar (Etapa 2)
```

---

## Arquivos Criados / Modificados por Etapa

### Etapa 1
| Operação | Arquivo |
|---|---|
| Modificar | `src/TAMP.Domain/ValueObjects/TestStatus.cs` |
| Modificar | `src/TAMP.Domain/Entities/TestCase.cs` |
| **Criar** | `src/TAMP.Infrastructure/Adapters/ApiExecutionContext.cs` |

### Etapa 2
| Operação | Arquivo |
|---|---|
| **Criar** | `src/TAMP.Infrastructure/Adapters/ApiTestExecutor.cs` |
| Modificar | `src/TAMP.Infrastructure/TAMP.Infrastructure.csproj` |
| Modificar | `src/TAMP.Application/UseCases/ExecuteTestUseCase.cs` |
| Modificar | `src/TAMP.WebApi/Program.cs` |

### Etapa 3
| Operação | Arquivo |
|---|---|
| Modificar | `src/TAMP.Infrastructure/Persistence/Configurations/TestCaseConfiguration.cs` |
| **Criar** | `src/TAMP.Infrastructure/Persistence/Migrations/[timestamp]_AddTestTypeAndApiActionTypes.cs` |
| **Criar** | `scripts/insert-api-action-types.sql` |
| Modificar | `src/TAMP.WebApi/Controllers/TestCasesController.cs` |

### Etapa 4
| Operação | Arquivo |
|---|---|
| Modificar | `frontend/src/types/index.ts` |
| Modificar | `frontend/src/pages/TestCaseBuilder.tsx` |
| **Criar** | `frontend/src/components/ApiStepParameterForm.tsx` |
| Modificar | `frontend/src/pages/TestCaseList.tsx` |
| Modificar | `frontend/src/services/api.ts` |

### Etapa 5
| Operação | Arquivo |
|---|---|
| **Criar** | `frontend/src/components/ApiEvidenceViewer.tsx` |
| Modificar | `frontend/src/components/ExecutionModal.tsx` |
| Modificar | `frontend/src/pages/TestScenarioList.tsx` |
| Modificar | `frontend/src/types/index.ts` |

---

## Estimativa Total

| Etapa | Esforço |
|---|---|
| 1 — Fundação do Domain | 1 dia |
| 2 — Executor de API | 3 dias |
| 3 — Persistência e Migração | 0,5 dia |
| 4 — Frontend: Criação | 2,5 dias |
| 5 — Frontend: Resultados | 1,5 dias |
| **Total** | **~8,5 dias úteis** |
