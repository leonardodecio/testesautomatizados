# 🔧 Troubleshooting - TAMP

## 🎯 Problemas Comuns e Soluções

---

## 🗄️ Problemas de Banco de Dados

### Erro: "Cannot open database TAMP"

**Sintomas:**
```
Cannot open database "TAMP" requested by the login. The login failed.
```

**Causas Possíveis:**
1. Banco de dados não criado
2. Connection string incorreta
3. Permissões inadequadas

**Soluções:**

#### Verificar se banco existe
```sql
-- Execute no SSMS
SELECT name FROM sys.databases WHERE name = 'TAMP'
```

#### Criar banco se não existir
```bash
cd src\TAMP.Infrastructure
dotnet ef database update
```

#### Verificar connection string
```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TAMP;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

---

### Erro: "Column 'X' is invalid"

**Sintomas:**
```
Invalid column name 'ExecutedTestCaseIds'
```

**Causa:** Migrations não aplicadas ou schema desatualizado

**Solução:**
```bash
# Ver migrations pendentes
dotnet ef migrations list --project src\TAMP.Infrastructure

# Aplicar todas migrations
dotnet ef database update --project src\TAMP.Infrastructure

# Se necessário, recriar banco
dotnet ef database drop --project src\TAMP.Infrastructure
dotnet ef database update --project src\TAMP.Infrastructure
```

---

### Erro: "Type conversion failed"

**Sintomas:**
```
Falha ao converter o nvarchar valor 'Running' para o tipo de dados int
```

**Causa:** Schema do banco não corresponde ao modelo de código

**Solução:**
1. Verificar migrations aplicadas
2. Regenerar migration se necessário:
```bash
dotnet ef migrations add FixColumnTypes --project src\TAMP.Infrastructure
dotnet ef database update --project src\TAMP.Infrastructure
```

---

## 🌐 Problemas de API

### Erro: "Port 5000 already in use"

**Sintomas:**
```
Failed to bind to address http://127.0.0.1:5000: address already in use
```

**Solução:**

#### Opção 1: Matar processo
```bash
# Windows
netstat -ano | findstr :5000
taskkill /PID <PID> /F
```

#### Opção 2: Mudar porta
```json
// launchSettings.json
"applicationUrl": "http://localhost:5001"
```

---

### Erro: "CORS policy blocked"

**Sintomas:**
```
Access to fetch at 'http://localhost:5000' has been blocked by CORS policy
```

**Causa:** Frontend em porta diferente da configurada

**Solução:**

Verifique `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

Certifique-se que a porta do frontend está correta.

---

### Erro: "Entity Framework not responding"

**Sintomas:** Queries extremamente lentas

**Soluções:**

1. **Verificar indexes:**
```sql
-- Verificar missing indexes
SELECT * FROM sys.dm_db_missing_index_details
```

2. **Enable logging:**
```json
// appsettings.json
"Logging": {
  "LogLevel": {
    "Microsoft.EntityFrameworkCore.Database.Command": "Information"
  }
}
```

3. **Analisar query gerada no console**

---

## ⚛️ Problemas de Frontend

### Erro: "npm ERR! code ELIFECYCLE"

**Sintomas:** Erro ao executar `npm install` ou `npm run dev`

**Soluções:**

```bash
# Limpar cache
npm cache clean --force

# Deletar node_modules e package-lock
rm -rf node_modules package-lock.json

# Reinstalar
npm install
```

---

### Erro: "Module not found"

**Sintomas:**
```
Module not found: Error: Can't resolve '@dnd-kit/core'
```

**Causa:** Dependência não instalada

**Solução:**
```bash
npm install @dnd-kit/core @dnd-kit/sortable @dnd-kit/utilities
```

---

### Página em branco após deploy

**Sintomas:** Página carrega mas não exibe conteúdo

**Causas e Soluções:**

#### 1. Base URL incorreta
```typescript
// vite.config.ts
export default defineConfig({
  base: '/', // ou '/tamp/' se em subpasta
})
```

#### 2. Verificar console do navegador
- Abra DevTools (F12)
- Veja erros no Console
- Verifique Network tab

#### 3. API URL incorreta
```typescript
// src/services/api.ts
const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000'
```

---

## 🎭 Problemas do Playwright

### Erro: "Browser not found"

**Sintomas:**
```
Executable doesn't exist at C:\Users\...\ms-playwright\chromium-...
```

**Causa:** Browsers do Playwright não instalados

**Solução:**
```bash
# No projeto .NET
pwsh bin/Debug/net8.0/playwright.ps1 install

# Ou via dotnet tool
dotnet tool install --global Microsoft.Playwright.CLI
playwright install
```

---

### Erro: "Timeout waiting for selector"

**Sintomas:**
```
Timeout 30000ms exceeded waiting for selector "#email"
```

**Causas Possíveis:**
1. Seletor incorreto
2. Elemento não existe na página
3. Página não carregou completamente
4. Elemento está em iframe

**Soluções:**

#### Verificar seletor
```javascript
// Abra DevTools e teste:
document.querySelector('#email')
```

#### Aumentar timeout (temporário)
```csharp
// No código do runner
await page.WaitForSelectorAsync("#email", new() { Timeout = 60000 });
```

#### Adicionar fallback selectors
- Use múltiplos seletores no elemento
- Sistema tenta ID → CSS → XPath automaticamente

---

### Erro: "Element is not visible"

**Sintomas:**
```
Element is not visible
```

**Causa:** Elemento está na DOM mas oculto (display:none, visibility:hidden)

**Soluções:**

1. **Wait for element to be visible:**
```csharp
await page.WaitForSelectorAsync("#btn", new() { State = WaitForSelectorState.Visible });
```

2. **Verificar se elemento está em tab/accordion fechado**
   - Adicionar step para abrir tab antes de clicar

---

## 🔄 Problemas de Execução

### Testes passam localmente mas falham em execução

**Causas Possíveis:**
1. Estado compartilhado entre testes
2. Dados variáveis (ex: timestamp)
3. Timeouts muito curtos

**Soluções:**

#### 1. Limpar estado antes de cada teste
```csharp
// Adicionar step de logout ou limpar cookies
await context.ClearCookiesAsync();
```

#### 2. Usar dados fixos
- Evite timestamps dinâmicos em assertions
- Use Test Data Manager (quando disponível)

#### 3. Aumentar timeouts para ambientes lentos

---

### Screenshots não são geradas

**Sintomas:** Execution completa mas sem evidências

**Soluções:**

#### Verificar modo de execução
- Screenshots só em **headed mode**
- Headless mode gera logs apenas

#### Verificar storage
```sql
-- Verificar evidências no banco
SELECT TOP 10 * FROM Evidences ORDER BY CapturedAt DESC
```

#### Verificar permissões de escrita no banco

---

## 🔐 Problemas de Autenticação (Futuro)

### Não implementado no MVP

Autenticação será implementada em fases futuras.

**Workaround atual:** Sistema sem autenticação

---

## 📊 Problemas de Performance

### Execuções muito lentas

**Sintomas:** Testes demoram muito para executar

**Soluções:**

#### 1. Usar headless mode
- Muito mais rápido
- Só usar headed quando precisa screenshots

#### 2. Otimizar seletores
- ID é mais rápido que CSS que é mais rápido que XPath
- Evite seletores muito complexos

#### 3. Reduzir timeouts desnecessários
- Remova steps de "Wait" se não necessários

#### 4. Paralelização (Futuro)
- Fase 5: Background Jobs com filas

---

## 🗂️ Problemas de Dados

### Test Data não carrega

**Funcionalidade ainda não implementada**

Test Data Manager está planejado para Fase 3.

**Workaround:** Hardcode valores nos steps por enquanto.

---

## 🌍 Problemas de Browser

### Browser não abre em headed mode

**Soluções:**

#### Verificar instalação Playwright
```bash
playwright install chromium
```

#### Tentar browser diferente
```csharp
// No runner, trocar de Chromium para Firefox
await playwright.Firefox.LaunchAsync(new() { Headless = false });
```

---

## 🔍 Debug Avançado

### Habilitar logs detalhados

#### Backend
```json
// appsettings.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

#### Frontend
```typescript
// console.log em pontos críticos
console.log('API Response:', response.data)
```

### Usar Playwright Inspector

```csharp
// Adicione no código de execução
Environment.SetEnvironmentVariable("PWDEBUG", "1");
```

---

## 📞 Quando Pedir Ajuda

Se nenhuma solução acima resolver:

1. ✅ **Colete informações:**
   - Mensagem de erro completa
   - Stack trace
   - Steps para reproduzir
   - Versões (.NET, Node, SQL Server)

2. 📋 **Documente:**
   - O que tentou fazer
   - O que esperava acontecer
   - O que aconteceu de fato
   - O que já tentou resolver

3. 📧 **Entre em contato:**
   - Equipe de desenvolvimento
   - Abra issue no repositório (se aplicável)

---

## 📚 Recursos Adicionais

- [Setup e Instalação](Setup.md)
- [Guia do Desenvolvedor](Guia-Desenvolvedor.md)
- [API Reference](api/API-Reference.md)

---

**Voltar ao:** [Início](Home.md)
