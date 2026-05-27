# 📋 Changelog

Todas as mudanças notáveis neste projeto serão documentadas aqui.

---

## [2026-05-26] - API Testing, Dashboard Avançado e Histórico Paginado

### ✨ Novidades (26/05)

#### Testes de API (Entrega incremental concluída)

- **Suporte a tipo de teste**: `TestCase.TestType` com roteamento de execução por tipo (`UI`/`API`)
- **Executor dedicado de API**: implementação de ações 14–21 com validações de método/URL
- **Compatibilidade de payload**: aliases de parâmetros aceitos para manter retrocompatibilidade
- **Evidência estruturada**: `EvidenceType.ApiRequest` para request/response serializados

#### Dashboard com filtros avançados

- **Filtros adicionais** no dashboard:

  - Sistema
  - Tipo de teste (`UI`/`API`)
  - Status (`Success`/`Failed`/`Running`/`Pending`)
  - Intervalo de datas

- **Métricas segmentadas por tipo**:

  - Quantidade de testes UI/API
  - Quantidade de execuções UI/API
  - Distribuição por tipo de teste

- **Execuções recentes** com badge de tipo (`UI`/`API`)

#### Histórico de execuções evoluído

- **Endpoint dedicado** `GET /api/dashboard/executions`
- **Paginação server-side**:

  - `page`
  - `pageSize`
  - `totalCount`
  - `totalPages`

- **Agregados no payload paginado**:

  - `successCount`
  - `failedCount`

- **Filtros completos** no histórico:

  - Sistema, tipo, status, período

#### UX de filtros compacta

- **Painel recolhível** nos filtros do dashboard
- **Painel recolhível** nos filtros do histórico
- Manutenção do comportamento de atualização automática e limpeza de filtros

#### Fechamento da Fase 4 (histórico)

- **Busca textual no histórico** (`search`) por test case, sistema, tipo e mensagens de erro
- **Exportação CSV** da visão atual respeitando filtros ativos
- **Persistência de filtros na URL** para compartilhamento e retorno ao mesmo contexto

### 🐛 Correções (22/05)

#### Frontend (Dashboard)

- Corrigido erro de parse no `Dashboard.tsx` após ajuste de painel recolhível
- Reestruturação do componente para manter consistência de JSX e evitar regressão de build no Vite

### 🔧 Refatorações

#### Backend

- `DashboardController` ampliado para filtros de `testType` e `status` em estatísticas
- `DashboardController.GetExecutions()` alterado para resposta paginada e agregada
- DTOs ampliados com `PagedExecutionHistoryDto`, `TestTypeStatistic` e campos adicionais de dashboard

#### Frontend (Histórico e Dashboard)

- `dashboardApi` atualizado para novo contrato de estatísticas e histórico paginado
- `ExecutionHistory` migrado para paginação backend (sem flatten local de test cases)

---

## [2026-05-22] - Melhorias Críticas em Execução e Visualização

### ✨ Novidades (22/05)

#### Drag-and-Drop para Passos de Teste

- **Reordenação visual**: Interface intuitiva usando @dnd-kit para reordenar passos
- **Handle visual**: Ícone GripVertical para indicar áreas arrastáveis
- **Feedback em tempo real**: Animações suaves durante o arraste
- **Sincronização automática**: Backend atualizado automaticamente com nova ordem
- **Reversão em caso de erro**: Estado local revertido se API falhar

#### Busca Automática em Iframes

- **Detecção inteligente**: Sistema busca elementos automaticamente em todos os iframes
- **Eliminação de SWITCH_FRAME**: Não é mais necessário step manual para mudar de frame
- **Compatibilidade universal**: Funciona com seletores CSS, text e XPath
- **Método CountAsync**: Abordagem mais confiável que WaitForAsync
- **Backward compatible**: Steps SWITCH_FRAME existentes continuam funcionando (obsoletos)

#### Visualização de Status dos Passos em Cenários

- **Hierarquia expandível**: Cenário → Casos de Teste → Passos individuais
- **Indicadores visuais por passo**:

  - ✅ Ícone verde com check (Sucesso)
  - ❌ Ícone vermelho com X (Falha)
  - ⏱️ Ícone azul com relógio (Executando)
  - ⚪ Ícone cinza (Não executado)

- **Informações detalhadas**: Descrição, ação e status de cada passo
- **Expansão em dois níveis**: Expandir cenários e depois casos de teste

#### Contexto Compartilhado para Cenários

- **Navegador único**: Mesma sessão de navegador compartilhada entre casos de teste
- **Manutenção de estado**: Login, navegação e dados preservados entre execuções
- **Performance otimizada**: Navegador aberto apenas uma vez
- **Cleanup garantido**: Bloco `finally` garante fechamento do navegador
- **Novos métodos na interface**:

  - `InitializeSharedContextAsync()`: Abre navegador uma vez
  - `ExecuteWithSharedContextAsync()`: Executa com contexto existente
  - `CleanupSharedContextAsync()`: Fecha navegador ao final

#### Tratamento Correto de Status de Execução

- **Verificação aprimorada**: Detecta falhas mesmo quando status geral é diferente de Failed
- **Mensagens contextualizadas**:

  - ✅ Sucesso: Mensagem com ícone verde
  - ❌ Falha: Mensagem de erro detalhada com ícone vermelho
  - ⚠️ Outros: Mensagem com status específico

- **Atualização automática**: Status do cenário atualizado após execução
- **Retorno ao invés de exceção**: Erros não lançam exceção, retornam status Failed

### 🐛 Correções

#### Backend (Correções 22/05)

- Corrigido problema de steps com seletores `text=` falhando após implementação de busca em iframe
- Alterado de `WaitForAsync(Attached)` para `CountAsync()` para compatibilidade com text selectors
- Corrigido problema de segundo caso de teste falhando por falta de contexto compartilhado
- Implementado verificação de `hasFailedSteps` além do status geral
- Adicionado retorno de execução falhada ao invés de lançar exceção

#### Frontend (Correções 22/05)

- Corrigido mensagem "Sucesso" exibida mesmo quando cenário falhava
- Implementado verificação real do status da resposta (`response.data.status`)
- Adicionado exibição de mensagem de erro quando disponível
- Corrigido problema de query error no dropdown de sistemas (default value)

### 🔧 Refatorações (22/05)

#### Backend - PlaywrightTestExecutor

- Método `FindElementInAllFrames()` criado para busca automática em frames
- Uso de `CountAsync()` ao invés de `WaitForAsync()` para detecção de elementos
- Propriedade `.First` do Playwright ao invés de método `.First()`
- Métodos para contexto compartilhado:

  - `InitializeSharedContextAsync()`
  - `ExecuteWithSharedContextAsync()`
  - `CleanupSharedContextAsync()`

#### Backend - ExecuteTestScenarioUseCase

- Refatorado para usar contexto compartilhado
- Navegador inicializado uma única vez antes do loop
- Bloco `finally` para garantir cleanup
- Verificação de `hasFailedSteps` adicionada

#### Backend - TestRepository

- Includes atualizados para carregar `TestStep` navigation property em `StepResults`
- Permite exibição de descrição do passo nos resultados de execução

#### Frontend - TestScenarioList

- Estado `expandedTestCases` adicionado para controlar expansão de casos
- Função `toggleTestCaseExpand()` para alternar expansão
- Função `getStepStatusIcon()` para ícones visuais de status
- Renderização hierárquica com badges e ícones coloridos

#### Frontend - TestCaseBuilder

- Imports de @dnd-kit adicionados (core, sortable, utilities)
- Componente `SortableStepItem` criado com drag handle
- Sensors configurados para pointer e keyboard
- Função `handleDragEnd` com `arrayMove` e sincronização API

### 📚 Documentação

#### Tipos TypeScript Atualizados

- `TestScenarioTestCase.steps: TestStepSummary[]` adicionado
- `TestStepSummary` interface criada:

  - `id`, `sequenceOrder`, `description`
  - `actionTypeName`, `lastExecutionStatus`

#### DTOs Backend Atualizados

- `TestScenarioTestCaseResponse.Steps` adicionado
- `TestStepSummary` record criado
- Controller retorna steps com status da última execução

---

## [2026-05-20] - Cenários de Teste e Drag-and-Drop

### ✨ Novidades (20/05)

#### Cenários de Teste

- **Criação de cenários**: Agrupamento de múltiplos casos de teste
- **Drag-and-drop de casos**: Interface intuitiva para ordenar casos de teste

  - Arrastar da lista de disponíveis para selecionados
  - Reordenação visual com feedback em tempo real
  - DragOverlay para melhor experiência de usuário

- **Execução em massa**: Executar todos os casos de um cenário sequencialmente
- **Stop on failure**: Opção de parar execução ao primeiro erro
- **Histórico de execuções**: Rastreamento completo de execuções de cenários

#### Melhorias de UI/UX

- Links diretos para edição de casos de teste
- Feedback visual durante operações (loading states)
- Alertas de sucesso/erro em operações críticas
- Navegação consistente entre telas

### 🐛 Correções (20/05)

#### Backend (Correções 20/05)

- Corrigido erro de coluna `ExecutedTestCaseIds` não encontrada
- Removida propriedade duplicada `TestScenario` causando erro `TestScenarioId1`
- Ajustada configuração `UpdatedAt` para aceitar valores nulos
- Corrigido tipo de dados do campo `Status` (INT vs STRING) em `TestScenarioExecution`

#### Frontend (Correções 20/05)

- Corrigido mapeamento de campo `completedAt` → `finishedAt` em ExecutionHistory
- Corrigida lógica de salvamento de cenários (add/remove/reorder)
- Ajustado redirect após salvar cenário para lista de cenários
- Corrigidos links de navegação para casos de teste (`/test-cases/:id/edit`)
- Implementado DragOverlay para corrigir visibilidade durante drag

### 🔧 Refatorações (20/05)

#### Backend (Refatorações)

- Configuração EF Core de `TestScenarioExecution.Status` ajustada para armazenar como INT
- Estrutura de repositórios e use cases para cenários implementada

#### Frontend (Refatorações)

- Migração de botões ▲/▼ para drag-and-drop nativo
- Componentes `DraggableTestCase` e `SortableTestCase` criados
- Integração com `@dnd-kit` para drag-and-drop
- Estado `activeTestCase` para controle de arraste

---

## [Futuras Implementações]

### Planejado

- [ ] Execução paralela de cenários
- [ ] Agendamento de execuções
- [ ] Notificações de execução
- [ ] Dashboard com métricas
- [ ] Integração CI/CD
- [ ] Exportação de relatórios (PDF/Excel)
- [ ] Gestão de Page Objects
- [ ] Gestão de dados de teste (TestDataSets)

---

**Formato:** As entradas seguem o padrão [Keep a Changelog](https://keepachangelog.com/)
