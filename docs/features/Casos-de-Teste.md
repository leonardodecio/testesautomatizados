# 📄 Casos de Teste - TAMP

## 🎯 Visão Geral

Casos de Teste são o coração do TAMP. Cada caso representa uma **sequência de passos** (steps) que valida uma funcionalidade específica da sua aplicação.

---

## 📖 Conceitos Fundamentais

### O que é um Caso de Teste?

Um **Test Case** é composto por:

1. **Metadados:** Nome, descrição, datas
2. **Steps:** Sequência ordenada de ações
3. **Execuções:** Histórico de rodadas

### Estrutura de um Step

Cada step contém:

- **Ação:** O que fazer (Navigate, Click, Fill, Verify, Wait)
- **Alvo:** Onde fazer (Page Object + Element)
- **Parâmetros:** Dados necessários (texto, timeout, etc.)

---

## 🚀 Criar um Caso de Teste

### Via Interface

1. Acesse **"Casos de Teste"** no menu
2. Clique em **"Novo Caso de Teste"**
3. Preencha:
   - **Nome:** Seja descritivo (ex: "Login com Credenciais Válidas")
   - **Descrição:** Explique o objetivo
4. Clique em **"Salvar"**

### Exemplo: Login Básico

**Nome:** Login com Sucesso

**Descrição:** Valida que usuário consegue fazer login com credenciais válidas e é redirecionado para o dashboard.

---

## ➕ Adicionar Steps

### Passo a Passo

1. No caso de teste criado, clique em **"Adicionar Step"**
2. Selecione a **Ação**
3. Selecione **Page Object** (se aplicável)
4. Selecione **Elemento** (se aplicável)
5. Preencha **Parâmetros** (se necessário)
6. Adicione **Descrição** (opcional)
7. Clique em **"Salvar Step"**

### Tipos de Ações

#### 1. Navigate (Navegar)

Navega para uma URL específica.

**Parâmetros:**
- `url` (string) - URL de destino

**Exemplo:**
```json
{
  "url": "https://meusite.com/login"
}
```

**Quando usar:** Primeiro step de um teste ou quando precisa trocar de página.

---

#### 2. Click (Clicar)

Clica em um elemento.

**Requer:** Element

**Parâmetros:** Nenhum (ou timeout customizado)

**Exemplo:**
```json
{
  "timeout": 5000
}
```

**Quando usar:** Clicar em botões, links, checkboxes, etc.

---

#### 3. Fill (Preencher)

Preenche um campo de texto.

**Requer:** Element (tipo Input)

**Parâmetros:**
- `value` (string) - Texto a preencher

**Exemplo:**
```json
{
  "value": "usuario@example.com"
}
```

**Quando usar:** Preencher formulários.

---

#### 4. Verify (Verificar)

Verifica se um texto está presente ou elemento visível.

**Requer:** Element (opcional)

**Parâmetros:**
- `expectedText` (string) - Texto esperado
- `type` (string) - "text" ou "visibility"

**Exemplo:**
```json
{
  "expectedText": "Bem-vindo",
  "type": "text"
}
```

**Quando usar:** Validar resultado de ações (login bem-sucedido, mensagem de erro, etc.)

---

#### 5. Wait (Aguardar)

Aguarda um tempo ou condição.

**Parâmetros:**
- `milliseconds` (int) - Tempo em ms

**Exemplo:**
```json
{
  "milliseconds": 3000
}
```

**Quando usar:** Aguardar carregamento, animações, processos assíncronos.

---

## 📋 Exemplo Completo: Login

### Page Objects Necessários

**Login Page**
- URL: `https://meusite.com/login`
- Elementos:
  - Campo Email (ID: `#email`)
  - Campo Senha (ID: `#password`)
  - Botão Entrar (ID: `#btnLogin`)

**Dashboard Page**
- URL: `https://meusite.com/dashboard`
- Elementos:
  - Mensagem Boas-vindas (CSS: `.welcome-message`)

### Steps do Test Case

| Order | Ação | Page Object | Element | Parâmetros | Descrição |
|-------|------|-------------|---------|------------|-----------|
| 1 | Navigate | Login Page | - | `{"url":"https://meusite.com/login"}` | Abre página de login |
| 2 | Fill | Login Page | Campo Email | `{"value":"user@example.com"}` | Preenche email |
| 3 | Fill | Login Page | Campo Senha | `{"value":"senha123"}` | Preenche senha |
| 4 | Click | Login Page | Botão Entrar | `{}` | Clica em entrar |
| 5 | Wait | - | - | `{"milliseconds":2000}` | Aguarda redirecionamento |
| 6 | Verify | Dashboard Page | Mensagem Boas-vindas | `{"expectedText":"Bem-vindo","type":"text"}` | Valida login |

---

## 🔄 Reordenar Steps

### Via Drag-and-Drop

1. No editor do test case, vá para lista de **Steps**
2. Arraste o ícone **☰** ao lado de cada step
3. Solte na posição desejada
4. Os números atualizam automaticamente

### Via API

```javascript
await fetch(`/api/testcases/${testCaseId}/steps/reorder`, {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    stepIds: [3, 1, 2, 5, 4]
  })
})
```

---

## ▶️ Executar Test Case

### Execução Individual

1. Na lista de **Casos de Teste**
2. Clique no botão **▶️ Executar** ao lado do caso desejado
3. Aguarde a execução
4. Veja o resultado:
   - ✅ **Sucesso** - Todos os steps passaram
   - ❌ **Falha** - Algum step falhou

### O que Acontece Durante Execução?

1. **Browser abre** (Chromium por padrão)
2. **Cada step é executado** sequencialmente
3. **Screenshot é capturado** após cada step (em headed mode)
4. **Resultados salvos** no banco de dados
5. **Browser fecha**

---

## 📸 Ver Evidências

### Acessar Evidências

1. Navegue para **"Execuções"**
2. Clique na execução desejada
3. Veja:
   - Status de cada step
   - Screenshot de cada passo
   - Mensagens de erro (se houver)

### Tipos de Evidências

- **Screenshots:** Imagem PNG após cada step
- **Logs:** Mensagens de erro detalhadas
- **Timestamps:** Hora exata de cada ação

---

## 🔍 Debugging

### Step Falhou - E Agora?

1. **Veja o screenshot:** Mostra estado da página naquele momento
2. **Leia a mensagem de erro:**
   - `Timeout waiting for selector` → Elemento não encontrado
   - `Element is not visible` → Elemento existe mas está oculto
   - `Navigation failed` → URL inválida ou site fora do ar
3. **Verifique os seletores:**
   - Abra o site manualmente
   - Use DevTools (F12) para validar seletores
   - Teste: `document.querySelector('#seu-seletor')`

### Dicas de Debug

- ✅ Adicione steps de `Wait` entre ações rápidas
- ✅ Use múltiplos seletores (ID, CSS, XPath) para cada elemento
- ✅ Verifique se página carregou completamente antes de interagir
- ✅ Valide que URL está correta

---

## 💡 Boas Práticas

### Nomenclatura

**Bom:**
- "Login - Credenciais Válidas"
- "Cadastro - Validação de Email Duplicado"
- "Checkout - Pagamento com Cartão de Crédito"

**Ruim:**
- "Teste 1"
- "Test Case"
- "abc123"

### Descrição

Sempre explique:
- **O que** está sendo testado
- **Qual** o resultado esperado
- **Pré-condições** (se houver)

**Exemplo:**
```
Nome: Login - Credenciais Inválidas

Descrição:
Valida que sistema exibe mensagem de erro ao tentar login 
com credenciais incorretas. Usuário não deve ser autenticado
e deve permanecer na tela de login.
```

### Granularidade

- ✅ **Um objetivo por test case**
- ❌ Não misture funcionalidades diferentes
- ✅ Test cases pequenos são mais fáceis de debugar
- ✅ Agrupe test cases relacionados em **Cenários**

**Exemplo:**

❌ **Ruim:**
- "Test Case Completo" (testa login, cadastro, checkout tudo junto)

✅ **Bom:**
- "Login - Credenciais Válidas"
- "Login - Credenciais Inválidas"
- "Login - Senha Esquecida"

---

## 🔄 Manutenção

### Quando Atualizar?

- Interface mudou (novos seletores)
- Fluxo foi alterado (novos steps)
- URL mudou
- Validações diferentes

### Como Atualizar?

1. Edite o test case
2. Atualize steps necessários
3. Re-execute para validar
4. Salve alterações

### Versionamento (Futuro)

Planejado para Fase 5:
- Histórico de alterações
- Rollback de versões
- Comparação de versões

---

## 📊 Análise de Resultados

### Métricas Disponíveis

- **Taxa de Sucesso:** % de execuções bem-sucedidas
- **Tempo Médio:** Duração típica
- **Histórico:** Gráfico temporal de sucessos/falhas

### Onde Ver?

- **Dashboard:** Visão geral (Fase 4)
- **Histórico de Execuções:** Lista detalhada
- **Detalhes do Test Case:** Métricas específicas

---

## 🚀 Recursos Avançados (Futuro)

### Fase 3: Test Data Manager

- Executar mesmo test case com múltiplos datasets
- Importar dados de CSV
- Variáveis dinâmicas: `{data.email}`, `{data.senha}`

### Fase 4: Composite Actions

- Reutilizar sequências comuns de steps
- Ex: "DoLogin" action que executa N steps
- Biblioteca compartilhada

### Fase 5: Execução em Background

- Agendar execuções (cron)
- Execução paralela
- Notificações por email

---

## ❓ FAQ

**P: Quantos steps pode ter um test case?**

R: Sem limite técnico, mas recomendamos max 15-20 steps. Test cases muito longos são difíceis de manter.

**P: Posso reutilizar steps entre test cases?**

R: Não diretamente. Use **Cenários** para agrupar test cases ou aguarde **Composite Actions** (Fase 4).

**P: Como lidar com elementos dinâmicos?**

R: Use múltiplos seletores. Se ID muda, CSS pode ser mais estável.

**P: Posso testar aplicações diferentes no mesmo sistema?**

R: Sim! Crie Page Objects para cada aplicação.

---

**Próximos passos:** [Cenários de Teste](Cenarios-de-Teste.md) | [Voltar ao Início](../Home.md)
