# 🏗️ Arquitetura do TAMP

## 🎯 Visão Geral

O TAMP (Test Automation Management Platform) utiliza **Arquitetura Hexagonal** (também conhecida como Ports & Adapters) para garantir separação de responsabilidades, testabilidade e manutenibilidade.

## 📐 Princípios Arquiteturais

### Separação de Concerns

- **Domain:** Lógica de negócio pura, sem dependências externas
- **Application:** Casos de uso e orquestração
- **Infrastructure:** Implementações técnicas (banco, browser, etc.)
- **Presentation:** Interface com usuário (API + Frontend)

### Dependency Inversion

```
Presentation → Application → Domain
     ↓              ↓
Infrastructure ←────┘
```

- Camadas externas dependem de camadas internas
- Camadas internas NÃO conhecem camadas externas
- Dependências apontam sempre "para dentro"

---

## 🔷 Diagrama de Arquitetura

```
┌─────────────────────────────────────────────────────┐
│                  PRESENTATION LAYER                 │
│                                                     │
│  ┌──────────────┐              ┌─────────────────┐ │
│  │  React SPA   │◄────────────►│  WebAPI (.NET)  │ │
│  │  (Frontend)  │   HTTP/JSON  │  Controllers    │ │
│  └──────────────┘              └─────────────────┘ │
└──────────────────────┬──────────────────────────────┘
                       │ Uses
┌──────────────────────▼──────────────────────────────┐
│               APPLICATION LAYER                     │
│                                                     │
│  ┌──────────────────────────────────────────────┐  │
│  │             Use Cases                        │  │
│  │  - ExecuteTestCaseUseCase                    │  │
│  │  - CreateTestScenarioUseCase                 │  │
│  │  - ManagePageObjectsUseCase                  │  │
│  └──────────────────────────────────────────────┘  │
│                                                     │
│  ┌──────────────────────────────────────────────┐  │
│  │          Ports (Interfaces)                  │  │
│  │  - ITestCaseRepository                       │  │
│  │  - IPlaywrightRunner                         │  │
│  │  - IEvidenceRepository                       │  │
│  └──────────────────────────────────────────────┘  │
└──────────────────────┬──────────────────────────────┘
                       │ Uses
┌──────────────────────▼──────────────────────────────┐
│                  DOMAIN LAYER                       │
│                                                     │
│  ┌──────────────────────────────────────────────┐  │
│  │              Entities                        │  │
│  │  - TestCase, TestScenario, PageObject        │  │
│  │  - Element, TestStep, Execution              │  │
│  │  - Evidence, TestScenarioExecution           │  │
│  └──────────────────────────────────────────────┘  │
│                                                     │
│  ┌──────────────────────────────────────────────┐  │
│  │        Enums & Value Objects                 │  │
│  │  - TestStatus, ElementType, ActionType       │  │
│  │  - BrowserType, SelectorStrategy             │  │
│  └──────────────────────────────────────────────┘  │
│                                                     │
│  ┌──────────────────────────────────────────────┐  │
│  │          Domain Services                     │  │
│  │  - Business Rules & Validations              │  │
│  └──────────────────────────────────────────────┘  │
└──────────────────────┬──────────────────────────────┘
                       │ Implements
┌──────────────────────▼──────────────────────────────┐
│              INFRASTRUCTURE LAYER                   │
│                                                     │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────┐ │
│  │ Repositories │  │  EF Core     │  │ Playwright│ │
│  │  (Adapters)  │  │  DbContext   │  │  Runner   │ │
│  └──────────────┘  └──────────────┘  └───────────┘ │
│                                                     │
│  ┌─────────────────────────────────────────────┐   │
│  │         SQL Server Database                 │   │
│  │  - Tables: TestCases, PageObjects, etc.     │   │
│  └─────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────┘
```

---

## 📦 Camadas Detalhadas

### 1. Domain Layer

**Localização:** `TAMP.Domain`

**Responsabilidades:**
- Definir entidades de negócio
- Implementar regras de domínio
- Garantir invariantes
- SEM dependências externas

**Componentes:**

#### Entities

```csharp
// TestCase.cs
public class TestCase
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    private List<TestStep> _steps = new();
    public IReadOnlyList<TestStep> Steps => _steps.AsReadOnly();
    
    public void AddStep(TestStep step) 
    {
        // Business rule: steps must be sequential
        step.Order = _steps.Count + 1;
        _steps.Add(step);
    }
}
```

#### Enums

```csharp
public enum TestStatus
{
    Pending = 1,
    Running = 2,
    Success = 3,
    Failed = 4
}
```

---

### 2. Application Layer

**Localização:** `TAMP.Application`

**Responsabilidades:**
- Orquestrar casos de uso
- Definir interfaces (ports)
- Coordenar fluxo de dados
- Depende APENAS do Domain

**Componentes:**

#### Use Cases

```csharp
// ExecuteTestCaseUseCase.cs
public class ExecuteTestCaseUseCase
{
    private readonly ITestCaseRepository _repository;
    private readonly IPlaywrightRunner _runner;
    
    public async Task<ExecutionResult> Execute(int testCaseId)
    {
        // 1. Buscar test case
        var testCase = await _repository.GetByIdAsync(testCaseId);
        
        // 2. Executar com Playwright
        var result = await _runner.ExecuteAsync(testCase);
        
        // 3. Salvar evidências
        await SaveEvidences(result);
        
        return result;
    }
}
```

#### Interfaces (Ports)

```csharp
public interface ITestCaseRepository
{
    Task<TestCase> GetByIdAsync(int id);
    Task<List<TestCase>> GetAllAsync();
    Task<int> CreateAsync(TestCase testCase);
    Task UpdateAsync(TestCase testCase);
}

public interface IPlaywrightRunner
{
    Task<ExecutionResult> ExecuteAsync(TestCase testCase);
}
```

---

### 3. Infrastructure Layer

**Localização:** `TAMP.Infrastructure`

**Responsabilidades:**
- Implementar ports do Application
- Persistência com EF Core
- Integração com Playwright
- Integração com serviços externos

**Componentes:**

#### Repositories (Adapters)

```csharp
// TestCaseRepository.cs
public class TestCaseRepository : ITestCaseRepository
{
    private readonly TampDbContext _context;
    
    public async Task<TestCase> GetByIdAsync(int id)
    {
        return await _context.TestCases
            .Include(tc => tc.Steps)
            .FirstOrDefaultAsync(tc => tc.Id == id);
    }
}
```

#### DbContext

```csharp
public class TampDbContext : DbContext
{
    public DbSet<TestCase> TestCases { get; set; }
    public DbSet<PageObject> PageObjects { get; set; }
    public DbSet<Element> Elements { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
```

#### Playwright Runner

```csharp
public class PlaywrightTestRunner : IPlaywrightRunner
{
    public async Task<ExecutionResult> ExecuteAsync(TestCase testCase)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();
        
        // Execute steps
        foreach (var step in testCase.Steps)
        {
            await ExecuteStep(page, step);
        }
        
        return result;
    }
}
```

---

### 4. Presentation Layer

**Localização:** `TAMP.WebApi` + `frontend`

**Responsabilidades:**
- Expor API REST
- Renderizar UI
- Validação de entrada
- Serialização JSON

#### Backend - Controllers

```csharp
[ApiController]
[Route("api/testcases")]
public class TestCasesController : ControllerBase
{
    private readonly ExecuteTestCaseUseCase _executeUseCase;
    
    [HttpPost("{id}/execute")]
    public async Task<IActionResult> Execute(int id)
    {
        var result = await _executeUseCase.Execute(id);
        return Ok(result);
    }
}
```

#### Frontend - React Components

```tsx
// TestCaseList.tsx
export default function TestCaseList() {
  const { data: testCases } = useQuery({
    queryKey: ['testcases'],
    queryFn: () => api.get('/testcases')
  })
  
  return (
    <div>
      {testCases?.map(tc => (
        <TestCaseCard key={tc.id} testCase={tc} />
      ))}
    </div>
  )
}
```

---

## 🔄 Fluxo de Execução

### Exemplo: Executar Test Case

```
User clicks "Execute"
       │
       ▼
[TestCaseList.tsx] calls API
       │
       ▼
[TestCasesController] receives POST /api/testcases/:id/execute
       │
       ▼
[ExecuteTestCaseUseCase] orchestrates
       │
       ├─► [ITestCaseRepository.GetByIdAsync()] → [TestCaseRepository] → SQL Server
       │
       ├─► [IPlaywrightRunner.ExecuteAsync()] → [PlaywrightTestRunner] → Chromium
       │
       └─► [IEvidenceRepository.SaveAsync()] → [EvidenceRepository] → SQL Server
       │
       ▼
Returns ExecutionResult to Controller
       │
       ▼
Returns JSON to Frontend
       │
       ▼
React updates UI with result
```

---

## 🧪 Testabilidade

### Unit Tests

```csharp
public class ExecuteTestCaseUseCaseTests
{
    [Fact]
    public async Task Execute_ValidTestCase_ReturnsSuccess()
    {
        // Arrange
        var mockRepo = new Mock<ITestCaseRepository>();
        var mockRunner = new Mock<IPlaywrightRunner>();
        var useCase = new ExecuteTestCaseUseCase(mockRepo.Object, mockRunner.Object);
        
        // Act
        var result = await useCase.Execute(1);
        
        // Assert
        Assert.Equal(TestStatus.Success, result.Status);
    }
}
```

### Integration Tests

```csharp
public class TestCasesControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Execute_ExistingTestCase_Returns200()
    {
        var response = await _client.PostAsync("/api/testcases/1/execute", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
```

---

## 📊 Database Schema

### Principais Tabelas

- **TestCases** - Casos de teste
- **TestSteps** - Passos dos casos de teste
- **PageObjects** - Páginas da aplicação
- **Elements** - Elementos das páginas
- **TestScenarios** - Cenários (agrupamento)
- **TestScenarioTestCases** - Relação N:N
- **TestScenarioExecutions** - Execuções de cenários
- **Executions** - Execuções de casos individuais
- **Evidences** - Screenshots e evidências

### Relacionamentos

```
TestCase 1──N TestStep
TestCase N──N TestScenario (via TestScenarioTestCases)
TestCase 1──N Execution
Execution 1──N Evidence
PageObject 1──N Element
TestStep N──1 PageObject
TestStep N──1 Element
```

---

## 🔌 Ports & Adapters

### Ports (Interfaces)

Definidos no **Application Layer**:

- `ITestCaseRepository`
- `IPageObjectRepository`
- `ITestScenarioRepository`
- `IPlaywrightRunner`
- `IEvidenceRepository`
- `ITestDataRepository` (futuro)

### Adapters (Implementações)

Implementados no **Infrastructure Layer**:

- `TestCaseRepository` (EF Core)
- `PageObjectRepository` (EF Core)
- `PlaywrightTestRunner` (Playwright)
- `EvidenceRepository` (EF Core + File System)

**Vantagem:** Fácil substituição de tecnologias. Ex: Trocar Playwright por Selenium bastaria implementar nova versão de `IPlaywrightRunner`.

---

## 🎯 Design Patterns Utilizados

### Repository Pattern

- Abstrai acesso a dados
- Interface no Application, implementação no Infrastructure

### Use Case Pattern

- Cada funcionalidade = um use case
- Orquestração clara e testável

### Dependency Injection

- Configurado no `Program.cs`
- Facilita testes e desacoplamento

### Builder Pattern (Futuro)

- Para construção de test cases complexos

### Strategy Pattern (Futuro)

- Para diferentes estratégias de execução (paralela, sequencial)

---

## 🚀 Escalabilidade

### Atual (MVP)

- Execução síncrona
- Um teste por vez
- Adequado para 10-50 test cases

### Futuro

**Fase 5: Production Ready**

- Background Jobs com Hangfire
- Fila de execuções
- Paralelização
- Distribuição entre workers

```
┌─────────┐     ┌──────────────┐     ┌─────────┐
│ WebAPI  │────►│ Hangfire     │────►│ Worker 1│
└─────────┘     │ Queue        │     └─────────┘
                │              │     ┌─────────┐
                │              │────►│ Worker 2│
                │              │     └─────────┘
                └──────────────┘     ┌─────────┐
                                    │ Worker N│
                                    └─────────┘
```

---

## 🔐 Segurança (Futuro)

### Fase Atual

- Sem autenticação (MVP)
- API aberta em localhost

### Roadmap

- **Fase 4:** JWT Authentication
- **Fase 5:** 
  - HTTPS obrigatório
  - Role-based access control
  - Audit log
  - Secrets management (Azure Key Vault)

---

## 📚 Referências

- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Hexagonal Architecture - Alistair Cockburn](https://alistair.cockburn.us/hexagonal-architecture/)
- [Domain-Driven Design - Eric Evans](https://www.domainlanguage.com/ddd/)

---

**Próximos passos:** [Modelo de Domínio](Modelo-Dominio.md) | [Voltar ao Início](../Home.md)
