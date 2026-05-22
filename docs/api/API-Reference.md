# 📡 API Reference - TAMP

## 🎯 Visão Geral

API REST do TAMP usando .NET 8 WebAPI com retornos JSON.

**Base URL:** `http://localhost:5000/api`

---

## 📄 TestCases API

### GET /api/testcases

Retorna todos os casos de teste.

**Response 200:**
```json
[
  {
    "id": 1,
    "name": "Login Successful",
    "description": "Test successful login",
    "createdAt": "2026-05-20T10:00:00Z",
    "updatedAt": "2026-05-20T11:00:00Z"
  }
]
```

---

### GET /api/testcases/:id

Retorna um caso de teste específico com seus steps.

**Response 200:**
```json
{
  "id": 1,
  "name": "Login Successful",
  "description": "Test successful login",
  "createdAt": "2026-05-20T10:00:00Z",
  "updatedAt": "2026-05-20T11:00:00Z",
  "steps": [
    {
      "id": 1,
      "order": 1,
      "actionType": "Navigate",
      "pageObjectId": 1,
      "elementId": null,
      "parameters": "{\"url\":\"https://example.com/login\"}",
      "description": "Navigate to login page"
    }
  ]
}
```

---

### POST /api/testcases

Cria um novo caso de teste.

**Request Body:**
```json
{
  "name": "New Test Case",
  "description": "Description here"
}
```

**Response 201:**
```json
{
  "id": 5,
  "name": "New Test Case",
  "description": "Description here",
  "createdAt": "2026-05-20T12:00:00Z"
}
```

---

### PUT /api/testcases/:id

Atualiza um caso de teste existente.

**Request Body:**
```json
{
  "name": "Updated Test Case",
  "description": "New description"
}
```

**Response 200:** Empty

---

### DELETE /api/testcases/:id

Deleta um caso de teste.

**Response 204:** No Content

---

### POST /api/testcases/:id/execute

Executa um caso de teste.

**Response 200:**
```json
{
  "id": 10,
  "testCaseId": 1,
  "status": 3,
  "startedAt": "2026-05-20T12:00:00Z",
  "finishedAt": "2026-05-20T12:00:15Z",
  "errorMessage": null
}
```

---

## 📝 TestSteps API

### POST /api/testcases/:testCaseId/steps

Adiciona um step a um test case.

**Request Body:**
```json
{
  "actionType": "Click",
  "pageObjectId": 1,
  "elementId": 5,
  "parameters": "{}",
  "description": "Click login button"
}
```

**Response 201:**
```json
{
  "id": 15,
  "order": 3,
  "actionType": "Click",
  "pageObjectId": 1,
  "elementId": 5
}
```

---

### PUT /api/testcases/:testCaseId/steps/:id

Atualiza um step existente.

**Request Body:**
```json
{
  "actionType": "Fill",
  "elementId": 6,
  "parameters": "{\"value\":\"new@email.com\"}",
  "description": "Updated description"
}
```

**Response 200:** Empty

---

### DELETE /api/testcases/:testCaseId/steps/:id

Deleta um step.

**Response 204:** No Content

---

### POST /api/testcases/:testCaseId/steps/reorder

Reordena os steps de um test case.

**Request Body:**
```json
{
  "stepIds": [3, 1, 2, 5]
}
```

**Response 200:** Empty

---

## 📦 PageObjects API

### GET /api/pageobjects

Lista todos os page objects.

**Response 200:**
```json
[
  {
    "id": 1,
    "name": "Login Page",
    "url": "https://example.com/login",
    "description": "Login page",
    "createdAt": "2026-05-01T10:00:00Z"
  }
]
```

---

### GET /api/pageobjects/:id

Retorna um page object específico com elementos.

**Response 200:**
```json
{
  "id": 1,
  "name": "Login Page",
  "url": "https://example.com/login",
  "description": "Login page",
  "elements": [
    {
      "id": 1,
      "name": "Email Input",
      "elementType": "Input",
      "idSelector": "#email",
      "cssSelector": ".form input[name='email']",
      "xpathSelector": "//input[@id='email']"
    }
  ]
}
```

---

### POST /api/pageobjects

Cria um novo page object.

**Request Body:**
```json
{
  "name": "Dashboard Page",
  "url": "https://example.com/dashboard",
  "description": "Main dashboard"
}
```

**Response 201:**
```json
{
  "id": 5,
  "name": "Dashboard Page",
  "url": "https://example.com/dashboard"
}
```

---

### PUT /api/pageobjects/:id

Atualiza um page object.

**Request Body:**
```json
{
  "name": "Updated Dashboard",
  "url": "https://example.com/new-dashboard",
  "description": "Updated description"
}
```

**Response 200:** Empty

---

### DELETE /api/pageobjects/:id

Deleta um page object.

**Response 204:** No Content

---

## 🔲 Elements API

### POST /api/pageobjects/:pageObjectId/elements

Adiciona um elemento a um page object.

**Request Body:**
```json
{
  "name": "Submit Button",
  "elementType": "Button",
  "idSelector": "#btnSubmit",
  "cssSelector": "button.submit",
  "xpathSelector": "//button[@id='btnSubmit']",
  "description": "Main submit button"
}
```

**Response 201:**
```json
{
  "id": 12,
  "pageObjectId": 1,
  "name": "Submit Button",
  "elementType": "Button"
}
```

---

### PUT /api/pageobjects/:pageObjectId/elements/:id

Atualiza um elemento.

**Request Body:**
```json
{
  "name": "Updated Button",
  "elementType": "Button",
  "idSelector": "#newId"
}
```

**Response 200:** Empty

---

### DELETE /api/pageobjects/:pageObjectId/elements/:id

Deleta um elemento.

**Response 204:** No Content

---

## 🎬 TestScenarios API

### GET /api/testscenarios

Lista todos os cenários.

**Response 200:**
```json
[
  {
    "id": 1,
    "name": "Regression Suite",
    "description": "Full regression tests",
    "createdAt": "2026-05-10T10:00:00Z"
  }
]
```

---

### GET /api/testscenarios/:id

Retorna um cenário específico com test cases.

**Response 200:**
```json
{
  "id": 1,
  "name": "Regression Suite",
  "description": "Full regression",
  "testCases": [
    {
      "id": 1,
      "testCaseId": 5,
      "executionOrder": 1,
      "testCase": {
        "id": 5,
        "name": "Login Test"
      }
    }
  ]
}
```

---

### POST /api/testscenarios

Cria um novo cenário.

**Request Body:**
```json
{
  "name": "Smoke Tests",
  "description": "Quick smoke tests"
}
```

**Response 201:**
```json
{
  "id": 3,
  "name": "Smoke Tests"
}
```

---

### PUT /api/testscenarios/:id

Atualiza um cenário.

**Request Body:**
```json
{
  "name": "Updated Scenario",
  "description": "New description"
}
```

**Response 200:** Empty

---

### DELETE /api/testscenarios/:id

Deleta um cenário.

**Response 204:** No Content

---

### POST /api/testscenarios/:id/testcases

Adiciona um test case ao cenário.

**Request Body:**
```json
{
  "testCaseId": 5,
  "executionOrder": 1
}
```

**Response 201:** Created

---

### DELETE /api/testscenarios/:scenarioId/testcases/:testCaseId

Remove um test case do cenário.

**Response 204:** No Content

---

### POST /api/testscenarios/:id/testcases/reorder

Reordena os test cases de um cenário.

**Request Body:**
```json
{
  "testCaseIds": [5, 3, 8, 1]
}
```

**Response 200:** Empty

---

### POST /api/testscenarios/:id/execute

Executa um cenário completo.

**Response 200:**
```json
{
  "id": 20,
  "testScenarioId": 1,
  "status": 3,
  "startedAt": "2026-05-20T14:00:00Z",
  "finishedAt": "2026-05-20T14:05:30Z",
  "executedTestCaseIds": "[5,3,8,1]"
}
```

---

## 📊 Executions API

### GET /api/executions

Lista todas as execuções (test cases individuais).

**Query Parameters:**
- `testCaseId` (optional) - Filtrar por test case
- `status` (optional) - Filtrar por status (1-4)
- `limit` (optional) - Limitar resultados (default: 50)

**Response 200:**
```json
[
  {
    "id": 10,
    "testCaseId": 1,
    "testCaseName": "Login Test",
    "status": 3,
    "startedAt": "2026-05-20T10:00:00Z",
    "finishedAt": "2026-05-20T10:00:15Z"
  }
]
```

---

### GET /api/executions/:id

Retorna detalhes de uma execução com evidências.

**Response 200:**
```json
{
  "id": 10,
  "testCaseId": 1,
  "status": 3,
  "startedAt": "2026-05-20T10:00:00Z",
  "finishedAt": "2026-05-20T10:00:15Z",
  "errorMessage": null,
  "evidences": [
    {
      "id": 50,
      "stepOrder": 1,
      "screenshot": "base64-encoded-image",
      "capturedAt": "2026-05-20T10:00:05Z"
    }
  ]
}
```

---

## 🎯 TestScenarioExecutions API

### GET /api/testscenarioexecutions

Lista todas as execuções de cenários.

**Response 200:**
```json
[
  {
    "id": 20,
    "testScenarioId": 1,
    "testScenarioName": "Regression Suite",
    "status": 3,
    "startedAt": "2026-05-20T14:00:00Z",
    "finishedAt": "2026-05-20T14:05:30Z"
  }
]
```

---

### GET /api/testscenarioexecutions/:id

Detalhes de uma execução de cenário.

**Response 200:**
```json
{
  "id": 20,
  "testScenarioId": 1,
  "status": 3,
  "startedAt": "2026-05-20T14:00:00Z",
  "finishedAt": "2026-05-20T14:05:30Z",
  "executedTestCaseIds": "[5,3,8,1]",
  "errorMessage": null
}
```

---

## 📸 Evidences API

### GET /api/evidences/:id/image

Retorna a imagem de uma evidência.

**Response 200:**
Content-Type: image/png

Binary image data

---

## 🔢 Enums

### TestStatus
- `1` - Pending
- `2` - Running
- `3` - Success
- `4` - Failed

### ActionType (string)
- `"Navigate"` - Navegar para URL
- `"Click"` - Clicar em elemento
- `"Fill"` - Preencher campo
- `"Verify"` - Verificar texto/visibilidade
- `"Wait"` - Aguardar

### ElementType (string)
- `"Input"` - Campo de entrada
- `"Button"` - Botão
- `"Link"` - Link/âncora
- `"Text"` - Texto estático
- `"Checkbox"` - Checkbox
- `"Radio"` - Radio button
- `"Select"` - Dropdown
- `"Other"` - Outros

---

## ❌ Códigos de Erro

### 400 Bad Request
Dados inválidos na requisição.

```json
{
  "error": "Validation failed",
  "details": {
    "name": ["The Name field is required."]
  }
}
```

### 404 Not Found
Recurso não encontrado.

```json
{
  "error": "TestCase with id 999 not found"
}
```

### 500 Internal Server Error
Erro no servidor.

```json
{
  "error": "An error occurred while processing your request"
}
```

---

## 🔐 Autenticação

**Status Atual:** Sem autenticação (MVP)

**Futuro (Fase 4):** JWT Bearer Token

```http
Authorization: Bearer <token>
```

---

## 📝 Exemplos de Uso

### Criar e Executar Test Case Completo

```javascript
// 1. Criar Page Object
const pageObject = await fetch('/api/pageobjects', {
  method: 'POST',
  body: JSON.stringify({
    name: 'Login Page',
    url: 'https://example.com/login'
  })
}).then(r => r.json())

// 2. Adicionar Elemento
await fetch(`/api/pageobjects/${pageObject.id}/elements`, {
  method: 'POST',
  body: JSON.stringify({
    name: 'Email Input',
    elementType: 'Input',
    idSelector: '#email'
  })
})

// 3. Criar Test Case
const testCase = await fetch('/api/testcases', {
  method: 'POST',
  body: JSON.stringify({
    name: 'Login Test',
    description: 'Test login flow'
  })
}).then(r => r.json())

// 4. Adicionar Steps
await fetch(`/api/testcases/${testCase.id}/steps`, {
  method: 'POST',
  body: JSON.stringify({
    actionType: 'Navigate',
    pageObjectId: pageObject.id,
    parameters: JSON.stringify({ url: pageObject.url })
  })
})

// 5. Executar
const execution = await fetch(`/api/testcases/${testCase.id}/execute`, {
  method: 'POST'
}).then(r => r.json())

console.log('Execution:', execution)
```

---

**Próximos passos:** [Modelo de Domínio](../architecture/Modelo-Dominio.md) | [Voltar ao Início](../Home.md)
