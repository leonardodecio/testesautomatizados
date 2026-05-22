# 🎬 Cenários de Teste

## 📖 Visão Geral

Cenários de Teste permitem agrupar múltiplos **Casos de Teste** relacionados para execução em massa, facilitando a organização e execução de fluxos completos de validação.

## 🎯 Casos de Uso

- **Regressão completa**: Agrupar todos os casos críticos do sistema
- **Fluxos de negócio**: Validar jornada completa do usuário (ex: cadastro → login → compra)
- **Validação de release**: Conjunto de testes essenciais antes de deploy
- **Testes por módulo**: Agrupar casos de um módulo específico

## ✨ Funcionalidades

### Criação de Cenário

1. Navegue para **Cenários de Teste**
2. Clique em **"Novo Cenário"**
3. Preencha os campos:
   - **Nome**: Identificação do cenário (ex: "Regressão - Módulo Vendas")
   - **Descrição**: Objetivo e escopo do cenário

### Seleção de Casos de Teste

#### Método 1: Drag-and-Drop
1. Localize o caso de teste na lista **"Disponíveis"**
2. Clique e segure no ícone ☰ (grip)
3. Arraste para a lista **"Selecionados"**
4. Solte na posição desejada

#### Método 2: Filtro e Busca
1. Use a caixa de busca para filtrar casos
2. Clique em **"Adicionar"** no caso desejado

### Reordenação de Casos

Os casos de teste são executados na ordem definida:

1. Na lista **"Selecionados"**, clique e segure no ícone ☰
2. Arraste para a nova posição
3. Os números de ordem são atualizados automaticamente

### Remoção de Casos

Clique no ícone **X** vermelho ao lado do caso que deseja remover.

## 🚀 Execução

### Executar Cenário

1. Na lista de cenários, clique em **"Executar"** (▶️)
2. O sistema executará todos os casos **sequencialmente** na ordem definida
3. Um spinner indica que a execução está em andamento
4. Alerta de sucesso/erro ao final

### Comportamento de Execução

- **Ordem**: Casos executados do 1º ao último
- **Browser Context**: Compartilhado entre todos os casos do cenário
- **Stop on Failure**: Se configurado, para ao primeiro erro
- **Evidências**: Screenshots e logs salvos para cada step

### Resultados

Após execução, visualize:
- **Status geral**: Success / Failed
- **Casos executados**: IDs dos casos que foram executados
- **Data/hora**: Início e fim da execução
- **Mensagens de erro**: Se houver falhas

## 📊 Histórico de Execuções

Acesse **"Execuções"** no menu para ver:
- Todas as execuções de cenários
- Status de cada execução
- Casos de teste incluídos
- Timestamps e duração

## 💡 Boas Práticas

### Organização
- ✅ Nomes descritivos e padronizados
- ✅ Agrupar casos relacionados logicamente
- ✅ Manter cenários com propósito claro
- ❌ Evitar cenários muito longos (dificulta debug)

### Ordem de Execução
- ✅ Casos independentes quando possível
- ✅ Ordem lógica de fluxo de usuário
- ⚠️ Atenção a dependências entre casos

### Manutenção
- 🔄 Revisar periodicamente cenários desatualizados
- 🗑️ Remover casos obsoletos
- ✏️ Atualizar descrições quando necessário

## 🔗 Navegação

- Clique no **nome do cenário** para editar
- Clique no **nome de um caso de teste** para visualizar/editar o caso
- Use **filtro de busca** para encontrar cenários rapidamente

## 🛠️ API

### Endpoints Principais

```http
GET    /api/testscenarios              # Listar cenários
GET    /api/testscenarios/{id}         # Obter cenário específico
POST   /api/testscenarios              # Criar cenário
PUT    /api/testscenarios/{id}         # Atualizar cenário
DELETE /api/testscenarios/{id}         # Deletar cenário
POST   /api/testscenarios/{id}/execute # Executar cenário
```

### Exemplo de Payload

```json
{
  "name": "Regressão - Módulo Vendas",
  "description": "Validação completa do fluxo de vendas",
  "systemId": 1
}
```

## 📝 Modelo de Dados

```csharp
public class TestScenario
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int SystemId { get; set; }
    public bool IsActive { get; set; }
    public List<TestScenarioTestCase> TestCases { get; set; }
    public List<TestScenarioExecution> Executions { get; set; }
}

public class TestScenarioTestCase
{
    public int TestScenarioId { get; set; }
    public int TestCaseId { get; set; }
    public int ExecutionOrder { get; set; }
}

public class TestScenarioExecution
{
    public int Id { get; set; }
    public int TestScenarioId { get; set; }
    public TestStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<int> ExecutedTestCaseIds { get; set; }
    public string ErrorMessage { get; set; }
}
```

---

**Próximos passos:** [Histórico de Execuções](Historico-Execucoes.md) | [Voltar ao Início](../Home.md)
