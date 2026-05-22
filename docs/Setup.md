# ⚙️ Setup e Instalação - TAMP

## 📋 Requisitos do Sistema

### Hardware Mínimo
- **CPU:** 4 cores
- **RAM:** 8 GB
- **Disco:** 10 GB livres

### Software Necessário

#### Essenciais
- **Windows:** 10/11 ou Windows Server 2019+
- **.NET SDK:** 8.0 ou superior
- **Node.js:** 18.x ou superior
- **SQL Server:** Express 2019+ ou Developer Edition

#### Ferramentas de Desenvolvimento
- **Visual Studio Code** (recomendado) ou **Visual Studio 2022**
- **Git:** Para controle de versão
- **Postman/Insomnia:** Para testar API (opcional)

---

## 🚀 Instalação Passo a Passo

### 1. Instalar .NET SDK

1. Baixe do site oficial: https://dotnet.microsoft.com/download
2. Execute o instalador
3. Verifique a instalação:
```bash
dotnet --version
# Deve exibir 8.0.x
```

### 2. Instalar Node.js

1. Baixe do site oficial: https://nodejs.org
2. Execute o instalador (escolha versão LTS)
3. Verifique a instalação:
```bash
node --version
# Deve exibir v18.x ou superior

npm --version
# Deve exibir 9.x ou superior
```

### 3. Instalar SQL Server Express

1. Baixe: https://www.microsoft.com/sql-server/sql-server-downloads
2. Execute o instalador
3. Escolha "Instalação Básica"
4. Anote o nome da instância (ex: `localhost\SQLEXPRESS`)

#### SQL Server Management Studio (Opcional)
1. Baixe SSMS: https://docs.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms
2. Execute o instalador
3. Conecte usando o nome da instância

### 4. Instalar Git

1. Baixe: https://git-scm.com/download/win
2. Execute o instalador (opções padrão)
3. Verifique:
```bash
git --version
```

### 5. Instalar Visual Studio Code

1. Baixe: https://code.visualstudio.com
2. Execute o instalador
3. Instale extensões recomendadas:
   - C# for Visual Studio Code
   - ESLint
   - Prettier
   - REST Client

---

## 📥 Baixar o Projeto

### Via Git Clone

```bash
# Navegue até a pasta desejada
cd C:\TFS

# Clone o repositório
git clone <repository-url> TestesAutomatizados

# Entre na pasta
cd TestesAutomatizados
```

### Estrutura de Pastas
```
TestesAutomatizados/
├── src/                    # Código-fonte backend
│   ├── TAMP.Domain/
│   ├── TAMP.Application/
│   ├── TAMP.Infrastructure/
│   └── TAMP.WebApi/
├── frontend/               # Código-fonte frontend
├── docs/                   # Documentação
└── tools/                  # Ferramentas auxiliares
```

---

## 🔧 Configuração do Backend

### 1. Restaurar Pacotes NuGet

```bash
cd src\TAMP.WebApi
dotnet restore
```

### 2. Configurar Connection String

Edite o arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TAMP;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**⚠️ Importante:** Ajuste o `Server` conforme sua instalação do SQL Server.

### 3. Criar Banco de Dados

#### Opção A: Via EF Core Migrations (Recomendado)

```bash
# Instalar ferramenta EF (se necessário)
dotnet tool install --global dotnet-ef

# Aplicar migrations
dotnet ef database update --project ..\TAMP.Infrastructure
```

#### Opção B: Via Script SQL Manual

Execute o script em `tools/CreateDatabase.sql` usando SSMS.

### 4. Verificar Instalação

```bash
dotnet build
```

Deve compilar sem erros.

---

## 🎨 Configuração do Frontend

### 1. Navegar para Pasta

```bash
cd ..\..\frontend
```

### 2. Instalar Dependências

```bash
npm install
```

Isso baixará todas as dependências do `package.json`.

### 3. Configurar Variáveis de Ambiente (Opcional)

Crie arquivo `.env.local`:

```env
VITE_API_URL=http://localhost:5000
```

### 4. Verificar Instalação

```bash
npm run build
```

Deve buildar sem erros.

---

## ▶️ Executar a Aplicação

### Desenvolvimento (Recomendado)

#### Terminal 1 - Backend
```bash
cd src\TAMP.WebApi
dotnet run
```

API estará disponível em: `http://localhost:5000`

#### Terminal 2 - Frontend
```bash
cd frontend
npm run dev
```

Frontend estará disponível em: `http://localhost:5173`

### Produção

#### Build do Backend
```bash
cd src\TAMP.WebApi
dotnet publish -c Release -o ..\..\publish\backend
```

#### Build do Frontend
```bash
cd frontend
npm run build
# Arquivos em: dist/
```

---

## 🧪 Validar Instalação

### 1. Testar API

Abra navegador em: `http://localhost:5000/api/testcases`

Deve retornar JSON (array vazio ou com dados).

### 2. Testar Frontend

Abra navegador em: `http://localhost:5173`

Deve exibir a interface do TAMP.

### 3. Testar Integração

1. Crie um Page Object
2. Crie um Test Case
3. Execute o teste
4. Veja as evidências

---

## 🐛 Solução de Problemas Comuns

### Erro: "Unable to connect to database"

**Causa:** Connection string incorreta

**Solução:**
1. Verifique o nome da instância SQL Server
2. Teste conexão via SSMS
3. Ajuste `appsettings.json`

### Erro: "Port 5000 already in use"

**Causa:** Porta ocupada

**Solução:**
```bash
# Windows - Matar processo na porta 5000
netstat -ano | findstr :5000
taskkill /PID <PID> /F
```

Ou edite `launchSettings.json` para usar outra porta.

### Erro: "npm ERR! code ELIFECYCLE"

**Causa:** Dependências não instaladas ou cache corrompido

**Solução:**
```bash
# Limpar cache
npm cache clean --force

# Deletar node_modules
rm -rf node_modules

# Reinstalar
npm install
```

### Erro: "Migrations not applied"

**Causa:** Banco não atualizado

**Solução:**
```bash
cd src\TAMP.Infrastructure
dotnet ef database update
```

---

## 🔒 Configurações de Segurança

### Para Desenvolvimento
- CORS habilitado para `localhost:5173`
- Authentication desabilitada (MVP)
- HTTPS opcional

### Para Produção (Futuro)
- [ ] Configurar HTTPS
- [ ] Implementar autenticação
- [ ] Restringir CORS
- [ ] Configurar firewall

---

## 📊 Seed de Dados Inicial (Opcional)

Para popular banco com dados de exemplo:

```bash
cd tools
dotnet run --project ApplyMigrationsTool
```

Ou execute script `tools/SeedData.sql`.

---

## 🔄 Atualização

### Atualizar Backend
```bash
cd src\TAMP.WebApi
git pull
dotnet restore
dotnet ef database update --project ..\TAMP.Infrastructure
dotnet build
```

### Atualizar Frontend
```bash
cd frontend
git pull
npm install
npm run build
```

---

## 📞 Suporte

Problemas não resolvidos? Consulte:
- [Troubleshooting](Troubleshooting.md)
- [Guia do Desenvolvedor](Guia-Desenvolvedor.md)
- Entre em contato com a equipe

---

**Próximos passos:** [Guia do Usuário](Guia-Usuario.md) | [Voltar ao Início](Home.md)
