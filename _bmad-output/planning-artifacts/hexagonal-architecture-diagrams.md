# TAMP - Diagramas Arquitetura Hexagonal

**Test Automation Management Platform - Ports & Adapters**

Data: 2026-05-19
Autor: Ldecio

---

## 🔷 Diagrama 1: Arquitetura Hexagonal - Visão Conceitual

```mermaid
flowchart TB
    subgraph external["🌍 MUNDO EXTERNO"]
        web["Web UI<br/>(ASP.NET/Blazor)"]
        api["REST API<br/>(HTTP)"]
        cli["CLI Tools"]
        jobs["Background Jobs<br/>(Hangfire)"]
    end
    
    subgraph hexagon["⬡ HEXÁGONO (Application Core)"]
        direction TB
        
        subgraph domain["❤️ DOMAIN LAYER"]
            entities["Entities<br/>(TestCase, PageObject)"]
            vos["Value Objects<br/>(SelectorStrategy)"]
            domainServices["Domain Services<br/>(SelectorResolver)"]
            events["Domain Events"]
        end
        
        subgraph application["🔌 APPLICATION LAYER"]
            ports["PORTS<br/>(Interfaces)"]
            usecases["Use Cases<br/>(ExecuteTest)"]
            dtos["DTOs"]
        end
        
        domain --> application
    end
    
    subgraph adapters["🔧 ADAPTERS (Infrastructure)"]
        direction LR
        db["SQL Server<br/>(EF Core)"]
        playwright["Playwright<br/>(Automation)"]
        signalr["SignalR<br/>(Notifications)"]
        files["File Storage<br/>(Evidence)"]
    end
    
    web -->|"Primary Port<br/>(INPUT)"| ports
    api -->|"Primary Port<br/>(INPUT)"| ports
    cli -->|"Primary Port<br/>(INPUT)"| ports
    jobs -->|"Primary Port<br/>(INPUT)"| ports
    
    ports -->|"Secondary Port<br/>(OUTPUT)"| db
    ports -->|"Secondary Port<br/>(OUTPUT)"| playwright
    ports -->|"Secondary Port<br/>(OUTPUT)"| signalr
    ports -->|"Secondary Port<br/>(OUTPUT)"| files
    
    style hexagon fill:#f3e5f5,stroke:#7b1fa2,stroke-width:4px
    style domain fill:#fce4ec,stroke:#c2185b,stroke-width:2px
    style application fill:#fff9c4,stroke:#f57f17,stroke-width:2px
    style external fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style adapters fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
```

---

## 🏗️ Diagrama 2: Camadas e Dependências (Clean Architecture)

```mermaid
flowchart TB
    subgraph presentation["PRESENTATION LAYER"]
        ui["Web UI<br/>Controllers<br/>Views/Pages"]
    end
    
    subgraph application["APPLICATION LAYER"]
        usecases["Use Cases"]
        ports["Ports (Interfaces)"]
        commands["Commands/Queries"]
    end
    
    subgraph domain["DOMAIN LAYER (Core)"]
        entities["Entities"]
        valueobjects["Value Objects"]
        domainservices["Domain Services"]
        domainevents["Domain Events"]
    end
    
    subgraph infrastructure["INFRASTRUCTURE LAYER"]
        persistence["Persistence<br/>(EF Core)"]
        automation["Automation<br/>(Playwright)"]
        notifications["Notifications<br/>(SignalR)"]
        evidence["Evidence<br/>(File System)"]
    end
    
    presentation -->|Depends on| application
    application -->|Depends on| domain
    infrastructure -->|Implements| ports
    infrastructure -->|Depends on| domain
    
    domain -.->|"NO Dependencies<br/>(Pure Domain)"| domain
    
    style domain fill:#fce4ec,stroke:#c2185b,stroke-width:4px
    style application fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    style presentation fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style infrastructure fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
```

---

## 📁 Diagrama 3: Estrutura de Pastas C# (Solution)

```mermaid
flowchart TB
    root["TAMP.sln"]
    
    subgraph src["src/"]
        domain["TAMP.Domain/<br/>❤️ CORE - NO DEPENDENCIES"]
        app["TAMP.Application/<br/>🔌 PORTS & USE CASES"]
        infra["TAMP.Infrastructure/<br/>🔧 ADAPTERS"]
        webapi["TAMP.WebApi/<br/>🌐 HTTP ADAPTER"]
        web["TAMP.Web/<br/>🖥️ UI ADAPTER"]
    end
    
    subgraph tests["tests/"]
        domainTests["TAMP.Domain.Tests"]
        appTests["TAMP.Application.Tests"]
        integrationTests["TAMP.IntegrationTests"]
    end
    
    subgraph docs["docs/"]
        wiki["wiki/<br/>📚 Markdown Docs"]
        diagrams["diagrams/<br/>📊 Mermaid"]
    end
    
    root --> src
    root --> tests
    root --> docs
    
    domain -.->|"References: NONE"| domain
    app -.->|"References"| domain
    infra -.->|"References"| app
    infra -.->|"References"| domain
    webapi -.->|"References"| app
    webapi -.->|"References"| infra
    web -.->|"References"| app
    
    style domain fill:#fce4ec,stroke:#c2185b,stroke-width:3px
    style app fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    style infra fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
    style webapi fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style web fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
```

---

## 🔄 Diagrama 4: Fluxo de Execução - Arquitetura Hexagonal

```mermaid
sequenceDiagram
    autonumber
    
    actor User as 👤 Usuário
    participant UI as Web UI<br/>(Presentation)
    participant Controller as TestCasesController<br/>(HTTP Adapter)
    participant UseCase as ExecuteTestUseCase<br/>(Application)
    participant Domain as TestCase<br/>(Domain Entity)
    participant Port as ITestExecutor<br/>(Port)
    participant Adapter as PlaywrightTestExecutor<br/>(Adapter)
    participant DB as SQL Server<br/>(via Repository)
    
    User->>UI: Clica "Run Test"
    UI->>Controller: POST /api/testcases/1/execute
    
    Note over Controller: HTTP Adapter<br/>(INPUT)
    Controller->>UseCase: ExecuteAsync(command)
    
    Note over UseCase: Application Layer<br/>(Orchestration)
    UseCase->>Port: GetByIdAsync(1)
    Port->>DB: Query TestCase
    DB-->>Port: TestCase Entity
    Port-->>UseCase: TestCase
    
    UseCase->>Domain: StartExecution(mode, browser)
    Note over Domain: Domain Logic<br/>(Pure Business Rules)
    Domain-->>UseCase: TestExecution created
    
    UseCase->>Port: ExecuteAsync(testCase, mode)
    Note over Port: Secondary Port<br/>(Interface)
    Port->>Adapter: ExecuteAsync(testCase, mode)
    
    Note over Adapter: Automation Adapter<br/>(OUTPUT - Playwright)
    Adapter->>Adapter: Launch Browser
    loop For each TestStep
        Adapter->>Adapter: ExecuteStepAsync(step)
        Adapter->>Adapter: Resolve Selector (Multi-fallback)
        Adapter->>Adapter: Execute Action
        Adapter->>Adapter: Capture Evidence
    end
    Adapter-->>Port: TestExecution (with results)
    
    Port-->>UseCase: TestExecution
    UseCase->>Port: SaveAsync(testExecution)
    Port->>DB: INSERT TestExecution
    DB-->>Port: Saved
    
    UseCase-->>Controller: ExecutionResultDto
    Controller-->>UI: 200 OK + Result
    UI-->>User: Exibe Resultados
    
    Note over User,DB: Dependency Flow:<br/>UI → Controller → UseCase → Port → Adapter<br/>Domain não conhece nada externo!
```

---

## 🔌 Diagrama 5: Ports & Adapters - Detalhamento

```mermaid
flowchart LR
    subgraph primary["PRIMARY PORTS (INPUT)<br/>Como o mundo interage com a aplicação"]
        p1["ICreateTestCaseUseCase"]
        p2["IExecuteTestUseCase"]
        p3["IManagePageObjectsUseCase"]
        p4["IGenerateReportUseCase"]
    end
    
    subgraph core["APPLICATION CORE"]
        direction TB
        usecases["Use Cases<br/>(Implementam Primary Ports)"]
        domain["Domain Layer<br/>(Entities, VOs, Services)"]
        usecases --> domain
    end
    
    subgraph secondary["SECONDARY PORTS (OUTPUT)<br/>O que a aplicação precisa do mundo"]
        s1["ITestRepository"]
        s2["IPageObjectRepository"]
        s3["ITestExecutor"]
        s4["IEvidenceCollector"]
        s5["INotificationService"]
    end
    
    subgraph inputAdapters["INPUT ADAPTERS<br/>(Drivers)"]
        ia1["REST API Controller"]
        ia2["Web UI"]
        ia3["CLI Commands"]
        ia4["Background Jobs"]
    end
    
    subgraph outputAdapters["OUTPUT ADAPTERS<br/>(Driven)"]
        oa1["TestRepository<br/>(EF Core)"]
        oa2["PlaywrightTestExecutor"]
        oa3["ScreenshotCollector"]
        oa4["SignalRNotifier"]
    end
    
    ia1 -->|"Calls"| p1
    ia1 -->|"Calls"| p2
    ia2 -->|"Calls"| p3
    ia3 -->|"Calls"| p4
    ia4 -->|"Calls"| p2
    
    p1 --> core
    p2 --> core
    p3 --> core
    p4 --> core
    
    core -->|"Needs"| s1
    core -->|"Needs"| s2
    core -->|"Needs"| s3
    core -->|"Needs"| s4
    core -->|"Needs"| s5
    
    s1 -.->|"Implemented by"| oa1
    s3 -.->|"Implemented by"| oa2
    s4 -.->|"Implemented by"| oa3
    s5 -.->|"Implemented by"| oa4
    
    style core fill:#f3e5f5,stroke:#7b1fa2,stroke-width:4px
    style primary fill:#fff9c4,stroke:#f57f17,stroke-width:2px
    style secondary fill:#fff9c4,stroke:#f57f17,stroke-width:2px
    style inputAdapters fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style outputAdapters fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
```

---

## 🎯 Diagrama 6: SOLID Principles Aplicados

```mermaid
flowchart TB
    subgraph solid["SOLID PRINCIPLES"]
        direction TB
        
        subgraph srp["S - Single Responsibility"]
            srp1["TestRepository<br/>Apenas persistência"]
            srp2["PlaywrightTestExecutor<br/>Apenas execução"]
            srp3["SelectorResolver<br/>Apenas resolução de seletores"]
        end
        
        subgraph ocp["O - Open/Closed"]
            ocp1["ITestExecutor Interface<br/>Aberto para extensão"]
            ocp2["PlaywrightTestExecutor<br/>Implementação"]
            ocp3["SeleniumTestExecutor<br/>Nova implementação<br/>(sem modificar domínio)"]
            
            ocp1 -.->|"Implements"| ocp2
            ocp1 -.->|"Implements"| ocp3
        end
        
        subgraph lsp["L - Liskov Substitution"]
            lsp1["ITestRepository"]
            lsp2["TestRepository<br/>(EF Core)"]
            lsp3["InMemoryTestRepository<br/>(Para testes)"]
            
            lsp1 -.->|"Substitutable"| lsp2
            lsp1 -.->|"Substitutable"| lsp3
        end
        
        subgraph isp["I - Interface Segregation"]
            isp1["ITestExecutor<br/>(focado em execução)"]
            isp2["IEvidenceCollector<br/>(focado em evidências)"]
            isp3["INotificationService<br/>(focado em notificações)"]
        end
        
        subgraph dip["D - Dependency Inversion"]
            dip1["Domain Layer<br/>(não depende de nada)"]
            dip2["Application Layer<br/>(depende de Ports)"]
            dip3["Infrastructure Layer<br/>(implementa Ports)"]
            
            dip2 -->|"Depends on"| dip1
            dip3 -->|"Depends on"| dip2
            dip3 -->|"Depends on"| dip1
        end
    end
    
    style srp fill:#ffebee,stroke:#c62828,stroke-width:2px
    style ocp fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style lsp fill:#e3f2fd,stroke:#1565c0,stroke-width:2px
    style isp fill:#fff3e0,stroke:#e65100,stroke-width:2px
    style dip fill:#f3e5f5,stroke:#6a1b9a,stroke-width:2px
```

---

## 🗄️ Diagrama 7: Domain Model (DDD)

```mermaid
erDiagram
    TestCase ||--o{ TestStep : "contains"
    TestCase ||--o{ TestExecution : "executed as"
    TestCase }o--o| System : "belongs to"
    TestCase }o--o| TestDataSet : "uses"
    
    PageObject ||--o{ Element : "contains"
    PageObject }o--|| System : "belongs to"
    
    Element ||--o{ SelectorStrategy : "has multiple"
    
    TestStep }o--o| Element : "references"
    TestStep }o--o| ActionType : "performs"
    TestStep }o--o| CompositeAction : "or uses"
    
    TestExecution ||--o{ StepResult : "contains"
    StepResult ||--o{ Evidence : "has"
    
    CompositeAction ||--o{ CompositeStep : "composed of"
    
    TestCase {
        int Id PK "Aggregate Root"
        string Name
        string Description
        bool IsActive
    }
    
    TestStep {
        int Id PK
        int SequenceOrder
        string Parameters
    }
    
    Element {
        int Id PK
        string Name
        string ElementType
    }
    
    SelectorStrategy {
        int Priority "1=highest"
        string Type "DataTestId, CSS, XPath"
        string Value
    }
    
    TestExecution {
        int Id PK
        datetime StartedAt
        datetime FinishedAt
        string Status "Pending, Running, Success, Failed"
        string ExecutionMode "Headed, Headless"
    }
    
    StepResult {
        int Id PK
        string Status
        string ErrorMessage
        int DurationMs
    }
    
    Evidence {
        int Id PK
        string Type "Screenshot, Log"
        string FilePath
        datetime CapturedAt
    }
    
    ActionType {
        int Id PK
        string Code "CLICK, FILL, NAVIGATE"
        string Name
    }
    
    CompositeAction {
        int Id PK
        string Name "Login com Admin"
        string Description
    }
```

---

## ⚡ Diagrama 8: Fluxo de Criação de Test Case (CQRS)

```mermaid
flowchart TB
    start(["👤 Usuário cria Test Case"])
    
    subgraph ui["WEB UI"]
        form["Test Case Builder<br/>Preenche formulário"]
    end
    
    subgraph controller["CONTROLLER (Adapter)"]
        endpoint["POST /api/testcases"]
        validate["Valida Request"]
    end
    
    subgraph application["APPLICATION LAYER"]
        command["CreateTestCaseCommand"]
        usecase["CreateTestCaseUseCase"]
        validator["Command Validator"]
    end
    
    subgraph domain["DOMAIN LAYER"]
        factory["TestCase.Create()<br/>(Factory Method)"]
        entity["TestCase Entity<br/>(Aggregate Root)"]
        domainValidation["Domain Validation"]
    end
    
    subgraph infrastructure["INFRASTRUCTURE"]
        repo["TestRepository"]
        efcore["EF Core DbContext"]
        db[("SQL Server")]
    end
    
    start --> form
    form -->|"Submit"| endpoint
    endpoint --> validate
    validate -->|"Valid"| command
    
    command --> validator
    validator -->|"Business Rules OK"| usecase
    
    usecase --> factory
    factory --> domainValidation
    domainValidation -->|"Domain Rules OK"| entity
    
    entity --> usecase
    usecase -->|"ITestRepository.SaveAsync()"| repo
    repo --> efcore
    efcore --> db
    
    db -.->|"Saved"| efcore
    efcore -.->|"Entity with ID"| repo
    repo -.->|"TestCase"| usecase
    usecase -.->|"TestCaseDto"| endpoint
    endpoint -.->|"201 Created"| form
    form -.->|"Success Message"| start
    
    style ui fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style controller fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style application fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    style domain fill:#fce4ec,stroke:#c2185b,stroke-width:3px
    style infrastructure fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
```

---

## 🧪 Diagrama 9: Testabilidade - Unit Tests sem Mocks

```mermaid
flowchart LR
    subgraph tests["UNIT TESTS (Domain)"]
        test1["TestCaseTests<br/>✅ Testa lógica pura"]
        test2["SelectorResolverTests<br/>✅ Testa estratégias"]
        test3["TestExecutionTests<br/>✅ Testa transições"]
    end
    
    subgraph domain["DOMAIN LAYER"]
        entity1["TestCase"]
        service1["SelectorResolver"]
        entity2["TestExecution"]
    end
    
    subgraph noMocks["🚫 SEM MOCKS NECESSÁRIOS"]
        note1["Domain não tem<br/>dependências externas!"]
        note2["Testes puros e rápidos"]
        note3["100% de coverage"]
    end
    
    test1 -->|"Testa diretamente"| entity1
    test2 -->|"Testa diretamente"| service1
    test3 -->|"Testa diretamente"| entity2
    
    domain -.-> noMocks
    
    style tests fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px
    style domain fill:#fce4ec,stroke:#c2185b,stroke-width:3px
    style noMocks fill:#fff9c4,stroke:#f57f17,stroke-width:2px
```

```mermaid
flowchart LR
    subgraph integrationTests["INTEGRATION TESTS"]
        test1["ExecuteTestUseCaseTests<br/>✅ Com mocks de Ports"]
        test2["TestRepositoryTests<br/>✅ Com DB in-memory"]
        test3["PlaywrightExecutorTests<br/>✅ Com browser real"]
    end
    
    subgraph mocks["TEST DOUBLES"]
        mock1["Mock<ITestExecutor>"]
        mock2["InMemoryDbContext"]
        mock3["Mock<IEvidenceCollector>"]
    end
    
    subgraph realDeps["DEPENDENCIES REAIS"]
        real1["SQL Server TestContainer"]
        real2["Playwright Browser"]
    end
    
    test1 -->|"Usa"| mock1
    test1 -->|"Usa"| mock3
    test2 -->|"Usa"| mock2
    test2 -.->|"Ou usa"| real1
    test3 -->|"Usa"| real2
    
    style integrationTests fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    style mocks fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style realDeps fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
```

---

## 🔄 Diagrama 10: Substituibilidade de Adapters (OCP)

```mermaid
flowchart TB
    subgraph usecase["USE CASE<br/>(Application Layer)"]
        exec["ExecuteTestUseCase"]
    end
    
    subgraph port["PORT (Interface)"]
        interface["ITestExecutor<br/>ExecuteAsync(testCase, mode)"]
    end
    
    subgraph adapters["ADAPTERS (Implementations)"]
        adapter1["PlaywrightTestExecutor<br/>✅ Implementação atual"]
        adapter2["SeleniumTestExecutor<br/>⚡ Trocar facilmente"]
        adapter3["CypressTestExecutor<br/>⚡ Adicionar novo"]
        adapter4["MockTestExecutor<br/>⚡ Para testes"]
    end
    
    exec -->|"Depende apenas de"| interface
    
    interface -.->|"Implementado por"| adapter1
    interface -.->|"Implementado por"| adapter2
    interface -.->|"Implementado por"| adapter3
    interface -.->|"Implementado por"| adapter4
    
    note["✅ UseCase NÃO MUDA<br/>ao trocar adapter!<br/><br/>Open/Closed Principle:<br/>Aberto para extensão,<br/>Fechado para modificação"]
    
    adapters -.-> note
    
    style usecase fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    style port fill:#fff9c4,stroke:#f57f17,stroke-width:3px
    style adapters fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
    style adapter1 fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px
    style note fill:#ffebee,stroke:#c62828,stroke-width:2px
```

---

## 📊 Diagrama 11: Comparação - Antes vs Depois

```mermaid
flowchart LR
    subgraph before["❌ ANTES<br/>(Arquitetura Tradicional)"]
        direction TB
        b1["UI"]
        b2["Business Logic"]
        b3["Data Access"]
        b4["Database"]
        
        b1 --> b2
        b2 --> b3
        b3 --> b4
        
        bnote["Problemas:<br/>- Acoplamento alto<br/>- Difícil testar<br/>- Difícil trocar DB<br/>- Lógica espalhada"]
    end
    
    subgraph after["✅ DEPOIS<br/>(Arquitetura Hexagonal)"]
        direction TB
        a1["Presentation<br/>(Adapter)"]
        a2["Application<br/>(Ports)"]
        a3["Domain<br/>(Core)"]
        a4["Infrastructure<br/>(Adapters)"]
        
        a1 --> a2
        a2 --> a3
        a4 --> a2
        
        anote["Benefícios:<br/>✅ Baixo acoplamento<br/>✅ Testável<br/>✅ Flexível<br/>✅ Lógica centralizada"]
    end
    
    before -.->|"MIGRAÇÃO"| after
    
    style before fill:#ffebee,stroke:#c62828,stroke-width:2px
    style after fill:#e8f5e9,stroke:#2e7d32,stroke-width:3px
    style bnote fill:#ffcdd2,stroke:#b71c1c,stroke-width:1px
    style anote fill:#c8e6c9,stroke:#1b5e20,stroke-width:1px
```

---

## 🎨 Legenda de Cores (Padrão TAMP)

| Cor | Camada/Componente | Descrição |
|-----|-------------------|-----------|
| 🔴 **Vermelho/Rosa** | **Domain Layer** | Core da aplicação - lógica de negócio pura |
| 🟠 **Laranja** | **Application Layer** | Ports, Use Cases, orquestração |
| 🟡 **Amarelo** | **Ports (Interfaces)** | Contratos entre camadas |
| 🟢 **Verde** | **Infrastructure/Adapters** | Implementações técnicas (DB, Playwright) |
| 🔵 **Azul** | **Presentation Layer** | UI, Controllers, API |

---

## 📐 Princípios Arquiteturais Visuais

```mermaid
flowchart TB
    subgraph principles["PRINCÍPIOS DA ARQUITETURA HEXAGONAL"]
        p1["1️⃣ Domain é o CENTRO<br/>e não depende de NADA"]
        p2["2️⃣ Application define PORTS<br/>(interfaces)"]
        p3["3️⃣ Infrastructure implementa ADAPTERS<br/>(tecnologias específicas)"]
        p4["4️⃣ Dependências apontam<br/>PARA DENTRO (Domain)"]
        p5["5️⃣ Fácil trocar adapters<br/>SEM modificar Domain"]
        p6["6️⃣ Testável em ISOLAMENTO<br/>(Domain puro)"]
    end
    
    style p1 fill:#fce4ec,stroke:#c2185b,stroke-width:2px
    style p2 fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    style p3 fill:#e8f5e9,stroke:#388e3c,stroke-width:2px
    style p4 fill:#fff9c4,stroke:#f57f17,stroke-width:2px
    style p5 fill:#e1f5ff,stroke:#0288d1,stroke-width:2px
    style p6 fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px
```

---

**Status:** ✅ Diagramas Arquitetura Hexagonal Completos
**Total:** 11 diagramas detalhados + legenda
**Próximo Passo:** Scaffolding do projeto C# ou Modelo de Dados SQL
