# TAMP - Quick Start Guide

## 🚀 Primeiros Passos

### 1. Clonar e Restaurar Pacotes

```bash
git clone <repository-url>
cd TestesAutomatizados
dotnet restore
```

### 2. Configurar Banco de Dados

Edite `src/TAMP.WebApi/appsettings.json` com sua connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TAMP;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Criar Banco de Dados

```bash
cd src/TAMP.WebApi
dotnet ef database update --project ../TAMP.Infrastructure/TAMP.Infrastructure.csproj
```

### 4. Instalar Playwright Browsers

```bash
cd ../TAMP.Infrastructure
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

### 5. Executar a API

```bash
cd ../TAMP.WebApi
dotnet run
```

Acesse: https://localhost:5001/swagger

### 6. Executar Testes

```bash
cd ../..
dotnet test
```

## 📁 Estrutura Criada

```
✅ TAMP.sln
✅ src/TAMP.Domain/ (Core - sem dependências)
✅ src/TAMP.Application/ (Ports & Use Cases)
✅ src/TAMP.Infrastructure/ (Adapters)
✅ src/TAMP.WebApi/ (HTTP Adapter)
✅ tests/TAMP.Domain.Tests/ (Unit Tests)
✅ README.md (Documentação completa)
```

## 🎯 Próximos Passos

1. Implementar Port Interfaces em `TAMP.Application/Ports/`
2. Implementar Use Cases em `TAMP.Application/UseCases/`
3. Implementar Repositories em `TAMP.Infrastructure/Persistence/`
4. Implementar PlaywrightExecutor em `TAMP.Infrastructure/Automation/`
5. Criar Controllers em `TAMP.WebApi/Controllers/`

Consulte [README.md](README.md) para documentação completa!
