# 📋 Changelog

Todas as mudanças notáveis neste projeto serão documentadas aqui.

---

## [Em Desenvolvimento] - 2026-05-20

### ✨ Novidades

#### Cenários de Teste
- **Criação de cenários**: Agrupamento de múltiplos casos de teste
- **Drag-and-drop**: Interface intuitiva para ordenar casos de teste
  - Arrastar da lista de disponíveis para selecionados
  - Reordenação visual com feedback em tempo real
  - DragOverlay para melhor experiência de usuário
- **Execução em massa**: Executar todos os casos de um cenário sequencialmente
- **Stop on failure**: Opção de parar execução ao primeiro erro
- **Compartilhamento de contexto**: Browser context compartilhado entre casos
- **Histórico de execuções**: Rastreamento completo de execuções de cenários

#### Melhorias de UI/UX
- Links diretos para edição de casos de teste
- Feedback visual durante operações (loading states)
- Alertas de sucesso/erro em operações críticas
- Navegação consistente entre telas

### 🐛 Correções

#### Backend
- Corrigido erro de coluna `ExecutedTestCaseIds` não encontrada
- Removida propriedade duplicada `TestScenario` causando erro `TestScenarioId1`
- Ajustada configuração `UpdatedAt` para aceitar valores nulos
- Corrigido tipo de dados do campo `Status` (INT vs STRING) em `TestScenarioExecution`

#### Frontend
- Corrigido mapeamento de campo `completedAt` → `finishedAt` em ExecutionHistory
- Corrigida lógica de salvamento de cenários (add/remove/reorder)
- Ajustado redirect após salvar cenário para lista de cenários
- Corrigidos links de navegação para casos de teste (`/test-cases/:id/edit`)
- Implementado DragOverlay para corrigir visibilidade durante drag

### 🔧 Refatorações

#### Backend
- Configuração EF Core de `TestScenarioExecution.Status` ajustada para armazenar como INT
- Estrutura de repositórios e use cases para cenários implementada

#### Frontend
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
