# TAMP - Arquitetura Hexagonal Detalhada

**Test Automation Management Platform**

Data: 2026-05-19
Autor: Ldecio

---

## 🎯 Visão Geral da Arquitetura Hexagonal

A arquitetura hexagonal (Ports & Adapters) garante que o **domínio de negócio** permanece **independente** de frameworks, bibliotecas e infraestrutura externa. Isso facilita:

- ✅ **Testabilidade** - Domain testável sem dependências externas
- ✅ **Manutenibilidade** - Mudanças de infraestrutura não afetam domínio
- ✅ **Flexibilidade** - Trocar adapters sem reescrever lógica de negócio
- ✅ **Clean Code** - Separação clara de responsabilidades

---

## 📐 Estrutura de Pastas (C# Solution)

```
TAMP.sln
│
├── src/
│   ├── TAMP.Domain/                    # ❤️ CORE - SEM DEPENDÊNCIAS
│   │   ├── Entities/
│   │   │   ├── TestCase.cs             (Aggregate Root)
│   │   │   ├── TestStep.cs
│   │   │   ├── PageObject.cs
│   │   │   ├── Element.cs
│   │   │   ├── TestExecution.cs
│   │   │   ├── StepResult.cs
│   │   │   └── Evidence.cs
│   │   │
│   │   ├── ValueObjects/
│   │   │   ├── SelectorStrategy.cs
│   │   │   ├── ExecutionMode.cs
│   │   │   ├── TestStatus.cs
│   │   │   ├── ActionType.cs
│   │   │   └── EvidenceType.cs
│   │   │
│   │   ├── DomainServices/
│   │   │   ├── TestStepInterpreter.cs
│   │   │   ├── SelectorResolver.cs
│   │   │   └── EvidenceCaptureStrategy.cs
│   │   │
│   │   ├── DomainEvents/
│   │   │   ├── TestExecutionStarted.cs
│   │   │   ├── TestStepCompleted.cs
│   │   │   ├── TestExecutionCompleted.cs
│   │   │   └── EvidenceCaptured.cs
│   │   │
│   │   └── Exceptions/
│   │       ├── DomainException.cs
│   │       ├── ElementNotFoundException.cs
│   │       └── InvalidTestCaseException.cs
│   │
│   ├── TAMP.Application/               # 🔌 PORTS (Interfaces)
│   │   ├── Ports/
│   │   │   ├── Input/                  (Primary Ports - Driver)
│   │   │   │   ├── ICreateTestCaseUseCase.cs
│   │   │   │   ├── IExecuteTestUseCase.cs
│   │   │   │   ├── IManagePageObjectsUseCase.cs
│   │   │   │   └── IGenerateReportUseCase.cs
│   │   │   │
│   │   │   └── Output/                 (Secondary Ports - Driven)
│   │   │       ├── ITestRepository.cs
│   │   │       ├── IPageObjectRepository.cs
│   │   │       ├── ITestExecutor.cs
│   │   │       ├── IEvidenceCollector.cs
│   │   │       ├── INotificationService.cs
│   │   │       └── ITestDataProvider.cs
│   │   │
│   │   ├── UseCases/
│   │   │   ├── CreateTestCaseUseCase.cs
│   │   │   ├── ExecuteTestUseCase.cs
│   │   │   ├── ManagePageObjectsUseCase.cs
│   │   │   ├── ImportTestDataUseCase.cs
│   │   │   └── GenerateEvidenceReportUseCase.cs
│   │   │
│   │   ├── DTOs/
│   │   │   ├── TestCaseDto.cs
│   │   │   ├── TestStepDto.cs
│   │   │   ├── ExecutionResultDto.cs
│   │   │   └── EvidenceDto.cs
│   │   │
│   │   ├── Commands/                   (CQRS - Write)
│   │   │   ├── CreateTestCaseCommand.cs
│   │   │   ├── ExecuteTestCommand.cs
│   │   │   └── UpdatePageObjectCommand.cs
│   │   │
│   │   ├── Queries/                    (CQRS - Read)
│   │   │   ├── GetTestCaseQuery.cs
│   │   │   ├── GetExecutionHistoryQuery.cs
│   │   │   └── GetDashboardMetricsQuery.cs
│   │   │
│   │   └── Validators/
│   │       ├── CreateTestCaseValidator.cs
│   │       └── ExecuteTestValidator.cs
│   │
│   ├── TAMP.Infrastructure/            # 🔧 ADAPTERS (Implementations)
│   │   ├── Persistence/                (Persistence Adapter - OUTPUT)
│   │   │   ├── TampDbContext.cs
│   │   │   ├── Repositories/
│   │   │   │   ├── TestRepository.cs   (implements ITestRepository)
│   │   │   │   ├── PageObjectRepository.cs
│   │   │   │   └── EvidenceRepository.cs
│   │   │   │
│   │   │   ├── Configurations/         (EF Core Entity Configurations)
│   │   │   │   ├── TestCaseConfiguration.cs
│   │   │   │   ├── TestStepConfiguration.cs
│   │   │   │   └── PageObjectConfiguration.cs
│   │   │   │
│   │   │   └── Migrations/
│   │   │       └── (auto-generated migrations)
│   │   │
│   │   ├── Automation/                 (Automation Adapter - OUTPUT)
│   │   │   ├── PlaywrightTestExecutor.cs (implements ITestExecutor)
│   │   │   ├── BrowserManager.cs
│   │   │   ├── ContextIsolationHandler.cs
│   │   │   ├── IframePopupHandler.cs
│   │   │   └── ActionExecutors/
│   │   │       ├── ClickActionExecutor.cs
│   │   │       ├── FillActionExecutor.cs
│   │   │       ├── NavigateActionExecutor.cs
│   │   │       └── VerifyActionExecutor.cs
│   │   │
│   │   ├── Evidence/                   (Evidence Adapter - OUTPUT)
│   │   │   ├── ScreenshotCollector.cs  (implements IEvidenceCollector)
│   │   │   ├── LogCollector.cs
│   │   │   └── FileStorageService.cs
│   │   │
│   │   ├── Notifications/              (Notification Adapter - OUTPUT)
│   │   │   └── SignalRNotifier.cs      (implements INotificationService)
│   │   │
│   │   ├── BackgroundJobs/             (Background Jobs Adapter - OUTPUT)
│   │   │   ├── TestExecutionJobScheduler.cs
│   │   │   └── EvidenceCleanupJob.cs
│   │   │
│   │   └── ExternalServices/
│   │       └── CsvDataImporter.cs
│   │
│   ├── TAMP.WebApi/                    # 🌐 HTTP ADAPTER (INPUT)
│   │   ├── Controllers/
│   │   │   ├── TestCasesController.cs
│   │   │   ├── PageObjectsController.cs
│   │   │   ├── ExecutionsController.cs
│   │   │   ├── DashboardController.cs
│   │   │   └── TestDataController.cs
│   │   │
│   │   ├── Hubs/                       (SignalR)
│   │   │   └── TestExecutionHub.cs
│   │   │
│   │   ├── Filters/
│   │   │   ├── ExceptionFilter.cs
│   │   │   └── ValidationFilter.cs
│   │   │
│   │   ├── Middleware/
│   │   │   └── ErrorHandlingMiddleware.cs
│   │   │
│   │   ├── Program.cs
│   │   ├── Startup.cs
│   │   └── appsettings.json
│   │
│   └── TAMP.Web/                       # 🖥️ UI ADAPTER (INPUT)
│       ├── Pages/                      (Razor Pages / Blazor)
│       │   ├── PageObjects/
│       │   ├── TestCases/
│       │   ├── Executions/
│       │   └── Dashboard/
│       │
│       ├── Components/
│       │   ├── TestCaseBuilder.razor
│       │   ├── PageObjectDesigner.razor
│       │   └── EvidenceViewer.razor
│       │
│       └── wwwroot/
│           ├── css/
│           ├── js/
│           └── lib/
│
├── tests/
│   ├── TAMP.Domain.Tests/              # ✅ Unit Tests (Domain)
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   └── DomainServices/
│   │
│   ├── TAMP.Application.Tests/         # ✅ Unit Tests (Use Cases)
│   │   └── UseCases/
│   │
│   └── TAMP.IntegrationTests/          # ✅ Integration Tests
│       ├── Persistence/
│       ├── Automation/
│       └── Api/
│
└── docs/                               # 📚 WIKI (Documentação)
    ├── wiki/
    │   ├── Home.md
    │   ├── Arquitetura.md
    │   ├── Guia-Usuario.md
    │   ├── Guia-Desenvolvedor.md
    │   └── API-Reference.md
    │
    └── diagrams/
        └── (diagramas Mermaid)
```

---

## 🔌 PORTS (Interfaces)

### Primary Ports (INPUT - Driver Ports)

Definem **COMO** o mundo externo interage com a aplicação:

```csharp
// TAMP.Application/Ports/Input/IExecuteTestUseCase.cs
namespace TAMP.Application.Ports.Input;

/// <summary>
/// Port para execução de casos de teste.
/// Representa a interface que o mundo externo usa para executar testes.
/// </summary>
public interface IExecuteTestUseCase
{
    /// <summary>
    /// Executa um caso de teste.
    /// </summary>
    /// <param name="command">Comando contendo ID do teste e configurações</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Resultado da execução</returns>
    Task<ExecutionResultDto> ExecuteAsync(
        ExecuteTestCommand command, 
        CancellationToken cancellationToken = default);
}
```

### Secondary Ports (OUTPUT - Driven Ports)

Definem **O QUE** a aplicação precisa do mundo externo:

```csharp
// TAMP.Application/Ports/Output/ITestRepository.cs
namespace TAMP.Application.Ports.Output;

/// <summary>
/// Port para persistência de casos de teste.
/// Abstrai o acesso a dados, permitindo trocar implementação sem afetar domínio.
/// </summary>
public interface ITestRepository
{
    /// <summary>
    /// Busca caso de teste por ID.
    /// </summary>
    Task<TestCase?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Salva caso de teste.
    /// </summary>
    Task<TestCase> SaveAsync(TestCase testCase, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Lista casos de teste por sistema.
    /// </summary>
    Task<IReadOnlyList<TestCase>> GetBySystemAsync(
        int systemId, 
        CancellationToken cancellationToken = default);
}

// TAMP.Application/Ports/Output/ITestExecutor.cs
namespace TAMP.Application.Ports.Output;

/// <summary>
/// Port para execução de testes através de engine de automação (Playwright).
/// Abstrai a biblioteca de automação, permitindo trocar por outra se necessário.
/// </summary>
public interface ITestExecutor
{
    /// <summary>
    /// Executa um caso de teste.
    /// </summary>
    Task<TestExecution> ExecuteAsync(
        TestCase testCase, 
        ExecutionMode mode,
        CancellationToken cancellationToken = default);
        
    /// <summary>
    /// Executa um step individual.
    /// </summary>
    Task<StepResult> ExecuteStepAsync(
        TestStep step, 
        IBrowserContext context,
        CancellationToken cancellationToken = default);
}
```

---

## 🎯 DOMAIN LAYER (Core)

### Entities (Aggregates)

```csharp
// TAMP.Domain/Entities/TestCase.cs
namespace TAMP.Domain.Entities;

/// <summary>
/// Aggregate Root: Caso de Teste.
/// Contém toda a lógica de domínio relacionada a testes.
/// </summary>
public class TestCase
{
    private readonly List<TestStep> _steps = new();
    private readonly List<TestExecution> _executions = new();

    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int SystemId { get; private set; }
    public bool IsActive { get; private set; }
    
    public IReadOnlyList<TestStep> Steps => _steps.AsReadOnly();
    public IReadOnlyList<TestExecution> Executions => _executions.AsReadOnly();

    // Constructor privado - só pode criar via Factory Method
    private TestCase() { }

    /// <summary>
    /// Factory Method para criar novo caso de teste (SOLID: Single Responsibility).
    /// </summary>
    public static TestCase Create(string name, string description, int systemId)
    {
        // Validações de domínio
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome do caso de teste é obrigatório");
            
        if (systemId <= 0)
            throw new DomainException("SystemId inválido");

        return new TestCase
        {
            Name = name,
            Description = description,
            SystemId = systemId,
            IsActive = true
        };
    }

    /// <summary>
    /// Adiciona um step ao caso de teste (SOLID: Interface Segregation).
    /// </summary>
    public void AddStep(TestStep step)
    {
        if (step == null)
            throw new DomainException("Step não pode ser nulo");
            
        // Validação de negócio: sequência deve ser consecutiva
        step.SetSequenceOrder(_steps.Count + 1);
        _steps.Add(step);
    }

    /// <summary>
    /// Inicia execução do teste (Domain Event).
    /// </summary>
    public TestExecution StartExecution(ExecutionMode mode, string browserType)
    {
        if (!IsActive)
            throw new DomainException("Caso de teste inativo não pode ser executado");
            
        if (!_steps.Any())
            throw new DomainException("Caso de teste sem steps não pode ser executado");

        var execution = TestExecution.Create(this.Id, mode, browserType);
        _executions.Add(execution);
        
        // Domain Event
        execution.AddDomainEvent(new TestExecutionStarted(execution.Id, this.Id));
        
        return execution;
    }

    /// <summary>
    /// Desativa caso de teste (Soft Delete pattern).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }
}
```

### Value Objects

```csharp
// TAMP.Domain/ValueObjects/SelectorStrategy.cs
namespace TAMP.Domain.ValueObjects;

/// <summary>
/// Value Object: Estratégia de seleção de elementos.
/// Imutável, comparável por valor (não por referência).
/// </summary>
public class SelectorStrategy : ValueObject
{
    public SelectorType Type { get; private set; }
    public string Value { get; private set; }
    public int Priority { get; private set; }

    private SelectorStrategy() { }

    public static SelectorStrategy Create(SelectorType type, string value, int priority)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Selector value é obrigatório");
            
        if (priority < 1)
            throw new DomainException("Priority deve ser >= 1");

        return new SelectorStrategy
        {
            Type = type,
            Value = value,
            Priority = priority
        };
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Type;
        yield return Value;
        yield return Priority;
    }
}

public enum SelectorType
{
    DataTestId = 1,
    Id = 2,
    Css = 3,
    XPath = 4,
    Text = 5,
    RelativePosition = 6
}
```

### Domain Services

```csharp
// TAMP.Domain/DomainServices/SelectorResolver.cs
namespace TAMP.Domain.DomainServices;

/// <summary>
/// Domain Service: Resolve qual selector usar (multi-fallback strategy).
/// Lógica de domínio que não pertence naturalmente a nenhuma entidade.
/// </summary>
public class SelectorResolver
{
    /// <summary>
    /// Retorna estratégias de seleção ordenadas por prioridade.
    /// </summary>
    public IEnumerable<SelectorStrategy> GetStrategiesInOrder(Element element)
    {
        if (element == null)
            throw new DomainException("Element não pode ser nulo");

        return element.Strategies
            .OrderBy(s => s.Priority)
            .ToList();
    }

    /// <summary>
    /// Valida se um elemento tem estratégias suficientes.
    /// Regra de negócio: todo elemento deve ter ao menos 2 estratégias.
    /// </summary>
    public void ValidateStrategies(Element element)
    {
        if (element.Strategies.Count < 2)
            throw new DomainException(
                "Elemento deve ter ao menos 2 estratégias de seleção para resiliência");
    }
}
```

---

## 🔧 ADAPTERS (Infrastructure)

### Persistence Adapter (EF Core)

```csharp
// TAMP.Infrastructure/Persistence/Repositories/TestRepository.cs
namespace TAMP.Infrastructure.Persistence.Repositories;

/// <summary>
/// Adapter: Implementa ITestRepository usando Entity Framework Core.
/// Pode ser trocado por Dapper, MongoDB, etc., sem afetar domínio.
/// </summary>
public class TestRepository : ITestRepository
{
    private readonly TampDbContext _context;

    public TestRepository(TampDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<TestCase?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TestCases
            .Include(tc => tc.Steps)
                .ThenInclude(ts => ts.Element)
                    .ThenInclude(e => e.Strategies)
            .FirstOrDefaultAsync(tc => tc.Id == id, cancellationToken);
    }

    public async Task<TestCase> SaveAsync(TestCase testCase, CancellationToken cancellationToken = default)
    {
        if (testCase.Id == 0)
            await _context.TestCases.AddAsync(testCase, cancellationToken);
        else
            _context.TestCases.Update(testCase);

        await _context.SaveChangesAsync(cancellationToken);
        return testCase;
    }

    public async Task<IReadOnlyList<TestCase>> GetBySystemAsync(
        int systemId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.TestCases
            .Where(tc => tc.SystemId == systemId && tc.IsActive)
            .Include(tc => tc.Steps)
            .ToListAsync(cancellationToken);
    }
}
```

### Automation Adapter (Playwright)

```csharp
// TAMP.Infrastructure/Automation/PlaywrightTestExecutor.cs
namespace TAMP.Infrastructure.Automation;

/// <summary>
/// Adapter: Implementa ITestExecutor usando Playwright.
/// Isola a dependência do Playwright do resto da aplicação.
/// </summary>
public class PlaywrightTestExecutor : ITestExecutor
{
    private readonly BrowserManager _browserManager;
    private readonly SelectorResolver _selectorResolver;
    private readonly IEvidenceCollector _evidenceCollector;

    public PlaywrightTestExecutor(
        BrowserManager browserManager,
        SelectorResolver selectorResolver,
        IEvidenceCollector evidenceCollector)
    {
        _browserManager = browserManager;
        _selectorResolver = selectorResolver;
        _evidenceCollector = evidenceCollector;
    }

    public async Task<TestExecution> ExecuteAsync(
        TestCase testCase,
        ExecutionMode mode,
        CancellationToken cancellationToken = default)
    {
        var execution = testCase.StartExecution(mode, "chromium");
        
        await using var browser = await _browserManager.LaunchAsync(mode);
        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        foreach (var step in testCase.Steps)
        {
            try
            {
                var result = await ExecuteStepAsync(step, context, cancellationToken);
                execution.AddStepResult(result);

                // Captura evidência se modo headed
                if (mode == ExecutionMode.Headed)
                {
                    var evidence = await _evidenceCollector.CaptureScreenshotAsync(page, step);
                    result.AddEvidence(evidence);
                }
            }
            catch (Exception ex)
            {
                var failedResult = StepResult.CreateFailed(step.Id, ex.Message, ex.StackTrace);
                execution.AddStepResult(failedResult);
                execution.MarkAsFailed();
                break;
            }
        }

        if (execution.Status != TestStatus.Failed)
            execution.MarkAsSuccess();

        execution.Complete();
        return execution;
    }

    public async Task<StepResult> ExecuteStepAsync(
        TestStep step,
        IBrowserContext context,
        CancellationToken cancellationToken = default)
    {
        var page = context.Pages.FirstOrDefault() 
            ?? await context.NewPageAsync();

        // Usa SelectorResolver para tentar múltiplas estratégias
        var strategies = _selectorResolver.GetStrategiesInOrder(step.Element);
        ILocator? locator = null;

        foreach (var strategy in strategies)
        {
            try
            {
                locator = GetLocator(page, strategy);
                await locator.WaitForAsync(new() { Timeout = 5000 });
                break; // Encontrou!
            }
            catch
            {
                // Tenta próxima strategy
                continue;
            }
        }

        if (locator == null)
            throw new ElementNotFoundException($"Elemento {step.Element.Name} não encontrado");

        // Executa ação
        await ExecuteActionAsync(locator, step.ActionType, step.Parameters);

        return StepResult.CreateSuccess(step.Id, DateTime.UtcNow);
    }

    private ILocator GetLocator(IPage page, SelectorStrategy strategy)
    {
        return strategy.Type switch
        {
            SelectorType.DataTestId => page.Locator($"[data-testid='{strategy.Value}']"),
            SelectorType.Id => page.Locator($"#{strategy.Value}"),
            SelectorType.Css => page.Locator(strategy.Value),
            SelectorType.XPath => page.Locator($"xpath={strategy.Value}"),
            SelectorType.Text => page.GetByText(strategy.Value),
            _ => throw new NotSupportedException($"Selector type {strategy.Type} não suportado")
        };
    }

    private async Task ExecuteActionAsync(ILocator locator, ActionType actionType, string? parameters)
    {
        switch (actionType)
        {
            case ActionType.Click:
                await locator.ClickAsync();
                break;
            case ActionType.Fill:
                await locator.FillAsync(parameters ?? string.Empty);
                break;
            case ActionType.Select:
                await locator.SelectOptionAsync(parameters ?? string.Empty);
                break;
            // ... outros action types
        }
    }
}
```

---

## 🌐 HTTP Adapter (Controllers)

```csharp
// TAMP.WebApi/Controllers/TestCasesController.cs
namespace TAMP.WebApi.Controllers;

/// <summary>
/// HTTP Adapter: Expõe casos de teste via REST API.
/// Traduz requisições HTTP para comandos/queries da aplicação.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TestCasesController : ControllerBase
{
    private readonly ICreateTestCaseUseCase _createTestCaseUseCase;
    private readonly IExecuteTestUseCase _executeTestUseCase;

    public TestCasesController(
        ICreateTestCaseUseCase createTestCaseUseCase,
        IExecuteTestUseCase executeTestUseCase)
    {
        _createTestCaseUseCase = createTestCaseUseCase;
        _executeTestUseCase = executeTestUseCase;
    }

    /// <summary>
    /// Cria novo caso de teste.
    /// </summary>
    /// <param name="command">Dados do caso de teste</param>
    /// <returns>Caso de teste criado</returns>
    [HttpPost]
    [ProducesResponseType(typeof(TestCaseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTestCaseCommand command)
    {
        var result = await _createTestCaseUseCase.ExecuteAsync(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Executa caso de teste.
    /// </summary>
    /// <param name="id">ID do caso de teste</param>
    /// <param name="command">Configurações de execução</param>
    /// <returns>Resultado da execução</returns>
    [HttpPost("{id}/execute")]
    [ProducesResponseType(typeof(ExecutionResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Execute(int id, [FromBody] ExecuteTestCommand command)
    {
        command.TestCaseId = id;
        var result = await _executeTestUseCase.ExecuteAsync(command);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        // Implementation
        return Ok();
    }
}
```

---

## 📚 Documentação (WIKI)

### Estrutura da Wiki

```markdown
# TAMP - Test Automation Management Platform

## 🏠 Home

Bem-vindo à Wiki do TAMP! Aqui você encontra toda a documentação da plataforma.

- [Arquitetura](Arquitetura.md)
- [Guia do Usuário](Guia-Usuario.md)
- [Guia do Desenvolvedor](Guia-Desenvolvedor.md)
- [API Reference](API-Reference.md)
- [Troubleshooting](Troubleshooting.md)

---

## 🏗️ Arquitetura

### Visão Geral

TAMP utiliza **Arquitetura Hexagonal** (Ports & Adapters) para garantir separação de responsabilidades e independência do domínio.

[Diagrama da Arquitetura]

### Camadas

#### Domain Layer (Core)
- **Responsabilidade:** Lógica de negócio pura
- **Dependências:** NENHUMA
- **Componentes:** Entities, Value Objects, Domain Services, Domain Events

[Ver código exemplo]

#### Application Layer (Ports)
- **Responsabilidade:** Orquestração de use cases
- **Dependências:** Domain apenas
- **Componentes:** Use Cases, DTOs, Ports (interfaces)

[Ver código exemplo]

... continua
```

### Auto-Geração de Docs (XML Comments + DocFx)

```csharp
/// <summary>
/// Caso de teste automatizado.
/// </summary>
/// <remarks>
/// Um caso de teste é composto por múltiplos steps que são executados sequencialmente.
/// Cada execução gera evidências (screenshots ou logs) armazenadas para auditoria.
/// </remarks>
/// <example>
/// <code>
/// var testCase = TestCase.Create("Login com sucesso", "Testa login com credenciais válidas", systemId: 1);
/// testCase.AddStep(TestStep.Create(/* ... */));
/// var execution = testCase.StartExecution(ExecutionMode.Headed, "chromium");
/// </code>
/// </example>
public class TestCase
{
    // ...
}
```

---

## ✅ Princípios SOLID Aplicados

### Single Responsibility Principle (SRP)
- ✅ Cada classe tem **uma única razão para mudar**
- ✅ `TestRepository`: apenas persistência
- ✅ `PlaywrightTestExecutor`: apenas execução de testes
- ✅ `ScreenshotCollector`: apenas captura de evidências

### Open/Closed Principle (OCP)
- ✅ **Aberto para extensão:** Novos adapters podem ser adicionados sem modificar domínio
- ✅ **Fechado para modificação:** Domínio não muda ao trocar Playwright por outra ferramenta
- ✅ Exemplo: Adicionar `SeleniumTestExecutor` implementando `ITestExecutor`

### Liskov Substitution Principle (LSP)
- ✅ Qualquer implementação de `ITestRepository` pode ser substituída
- ✅ `InMemoryTestRepository` (para testes) substitui `TestRepository` (EF Core)

### Interface Segregation Principle (ISP)
- ✅ Interfaces focadas e específicas
- ✅ `ITestExecutor`, `IEvidenceCollector`, `INotificationService` são independentes
- ✅ Clientes não dependem de métodos que não usam

### Dependency Inversion Principle (DIP)
- ✅ **Domain não depende de Infrastructure**
- ✅ Application depende de **abstrações** (Ports), não de implementações
- ✅ Infrastructure depende de Domain/Application (inversão de dependência)

---

## 🧪 Testabilidade

### Unit Tests (Domain)

```csharp
// TAMP.Domain.Tests/Entities/TestCaseTests.cs
public class TestCaseTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateTestCase()
    {
        // Arrange
        var name = "Test Login";
        var description = "Test user login";
        var systemId = 1;

        // Act
        var testCase = TestCase.Create(name, description, systemId);

        // Assert
        testCase.Should().NotBeNull();
        testCase.Name.Should().Be(name);
        testCase.IsActive.Should().BeTrue();
    }

    [Fact]
    public void AddStep_ShouldSetCorrectSequenceOrder()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);
        var step1 = TestStep.Create(/* ... */);
        var step2 = TestStep.Create(/* ... */);

        // Act
        testCase.AddStep(step1);
        testCase.AddStep(step2);

        // Assert
        testCase.Steps[0].SequenceOrder.Should().Be(1);
        testCase.Steps[1].SequenceOrder.Should().Be(2);
    }
}
```

### Integration Tests (com Test Doubles)

```csharp
// TAMP.IntegrationTests/UseCases/ExecuteTestUseCaseTests.cs
public class ExecuteTestUseCaseTests
{
    [Fact]
    public async Task Execute_WithValidTestCase_ShouldSucceed()
    {
        // Arrange - Mock de ITestExecutor
        var mockExecutor = new Mock<ITestExecutor>();
        mockExecutor
            .Setup(x => x.ExecuteAsync(It.IsAny<TestCase>(), It.IsAny<ExecutionMode>(), default))
            .ReturnsAsync(TestExecution.CreateSuccess(/* ... */));

        var useCase = new ExecuteTestUseCase(mockExecutor.Object, /* other deps */);

        // Act
        var result = await useCase.ExecuteAsync(new ExecuteTestCommand { TestCaseId = 1 });

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be(TestStatus.Success);
    }
}
```

---

## 🎯 Benefícios da Arquitetura Hexagonal

| Aspecto | Benefício | Exemplo |
|---------|-----------|---------|
| **Testabilidade** | Domain testável sem dependências externas | Testes unitários puros sem mocks complexos |
| **Manutenibilidade** | Mudanças de infraestrutura não afetam domínio | Trocar EF Core por Dapper sem reescrever lógica |
| **Flexibilidade** | Trocar adapters facilmente | Substituir Playwright por Selenium |
| **Independência** | Domínio não conhece frameworks | Migrar de ASP.NET para outra stack |
| **Clean Code** | Separação clara de responsabilidades | Cada camada tem propósito bem definido |
| **Evolutibilidade** | Adicionar features sem quebrar existentes | Novos adapters sem modificar core |

---

**Status:** ✅ Arquitetura Hexagonal Completa Definida
**Próximo Passo:** Implementação Fase 1 ou Criação de Diagramas Atualizados
