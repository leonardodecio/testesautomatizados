# 📊 Modelo de Domínio - TAMP

## 🎯 Visão Geral

Este documento detalha as entidades de domínio, seus relacionamentos e regras de negócio.

---

## 📦 Entidades Principais

### 1. TestCase (Caso de Teste)

**Propósito:** Representa um caso de teste automatizado.

**Propriedades:**
- `Id` (int) - Identificador único
- `Name` (string) - Nome do caso de teste
- `Description` (string) - Descrição detalhada
- `CreatedAt` (DateTime) - Data de criação
- `UpdatedAt` (DateTime?) - Data da última atualização
- `Steps` (List\<TestStep\>) - Lista de passos

**Regras de Negócio:**
- Nome é obrigatório (max 200 chars)
- Deve ter pelo menos 1 step
- Steps são ordenados sequencialmente

**Relacionamentos:**
- 1:N com `TestStep`
- 1:N com `Execution`
- N:N com `TestScenario` (via `TestScenarioTestCase`)

---

### 2. TestStep (Passo do Teste)

**Propósito:** Representa uma ação dentro de um caso de teste.

**Propriedades:**
- `Id` (int) - Identificador único
- `TestCaseId` (int) - FK para TestCase
- `Order` (int) - Ordem de execução (1, 2, 3...)
- `ActionType` (ActionType) - Tipo de ação
- `PageObjectId` (int?) - FK para PageObject (opcional)
- `ElementId` (int?) - FK para Element (opcional)
- `Parameters` (string) - JSON com parâmetros da ação
- `Description` (string?) - Descrição opcional

**Tipos de Ação (ActionType):**
- `Navigate` - Navegar para URL
- `Click` - Clicar em elemento
- `Fill` - Preencher campo de texto
- `Verify` - Verificar texto/visibilidade
- `Wait` - Aguardar tempo ou condição

**Exemplo de Parameters:**
```json
{
  "url": "https://example.com",
  "timeout": 5000
}
```

**Regras de Negócio:**
- Order deve ser sequencial e sem gaps
- Navigate não precisa de Element
- Click, Fill, Verify precisam de Element
- Parameters devem ser JSON válido

---

### 3. PageObject (Objeto de Página)

**Propósito:** Representa uma página web com seus elementos.

**Propriedades:**
- `Id` (int) - Identificador único
- `Name` (string) - Nome da página
- `Url` (string) - URL da página
- `Description` (string?) - Descrição
- `CreatedAt` (DateTime) - Data de criação
- `UpdatedAt` (DateTime?) - Última atualização
- `Elements` (List\<Element\>) - Lista de elementos

**Regras de Negócio:**
- Nome único no sistema
- URL deve ser válida
- Pode ter 0 ou mais elementos

**Relacionamentos:**
- 1:N com `Element`
- Usado por `TestStep`

---

### 4. Element (Elemento da Página)

**Propósito:** Representa um elemento interativo (botão, campo, link, etc.).

**Propriedades:**
- `Id` (int) - Identificador único
- `PageObjectId` (int) - FK para PageObject
- `Name` (string) - Nome do elemento
- `ElementType` (ElementType) - Tipo do elemento
- `IdSelector` (string?) - Seletor por ID (#id)
- `CssSelector` (string?) - Seletor CSS
- `XPathSelector` (string?) - Seletor XPath
- `Description` (string?) - Descrição

**Tipos de Elemento (ElementType):**
- `Input` - Campo de entrada
- `Button` - Botão
- `Link` - Link/âncora
- `Text` - Texto estático
- `Checkbox` - Checkbox
- `Radio` - Radio button
- `Select` - Dropdown/select
- `Other` - Outros

**Regras de Negócio:**
- Pelo menos 1 seletor deve estar presente
- Seletores são tentados na ordem: ID → CSS → XPath
- Nome único dentro do PageObject

**Relacionamentos:**
- N:1 com `PageObject`
- Usado por `TestStep`

---

### 5. TestScenario (Cenário de Teste)

**Propósito:** Agrupa múltiplos casos de teste para execução em massa.

**Propriedades:**
- `Id` (int) - Identificador único
- `Name` (string) - Nome do cenário
- `Description` (string?) - Descrição
- `CreatedAt` (DateTime) - Data de criação
- `UpdatedAt` (DateTime?) - Última atualização
- `TestCases` (List\<TestScenarioTestCase\>) - Casos vinculados

**Regras de Negócio:**
- Nome é obrigatório
- Pode ter 0 ou mais test cases
- Test cases são executados na ordem definida

**Relacionamentos:**
- N:N com `TestCase` (via `TestScenarioTestCase`)
- 1:N com `TestScenarioExecution`

---

### 6. TestScenarioTestCase (Tabela de Junção)

**Propósito:** Relacionamento N:N entre TestScenario e TestCase com ordem.

**Propriedades:**
- `Id` (int) - Identificador único
- `TestScenarioId` (int) - FK para TestScenario
- `TestCaseId` (int) - FK para TestCase
- `ExecutionOrder` (int) - Ordem de execução (1, 2, 3...)

**Regras de Negócio:**
- ExecutionOrder deve ser sequencial dentro do cenário
- Mesmo TestCase pode estar em múltiplos cenários
- Mesmo TestCase não pode aparecer 2x no mesmo cenário

---

### 7. Execution (Execução de Caso Individual)

**Propósito:** Registro de uma execução de TestCase.

**Propriedades:**
- `Id` (int) - Identificador único
- `TestCaseId` (int) - FK para TestCase
- `Status` (TestStatus) - Status da execução
- `StartedAt` (DateTime) - Início
- `FinishedAt` (DateTime?) - Fim
- `ErrorMessage` (string?) - Mensagem de erro se falhou
- `Evidences` (List\<Evidence\>) - Evidências geradas

**Status (TestStatus):**
- `Pending = 1` - Pendente
- `Running = 2` - Em execução
- `Success = 3` - Sucesso
- `Failed = 4` - Falha

**Regras de Negócio:**
- FinishedAt só preenchido quando terminar
- ErrorMessage só quando Status = Failed
- Evidências capturadas em headed mode

**Relacionamentos:**
- N:1 com `TestCase`
- 1:N com `Evidence`

---

### 8. TestScenarioExecution (Execução de Cenário)

**Propósito:** Registro de uma execução completa de TestScenario.

**Propriedades:**
- `Id` (int) - Identificador único
- `TestScenarioId` (int) - FK para TestScenario
- `Status` (TestStatus) - Status geral
- `StartedAt` (DateTime) - Início
- `FinishedAt` (DateTime?) - Fim
- `ErrorMessage` (string?) - Mensagem de erro
- `ExecutedTestCaseIds` (string) - JSON array de IDs executados

**ExecutedTestCaseIds:**
```json
[1, 5, 12, 8]
```

**Regras de Negócio:**
- Status = Failed se qualquer test case falhar (se configurado stopOnFirstError)
- ExecutedTestCaseIds rastreia quais foram executados
- Browser context compartilhado entre test cases

**Relacionamentos:**
- N:1 com `TestScenario`

---

### 9. Evidence (Evidência)

**Propósito:** Screenshot ou log de execução.

**Propriedades:**
- `Id` (int) - Identificador único
- `ExecutionId` (int) - FK para Execution
- `StepOrder` (int) - Número do step (1, 2, 3...)
- `Screenshot` (byte[]) - Imagem em formato PNG
- `CapturedAt` (DateTime) - Quando foi capturada
- `Description` (string?) - Descrição

**Regras de Negócio:**
- 1 evidência por step
- Screenshot pode ser NULL em headless mode
- Stored como VARBINARY no SQL Server

**Relacionamentos:**
- N:1 com `Execution`

---

## 🔗 Diagrama de Relacionamentos

```
┌─────────────┐
│  TestCase   │
└──────┬──────┘
       │ 1:N
       ▼
┌─────────────┐       N:1      ┌──────────────┐
│  TestStep   │────────────────►│ PageObject   │
└─────────────┘                 └──────┬───────┘
       │ N:1                           │ 1:N
       │                               ▼
       │                        ┌──────────────┐
       │                        │   Element    │
       │                        └──────────────┘
       │
       │ 1:N
       ▼
┌─────────────┐       1:N      ┌──────────────┐
│  Execution  │────────────────►│  Evidence    │
└─────────────┘                 └──────────────┘


┌─────────────────┐       N:N       ┌─────────────┐
│  TestScenario   │◄────────────────►│  TestCase   │
└────────┬────────┘   (via join)     └─────────────┘
         │ 1:N
         ▼
┌──────────────────────────┐
│ TestScenarioExecution    │
└──────────────────────────┘
```

---

## 📐 Regras de Negócio Globais

### Ordenação

- TestSteps sempre ordenados por `Order` ASC
- TestScenarioTestCases ordenados por `ExecutionOrder` ASC
- Executions ordenadas por `StartedAt` DESC

### Validações

- Nomes devem ser únicos dentro do escopo (ex: Element dentro de PageObject)
- URLs devem ser válidas (formato http/https)
- JSON fields devem ser válidos
- Datas: CreatedAt <= UpdatedAt

### Cascata

- Deletar TestCase → deleta TestSteps e Executions (CASCADE)
- Deletar PageObject → deleta Elements (CASCADE)
- Deletar TestScenario → deleta TestScenarioTestCases (CASCADE)
- Deletar Execution → deleta Evidences (CASCADE)

---

## 🔄 Ciclo de Vida

### TestCase Lifecycle

```
[Created] → [Updated]* → [Executed] → [Archived] (futuro)
```

### Execution Lifecycle

```
[Pending] → [Running] → [Success/Failed]
```

### TestScenario Lifecycle

```
[Created] → [Updated]* → [Executed] → [Monitored] (futuro)
```

---

## 🎯 Exemplo Completo

### Cenário: Login com Sucesso

**PageObject: Página de Login**
- Name: "Login Page"
- URL: "https://app.example.com/login"
- Elements:
  - Email Input (id: `#email`, css: `.login-form input[name='email']`)
  - Password Input (id: `#password`)
  - Login Button (id: `#btnLogin`)

**TestCase: Login com Credenciais Válidas**
- Name: "Login Successful"
- Description: "Testa login com usuário válido"
- Steps:
  1. Navigate → Login Page URL
  2. Fill → Email Input → "user@example.com"
  3. Fill → Password Input → "senha123"
  4. Click → Login Button
  5. Verify → "Bem-vindo" (texto presente)

**Execution:**
- Status: Success
- StartedAt: 2026-05-20 10:00:00
- FinishedAt: 2026-05-20 10:00:15
- Evidences: 5 screenshots (1 por step)

---

## 🚀 Entidades Futuras

### Fase 3: Test Data Manager

**TestDataSet**
- Id, Name, Description
- Fields (JSON schema)
- Rows (JSON data)

**TestCaseDataSet** (N:N)
- Linking test cases to datasets

### Fase 4: Composite Actions

**CompositeAction**
- Reusable action sequences
- Parameters
- Used by TestSteps

### Fase 5: Scheduling

**ScheduledExecution**
- Cron expression
- Notification settings
- History

---

**Próximos passos:** [Arquitetura](Arquitetura.md) | [Voltar ao Início](../Home.md)
