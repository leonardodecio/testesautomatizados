<!-- markdownlint-disable-file -->

# 📊 Histórico de Execuções - TAMP

## 🎯 Visão Geral

O Histórico de Execuções registra **todas as rodadas** de test cases e cenários, permitindo rastreamento completo de testes, análise de falhas e evidências visuais.

---

## 📖 Tipos de Execução

### 1. Execution (Test Case Individual)

Registro de uma execução de **um único test case**.

**Informações Registradas:**
- Test Case executado
- Status (Pending, Running, Success, Failed)
- Data/hora de início e fim
- Duração
- Mensagem de erro (se houver)
- Screenshots de cada step

---

### 2. TestScenarioExecution (Cenário Completo)

Registro de uma execução de **cenário** (múltiplos test cases).

**Informações Registradas:**
- Cenário executado
- Status geral
- Data/hora de início e fim
- Quais test cases foram executados
- Mensagem de erro (se parou no meio)

---

## 🔍 Acessar Histórico

### Via Interface

1. Clique em **"Execuções"** no menu principal
2. Veja lista de todas as execuções
3. Filtre por:
   - Test Case específico
   - Status (Sucesso/Falha)
   - Data

---

## 📋 Visualizar Execução Individual

### Informações Exibidas

**Cabeçalho:**
- Nome do Test Case
- Status (✅ Sucesso ou ❌ Falha)
- Data/hora de início
- Data/hora de fim
- Duração total

**Detalhes:**
- Lista de steps executados
- Status de cada step
- Screenshot de cada step
- Mensagens de erro (se houver)

### Exemplo de Visualização

```
🧪 Test Case: Login com Sucesso
Status: ✅ Sucesso
Início: 20/05/2026 10:00:00
Fim: 20/05/2026 10:00:15
Duração: 15 segundos

Steps:
1. Navigate to Login Page ✅ (screenshot)
2. Fill Email Input ✅ (screenshot)
3. Fill Password Input ✅ (screenshot)
4. Click Login Button ✅ (screenshot)
5. Verify Welcome Message ✅ (screenshot)
```

---

## 🖼️ Evidências (Screenshots)

### O que são?

Screenshots são **capturas de tela** tiradas após cada step em modo **headed** (browser visível).

### Como Acessar?

1. Clique em uma execução
2. Role até a lista de steps
3. Clique no step desejado para ver screenshot

### Formato

- **Tipo:** PNG
- **Armazenamento:** SQL Server (coluna VARBINARY)
- **Tamanho:** Variável (tipicamente 50-200 KB por screenshot)

### Screenshot vs Headless Mode

| Mode | Screenshots | Velocidade | Uso |
|------|-------------|------------|-----|
| **Headed** | ✅ Sim | Mais lento | Debug, evidências |
| **Headless** | ❌ Não | Muito rápido | CI/CD, execuções em massa |

---

## 📊 Status de Execução

### Valores Possíveis

#### 1. Pending (Pendente)

- **Valor:** 1
- **Significado:** Execução criada mas não iniciada
- **Quando:** Raramente visto (transição rápida)

#### 2. Running (Em Execução)

- **Valor:** 2
- **Significado:** Execução em andamento
- **Quando:** Durante execução ativa

#### 3. Success (Sucesso)

- **Valor:** 3
- **Significado:** Todos os steps passaram
- **Ícone:** ✅

#### 4. Failed (Falha)

- **Valor:** 4
- **Significado:** Pelo menos um step falhou
- **Ícone:** ❌

---

## ❌ Análise de Falhas

### Informações Disponíveis

Quando um test case falha, você tem acesso a:

1. **Mensagem de Erro**
   - Descrição técnica do problema
   - Ex: "Timeout 30000ms exceeded waiting for selector '#email'"

2. **Screenshot do Momento da Falha**
   - Mostra estado da página quando falhou
   - Útil para identificar mudanças na UI

3. **Step que Falhou**
   - Qual passo exatamente causou a falha
   - Parâmetros usados

### Erros Comuns

#### Timeout Waiting for Selector

**Mensagem:**
```
Timeout 30000ms exceeded waiting for selector '#btnLogin'
```

**Causas Possíveis:**
- Elemento não existe na página
- Seletor incorreto
- Página não carregou completamente
- Elemento está em iframe não tratado

**Como Resolver:**
- Verifique seletor usando DevTools (F12)
- Adicione step de Wait antes
- Use seletores alternativos (CSS, XPath)

---

#### Element Not Visible

**Mensagem:**
```
Element is not visible
```

**Causas Possíveis:**
- Elemento está oculto (display:none, visibility:hidden)
- Elemento está fora da viewport
- Elemento coberto por outro (modal, popup)

**Como Resolver:**
- Verifique CSS do elemento
- Adicione scroll antes de clicar
- Feche modals/popups anteriores

---

#### Navigation Failed

**Mensagem:**
```
Navigation failed because page was closed
```

**Causas Possíveis:**
- URL inválida
- Site fora do ar
- Redirecionamento inesperado
- Popup que fecha janela

**Como Resolver:**
- Valide URL manualmente
- Verifique conectividade
- Trate popups adequadamente

---

## 📈 Análise de Tendências

### Histórico ao Longo do Tempo

Visualize como um test case se comporta:

- **Sempre passa?** → Estável
- **Sempre falha?** → Precisa ser corrigido
- **Intermitente?** → Timing issues, elementos dinâmicos

### Onde Ver (Futuro)?

**Fase 4: Dashboard**
- Gráfico de linha mostrando taxa de sucesso
- Heatmap de falhas por horário
- Comparação entre test cases

---

## 🔄 Re-executar Test Case

### Após Correção

1. Identifique problema no histórico
2. Corrija o test case (seletores, steps, etc.)
3. Re-execute:
   - Via lista de test cases → botão **▶️ Executar**
   - Ou via API: `POST /api/testcases/:id/execute`

### Comparar Execuções

Compare execução anterior (falha) com nova (sucesso):

- Duração diferente?
- Screenshots diferentes?
- Steps que mudaram?

---

## 🗑️ Limpeza de Evidências

### Por que Limpar?

Screenshots ocupam espaço considerável no banco de dados.

**Exemplo:**
- 100 test cases
- 10 steps cada
- 100 KB por screenshot
- **= 100 MB por rodada completa**

### Como Limpar (Futuro)?

**Fase 5: Evidence Cleanup**
- Política de retenção configurável
- Manter apenas X dias de evidências
- Ou manter apenas últimas X execuções
- Job automático de limpeza (Hangfire)

**MVP Atual:** Limpeza manual via SQL

```sql
-- Deletar evidências de execuções antigas (30+ dias)
DELETE FROM Evidences 
WHERE ExecutionId IN (
  SELECT Id FROM Executions 
  WHERE StartedAt < DATEADD(day, -30, GETDATE())
)

-- Deletar execuções antigas
DELETE FROM Executions 
WHERE StartedAt < DATEADD(day, -30, GETDATE())
```

---

## 📊 Métricas Úteis

### Por Test Case

- **Taxa de Sucesso:** % de execuções bem-sucedidas
  - Ex: 95% (19 sucessos em 20 execuções)
- **Tempo Médio:** Duração média
  - Ex: 12 segundos
- **Última Execução:** Quando foi rodado pela última vez
- **Tendência:** Melhorando ou piorando?

### Geral (Sistema)

- **Total de Execuções:** Hoje, semana, mês
- **Taxa de Sucesso Geral:** % de todos os testes
- **Test Cases Mais Executados:** Ranking
- **Test Cases Mais Problemáticos:** Maior taxa de falha

---

## 🎯 Filtros e Buscas

### Novidades (26/05/2026)

- ✅ Painel de filtros **recolhível** na tela de histórico
- ✅ Filtro por **Sistema**
- ✅ Filtro por **Tipo de Teste** (`UI`/`API`)
- ✅ Filtro por **Status** (`Success`, `Failed`, `Running`, `Pending`)
- ✅ Filtro por **Período** (`De` / `Até`)
- ✅ **Busca textual** por test case, sistema, tipo e mensagem de erro
- ✅ **Paginação server-side** com navegação entre páginas
- ✅ **Exportação CSV** da visão filtrada
- ✅ **Persistência de filtros na URL** (compartilhamento e retorno à mesma visão)
- ✅ Indicadores de total filtrado, sucessos e falhas no topo

### Endpoint utilizado pela tela

`GET /api/dashboard/executions`

Parâmetros suportados:

- `systemId`
- `testType`
- `status`
- `search`
- `startDate`
- `endDate`
- `page`
- `pageSize`

Resposta paginada:

- `items`
- `totalCount`
- `totalPages`
- `successCount`
- `failedCount`

### Filtros Disponíveis

- **Por Sistema:** Ver apenas execuções de um sistema/aplicação
- **Por Tipo de Teste:** UI ou API
- **Por Status:** Sucesso, Falha, Executando, Pendente
- **Por Data:** Intervalo de datas

### Ordenação

- **Mais Recentes Primeiro:** (padrão)
- **Mais Antigas Primeiro**
- **Por Duração:** Mais lentas ou mais rápidas
- **Por Status:** Falhas primeiro

---

## 📤 Exportar Resultados

### Disponível no MVP (26/05/2026)

- ✅ **CSV:** Exportação da visão atual (respeita filtros e busca)

### Evoluções planejadas (próximas fases)

- **PDF:** Relatório formatado com screenshots
- **Excel:** Planilha com métricas avançadas
- **JSON:** Dados brutos para integrações
- **HTML:** Página estática compartilhável

---

## 🔔 Notificações (Futuro)

### Fase 5: Alertas

Configurar notificações para:

- ❌ Test case falhou
- ✅ Cenário completo executado
- 📊 Relatório semanal de métricas
- ⚠️ Taxa de falha acima de X%

**Canais:**

- Email
- Slack
- Teams
- Webhook customizado

---

## 🧪 Execuções de Cenário

### Diferenças

Cenários executam **múltiplos test cases** sequencialmente:

- Browser context é **compartilhado**
- Se um falha, pode continuar ou parar (configurável)
- Registrado em `TestScenarioExecutions`

### Ver Detalhes

1. Vá para **"Execuções de Cenários"**
2. Clique em uma execução
3. Veja:
   - Quais test cases foram executados
   - Status de cada um
   - Tempo total

---

## 💡 Dicas

### Interpretar Screenshots

- **Veja o timestamp:** Quando foi capturado
- **Compare com step:** Screenshot APÓS execução do step
- **Procure por erros visuais:** Modals, mensagens de erro
- **Valide estado esperado:** Elemento apareceu? Sumiu?

### Debugging Eficiente

1. **Vá direto ao step que falhou**
2. **Veja screenshot anterior e posterior**
3. **Leia mensagem de erro completa**
4. **Reproduza manualmente se necessário**
5. **Corrija e re-execute**

### Manutenção Preventiva

- ✅ Revise test cases que falharam 3+ vezes
- ✅ Atualize seletores quando UI mudar
- ✅ Delete execuções antigas periodicamente
- ✅ Monitore tendências de falha

---

## ❓ FAQ

**P: Por quanto tempo evidências ficam armazenadas?**

R: MVP atual: indefinidamente. Fase 5 terá limpeza automática configurável.

**P: Posso baixar screenshots?**

R: Atualmente, a exportação disponível é em CSV (dados tabulares). Download direto de screenshots permanece como melhoria futura.

**P: Execuções em headless mode geram evidências?**

R: Não capturam screenshots, apenas logs e mensagens de erro.

**P: Como exportar histórico para Excel?**

R: No momento, a exportação oficial é em CSV. Exportação nativa para Excel permanece no backlog de evolução.

---

**Próximos passos:** [Cenários de Teste](Cenarios-de-Teste.md) | [Voltar ao Início](../Home.md)
