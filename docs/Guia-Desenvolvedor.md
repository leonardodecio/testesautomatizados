# 🛠️ Guia do Desenvolvedor - TAMP

## 🎯 Visão Geral

Este guia é para desenvolvedores que vão contribuir, estender ou manter o TAMP.

## 📋 Pré-requisitos

### Ferramentas Necessárias
- .NET 8 SDK
- Node.js 18+
- SQL Server Express (ou superior)
- Visual Studio Code ou Visual Studio 2022
- Git

### Conhecimentos Recomendados
- C# e .NET Core
- Entity Framework Core
- React e TypeScript
- Playwright
- Arquitetura Hexagonal

---

## 🏗️ Arquitetura

### Visão Geral

TAMP utiliza **Arquitetura Hexagonal** (Ports & Adapters):

```
┌─────────────────────────────────────────┐
│           PRESENTATION               │
│  (WebAPI + React Frontend)           │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│         APPLICATION LAYER            │
│   (Use Cases + DTOs + Ports)         │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│          DOMAIN LAYER                │
│  (Entities + Value Objects + Rules) │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│      INFRASTRUCTURE LAYER            │
│  (EF Core + Playwright + SQL)        │
└─────────────────────────────────────┘
```

### Camadas

#### 1. Domain Layer (`TAMP.Domain`)
- **Responsabilidade:** Lógica de negócio pura
- **Dependências:** NENHUMA
- **Componentes:**
  - Entities: `TestCase`, `PageObject`, `Element`, `TestScenario`
  - Enums: `TestStatus`, `ElementType`, `BrowserType`
  - Value Objects (se houver)

#### 2. Application Layer (`TAMP.Application`)
- **Responsabilidade:** Orquestração de casos de uso
- **Dependências:** Domain apenas
- **Componentes:**
  - Use Cases: `ExecuteTestCaseUseCase`, `CreateTestCaseUseCase`
  - Interfaces (Ports): `ITestCaseRepository`, `IPlaywrightRunner`
  - DTOs: Request/Response models

#### 3. Infrastructure Layer (`TAMP.Infrastructure`)
- **Responsabilidade:** Implementações concretas
- **Dependências:** Domain + Application
- **Componentes:**
  - Repositories: `TestCaseRepository`, `PageObjectRepository`
  - DbContext: `TampDbContext`
  - Playwright Runner: `PlaywrightTestRunner`
  - Configurations: EF Core entity configurations

#### 4. Presentation Layer (`TAMP.WebApi` + `frontend`)
- **Responsabilidade:** Interface com usuário
- **Dependências:** Application
- **Componentes:**
  - Controllers: REST API endpoints
  - React Components: UI visual

---

## 🚀 Setup do Ambiente

### 1. Clonar Repositório

```bash
git clone <repository-url>
cd TestesAutomatizados
```

### 2. Configurar Backend

#### Restaurar Dependências
```bash
cd src/TAMP.WebApi
dotnet restore
```

#### Configurar Connection String

Edite `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TAMP;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

#### Aplicar Migrations
```bash
dotnet ef database update --project ../TAMP.Infrastructure
```

#### Executar API
```bash
dotnet run
```

API estará em `http://localhost:5000`

### 3. Configurar Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend estará em `http://localhost:5173`

---

## 📂 Estrutura de Pastas

```
TestesAutomatizados/
├── src/
│   ├── TAMP.Domain/              # Entidades e lógica de negócio
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── ValueObjects/
│   ├── TAMP.Application/         # Casos de uso
│   │   ├── UseCases/
│   │   ├── Interfaces/
│   │   └── DTOs/
│   ├── TAMP.Infrastructure/      # Implementações
│   │   ├── Repositories/
│   │   ├── Data/
│   │   ├── Persistence/
│   │   └── Playwright/
│   └── TAMP.WebApi/              # API REST
│       └── Controllers/
├── frontend/                      # React + TypeScript
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── services/
│   │   └── types/
│   └── public/
├── docs/                          # Documentação
└── tools/                         # Ferramentas auxiliares
```

---

## 🔨 Desenvolvimento

### Adicionar Nova Entidade

1. **Domain Layer**
```csharp
// TAMP.Domain/Entities/MinhaEntidade.cs
public class MinhaEntidade
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    
    public MinhaEntidade(string nome)
    {
        Nome = nome;
    }
}
```

2. **Configuration**
```csharp
// TAMP.Infrastructure/Data/Configurations/MinhaEntidadeConfiguration.cs
public class MinhaEntidadeConfiguration : IEntityTypeConfiguration<MinhaEntidade>
{
    public void Configure(EntityTypeBuilder<MinhaEntidade> builder)
    {
        builder.ToTable("MinhasEntidades");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Nome).IsRequired().HasMaxLength(200);
    }
}
```

3. **DbContext**
```csharp
// TAMP.Infrastructure/Persistence/TampDbContext.cs
public DbSet<MinhaEntidade> MinhasEntidades { get; set; }
```

4. **Migration**
```bash
dotnet ef migrations add AddMinhaEntidade --project src/TAMP.Infrastructure
dotnet ef database update --project src/TAMP.Infrastructure
```

### Adicionar Novo Use Case

```csharp
// TAMP.Application/UseCases/MeuUseCase.cs
public class MeuUseCase
{
    private readonly IRepository _repository;
    
    public MeuUseCase(IRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<Result> ExecuteAsync(Request request)
    {
        // Lógica do caso de uso
    }
}
```

### Adicionar Novo Endpoint

```csharp
// TAMP.WebApi/Controllers/MeuController.cs
[ApiController]
[Route("api/[controller]")]
public class MeuController : ControllerBase
{
    private readonly MeuUseCase _useCase;
    
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Request request)
    {
        var result = await _useCase.ExecuteAsync(request);
        return Ok(result);
    }
}
```

### Adicionar Componente React

```tsx
// frontend/src/components/MeuComponente.tsx
export default function MeuComponente() {
  return (
    <div>
      {/* Conteúdo */}
    </div>
  )
}
```

---

## 🧪 Testes

### Backend

```bash
# Unit Tests
dotnet test src/TAMP.Tests

# Integration Tests
dotnet test src/TAMP.IntegrationTests
```

### Frontend

```bash
cd frontend
npm run test
```

---

## 📝 Convenções de Código

### C#
- **Nomenclatura:** PascalCase para classes, camelCase para variáveis
- **Async:** Sempre usar `async/await` para operações I/O
- **Null Safety:** Usar nullable reference types
- **SOLID:** Seguir princípios SOLID

### TypeScript/React
- **Nomenclatura:** PascalCase para componentes, camelCase para funções
- **Hooks:** Sempre começar com `use`
- **Props:** Interface para definir tipos
- **Estado:** Preferir `useState` e `useQuery`

---

## 🔄 Git Workflow

### Branches
- `main` - Produção
- `develop` - Desenvolvimento
- `feature/nome-feature` - Novas funcionalidades
- `fix/nome-bug` - Correções

### Commits
```
feat: adiciona nova funcionalidade
fix: corrige bug em X
refactor: refatora componente Y
docs: atualiza documentação
```

---

## 📦 Deployment

### Build de Produção

#### Backend
```bash
dotnet publish -c Release -o ./publish
```

#### Frontend
```bash
cd frontend
npm run build
```

### Docker (Futuro)
```bash
docker-compose up -d
```

---

## 🐛 Debugging

### Backend (VS Code)
1. Configurar `.vscode/launch.json`
2. F5 para debug
3. Breakpoints funcionam normalmente

### Frontend
1. Chrome DevTools
2. React DevTools Extension
3. Console logs

---

## 📚 Recursos Adicionais

- [Arquitetura Detalhada](architecture/Arquitetura.md)
- [API Reference](api/API-Reference.md)
- [Modelo de Domínio](architecture/Modelo-Dominio.md)
- [Troubleshooting](Troubleshooting.md)

---

## 🤝 Contribuindo

1. Fork o projeto
2. Crie uma branch (`git checkout -b feature/minha-feature`)
3. Commit suas mudanças (`git commit -m 'feat: adiciona feature'`)
4. Push para a branch (`git push origin feature/minha-feature`)
5. Abra um Pull Request

---

**Próximos passos:** [Arquitetura](architecture/Arquitetura.md) | [Voltar ao Início](Home.md)
