# API Test Action Types (14–21)

## Overview

Ações de teste para requisições HTTP e validações de resposta. Cada ação é executada sequencialmente em um test case do tipo `API`.

---

## Action Types Reference

### **14 — HTTP_REQUEST** 🌐
**Executa uma chamada HTTP**

**Parâmetros:**
- `method` (string): GET, POST, PUT, DELETE, PATCH, HEAD, OPTIONS (padrão: GET)
- `url` (string, **obrigatório**): URL completa e válida (ex: `https://api.example.com/users`)
- `headers` (JSON): Headers customizados como objeto. Ex: `{"Authorization": "Bearer token123", "X-Custom": "value"}`
- `body` (string): Corpo da requisição. Para POST/PUT, envie JSON válido ou texto puro.

**Resultado:**
- Salva response em contexto para assertions posteriores
- Captura: status code, headers, body, tempo de resposta

**Exemplo:**
```json
{
  "method": "POST",
  "url": "https://jsonplaceholder.typicode.com/posts",
  "headers": {"Content-Type": "application/json"},
  "body": "{\"title\": \"foo\", \"body\": \"bar\"}"
}
```

---

### **15 — ASSERT_STATUS** ✅
**Verifica HTTP Status Code**

**Parâmetros:**
- `expectedStatus` (number): Status esperado (ex: 200, 201, 404, 500)

**Falha se:**
- Última resposta HTTP teve status diferente do esperado

**Exemplo:**
```json
{
  "expectedStatus": 200
}
```

---

### **16 — ASSERT_BODY** 📋
**Verifica valor no corpo JSON da resposta usando JSONPath**

**Parâmetros:**
- `jsonPath` (string): Caminho JSONPath (ex: `$.data.user.name`, `$[0].id`)
- `expectedValue` (string): Valor esperado

**Falha se:**
- JSONPath não encontrar nada
- Valor extraído não corresponder (case-sensitive)

**Exemplo:**
```json
{
  "jsonPath": "$.title",
  "expectedValue": "foo"
}
```

---

### **17 — ASSERT_HEADER** 🏷️
**Verifica valor de um header HTTP na resposta**

**Parâmetros:**
- `headerName` (string): Nome do header (case-insensitive)
- `expectedValue` (string): Valor esperado

**Exemplo:**
```json
{
  "headerName": "Content-Type",
  "expectedValue": "application/json"
}
```

---

### **18 — EXTRACT_VALUE** 🔍
**Extrai valor do JSON e salva em variável de sessão**

**Parâmetros:**
- `jsonPath` (string): Caminho JSONPath
- `variableName` (string): Nome da variável (sem `{{}}`)

**Uso Posterior:**
- Pode ser referenciado em `body`, `url`, etc. com `{{variableName}}`

**Exemplo:**
```json
{
  "jsonPath": "$.id",
  "variableName": "postId"
}
```

---

### **19 — SET_VARIABLE** 📝
**Define variável de sessão com valor fixo ou composto**

**Parâmetros:**
- `variableName` (string): Nome da variável
- `value` (string): Valor fixo ou com substituições (ex: `Bearer {{token}}`)

**Exemplo:**
```json
{
  "variableName": "authToken",
  "value": "Bearer eyJhbGc..."
}
```

---

### **20 — USE_VARIABLE** 🔗
**Substitui `{{variableName}}` em parâmetros**

Automático — use `{{nome}}` em qualquer campo de HTTP_REQUEST, ASSERT_* para referências.

**Exemplo:**
```json
{
  "url": "https://api.example.com/posts/{{postId}}",
  "headers": {"Authorization": "{{authToken}}"}
}
```

---

### **21 — ASSERT_RESPONSE_TIME** ⏱️
**Verifica se resposta HTTP demorou menos que limite**

**Parâmetros:**
- `maxDurationMs` (number): Tempo máximo em milissegundos

**Falha se:**
- Última resposta demorou mais que o limite

**Exemplo:**
```json
{
  "maxDurationMs": 1000
}
```

---

## Exemplo de Cenário Completo

```
Step 1: HTTP_REQUEST — GET user
  method: GET
  url: https://jsonplaceholder.typicode.com/users/1

Step 2: ASSERT_STATUS
  expectedStatus: 200

Step 3: ASSERT_BODY
  jsonPath: $.id
  expectedValue: 1

Step 4: EXTRACT_VALUE
  jsonPath: $.username
  variableName: userName

Step 5: HTTP_REQUEST — POST comment (usa variável)
  method: POST
  url: https://jsonplaceholder.typicode.com/comments
  body: {"name": "{{userName}}", "email": "test@example.com"}

Step 6: ASSERT_STATUS
  expectedStatus: 201
```

---

## Best Practices

- ✅ **Sempre validar URLs** antes de usar (deve ser http:// ou https://)
- ✅ **Headers JSON devem ser válidos** — use aspas duplas e escape caracteres especiais
- ✅ **JSONPath é case-sensitive** — `$.data.Id` ≠ `$.data.id`
- ✅ **Variáveis sem {{}}** — defina como `token`, use como `{{token}}`
- ✅ **Ordem importa** — EXTRACT_VALUE após HTTP_REQUEST para usar variáveis
- ⚠️ **Timeout padrão: 30s** por requisição — requisições mais lentas falham
- ⚠️ **Sem retry automático** — falhas param na primeira exceção

---

## Troubleshooting

| Erro | Causa | Solução |
|------|-------|---------|
| "URL inválida" | URL não é absoluta ou malformada | Verifique `http://` ou `https://` |
| "JSONPath não encontrado" | Campo não existe na resposta | Verifique resposta real com DevTools |
| "Status mismatch: 404" | Server retornou 404 | Confirme endpoint e variáveis |
| "Timeout" | Resposta demorou > 30s | Aumentar `maxDurationMs` ou revisar endpoint |

