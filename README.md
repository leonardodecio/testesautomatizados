# TAMP - Test Automation Management Platform

## Arquitetura Hexagonal | Clean Architecture | SOLID | DDD

> 🆕 **Última atualização:** 26 de Maio de 2026  
> 🚀 **Melhorias recentes:** Testes de API, filtros avançados no dashboard, histórico paginado  
> 📊 **Status:** 90% completo - Fase 4 de 5

---

## 🎯 Destaques Recentes (Maio 2026)

### ✨ Novas Funcionalidades

- ✅ **Drag-and-Drop para Passos** - Reordenação visual intuitiva com @dnd-kit
- ✅ **Busca Automática em Iframes** - Eliminação de SWITCH_FRAME manual
- ✅ **Visualização Hierárquica** - Status detalhado de cada passo nos cenários
- ✅ **Contexto Compartilhado** - Navegador único para cenários (3x mais rápido)
- ✅ **Testes de API** - Executor dedicado com evidência de request/response
- ✅ **Histórico Paginado** - Endpoint dedicado com filtros avançados

### 🐛 Correções Críticas

- ✅ Status de execução corrigido - Mensagens contextualizadas
- ✅ Seletores `text=` funcionando - CountAsync ao invés de WaitForAsync
- ✅ Segundo caso de teste em cenários - Contexto preservado

📖 [Veja detalhes completos das melhorias](docs/features/Maio-2026-Melhorias.md)

---

## 🏗️ Visão Geral da Arquitetura

TAMP utiliza **Arquitetura Hexagonal** (Ports & Adapters) para garantir:

- ✅ **Independência do domínio** - Core sem dependências externas
- ✅ **Testabilidade** - Domain testável sem mocks
- ✅ **Flexibilidade** - Trocar adapters sem reescrever lógica
- ✅ **Manutenibilidade** - Separação clara de responsabilidades

### Estrutura do Projeto

```text
TAMP.sln
├── src/
│   ├── TAMP.Domain/              ❤️ CORE - SEM DEPENDÊNCIAS
│   │   ├── Entities/             (TestCase, TestStep, etc.)
│   │   ├── ValueObjects/         (ExecutionMode, SelectorStrategy)
│   │   ├── DomainServices/       (SelectorResolver, TestStepInterpreter)
│   │   ├── DomainEvents/         (TestExecutionStarted, etc.)
│   │   └── Exceptions/           (DomainException)
│   │
│   ├── TAMP.Application/         🔌 PORTS & USE CASES
│   │   ├── Ports/
│   │   │   ├── Input/            (IExecuteTestUseCase, etc.)
│   │   │   └── Output/           (ITestRepository, ITestExecutor, etc.)
│   │   ├── UseCases/             (ExecuteTestUseCase, etc.)
│   │   ├── DTOs/                 (TestCaseDto, ExecutionResultDto)
│   │   └── Commands/Queries/     (CQRS)
│   │
│   ├── TAMP.Infrastructure/      🔧 ADAPTERS
│   │   ├── Persistence/          (EF Core, Repositories)
│   │   ├── Automation/           (Playwright)
│   │   ├── Evidence/             (Screenshots, Logs)
│   │   ├── Notifications/        (SignalR)
│   │   └── BackgroundJobs/       (Hangfire)
│   │
│   └── TAMP.WebApi/              🌐 HTTP ADAPTER (INPUT)
│       ├── Controllers/
│       ├── Hubs/                 (SignalR)
│       └── Program.cs
│
├── tests/
│   ├── TAMP.Domain.Tests/        ✅ Unit Tests (sem mocks!)
│   ├── TAMP.Application.Tests/   ✅ Use Case Tests
│   └── TAMP.IntegrationTests/    ✅ Integration Tests
│
└── docs/
    ├── wiki/                     📚 Documentação Wiki
    └── diagrams/                 📊 Diagramas Mermaid
```

---

## 🚀 Quick Start

### Pré-requisitos

- .NET 8 SDK
- SQL Server (LocalDB ou SQL Server)
- Visual Studio 2022 ou VS Code
- Node.js (se for desenvolver UI separada)

### Instalação Playwright

Após restaurar os pacotes, instale os browsers do Playwright:

```bash
cd src/TAMP.Infrastructure
pwsh bin/Debug/net8.0/playwright.ps1 install
```

### Configuração do Banco de Dados

1. Atualize a connection string em `src/TAMP.WebApi/appsettings.json`.
2. Execute as migrations:

```bash
cd src/TAMP.WebApi
dotnet ef database update --project ../TAMP.Infrastructure/TAMP.Infrastructure.csproj
```

### Executar a API

```bash
cd src/TAMP.WebApi
dotnet run
```

A API estará disponível em:

- HTTP: [http://localhost:5000](http://localhost:5000)
- HTTPS: [https://localhost:5001](https://localhost:5001)
- Swagger: [https://localhost:5001/swagger](https://localhost:5001/swagger)

---

## 🧪 Testes

### Executar todos os testes

```bash
dotnet test
```

### Executar apenas testes unitários (Domain)

```bash
dotnet test tests/TAMP.Domain.Tests
```

### Executar com cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

---

## 📐 Princípios Arquiteturais

### SOLID

- **S** - Single Responsibility: Cada classe tem uma única responsabilidade
- **O** - Open/Closed: Extensível via Ports/Adapters
- **L** - Liskov Substitution: Implementações de Ports intercambiáveis
- **I** - Interface Segregation: Ports específicos e focados
- **D** - Dependency Inversion: Domain não depende de Infrastructure

### Clean Code

- Nomes descritivos e auto-explicativos
- Métodos pequenos e focados
- XML comments para documentação
- Validação de regras de negócio no Domain

### DDD (Domain-Driven Design)

- **Entities**: TestCase, TestStep, Element
- **Value Objects**: ExecutionMode, SelectorStrategy
- **Aggregates**: TestCase é Aggregate Root
- **Domain Services**: SelectorResolver, TestStepInterpreter
- **Domain Events**: TestExecutionStarted, StepCompleted

---

## 🔌 Ports & Adapters

### Primary Ports (INPUT)

Como o mundo externo interage com a aplicação:

- `ICreateTestCaseUseCase`
- `IExecuteTestUseCase`
- `IManagePageObjectsUseCase`

### Secondary Ports (OUTPUT)

O que a aplicação precisa do mundo externo:

- `ITestRepository` → Implementado por `TestRepository` (EF Core)
- `ITestExecutor` → Implementado por `PlaywrightTestExecutor` e `ApiTestExecutor`
- `IEvidenceCollector` → Implementado por `ScreenshotCollector`
- `INotificationService` → Implementado por `SignalRNotifier`

### Substituibilidade

Trocar adapters sem modificar Domain:

```csharp
// Trocar Playwright por Selenium:
// 1. Criar SeleniumTestExecutor : ITestExecutor
// 2. Registrar no DI
// 3. Domain e Application NÃO MUDAM!
```

---

## 🗄️ Migrations (Entity Framework Core)

### Criar nova migration

```bash
cd src/TAMP.WebApi
dotnet ef migrations add MigrationName --project ../TAMP.Infrastructure/TAMP.Infrastructure.csproj
```

### Aplicar migrations

```bash
dotnet ef database update --project ../TAMP.Infrastructure/TAMP.Infrastructure.csproj
```

### Reverter migration

```bash
dotnet ef database update PreviousMigrationName --project ../TAMP.Infrastructure/TAMP.Infrastructure.csproj
```

---

## 📚 Documentação

- [Home da documentação](docs/Home.md)
- [Status do projeto](docs/Status-Projeto.md)
- [Histórico de Execuções](docs/features/Historico-Execucoes.md)
- [API Testing Roadmap](docs/features/API-Testing-Roadmap.md)

---

## 🛠️ Desenvolvimento

### Convenções de Código

- **Namespaces**: `TAMP.{Layer}.{Feature}`
- **Classes**: PascalCase
- **Métodos**: PascalCase
- **Variáveis**: camelCase
- **Private fields**: _camelCase

### Git Workflow

```bash
# Feature branch
git checkout -b feature/add-composite-actions

# Commits semânticos
git commit -m "feat: add composite action entity"
git commit -m "fix: resolve selector fallback bug"
git commit -m "docs: update architecture diagrams"

# Pull request
git push origin feature/add-composite-actions
```

---

## 📦 NuGet Packages Utilizados

### Domain

- (Nenhum - sem dependências!)

### Application

- FluentValidation
- MediatR

### Infrastructure

- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.Playwright
- Hangfire
- CsvHelper

### WebApi

- Swashbuckle.AspNetCore (Swagger)
- Serilog.AspNetCore
- Microsoft.AspNetCore.SignalR

---

## 🎯 Roadmap

### Fase 1: Foundation (Concluída)

- [x] Estrutura do projeto
- [x] Domain Layer (Entities, VOs)
- [x] Application Layer (Use Cases, Ports)
- [x] Infrastructure (Repositories, EF Core)
- [x] WebApi básica

### Fase 2: Core Features (Concluída)

- [x] Page Object Designer
- [x] Test Case Builder
- [x] Playwright Executor
- [x] Evidence Collection

### Fase 3: Advanced Features (Concluída)

- [x] Dashboard
- [x] Cenários de Teste
- [x] API Testing
- [x] Histórico Avançado

### Fase 4: Production Ready (Em andamento)

- [ ] Authentication/Authorization
- [ ] CI/CD Integration
- [ ] Performance Optimization
- [ ] Monitoring/Logging

---

## 👥 Equipe

- **Desenvolvedor Lead**: [Nome]
- **QA Lead**: [Nome]
- **Product Owner**: [Nome]

---

## 📄 Licença

[Definir licença]

---

**TAMP** - *Test Automation Management Platform*  
Powered by Arquitetura Hexagonal | Clean Architecture | SOLID | DDD
