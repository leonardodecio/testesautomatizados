import axios from 'axios'
import type {
  TestCase,
  PageObject,
  ActionType,
  CreateTestCaseRequest,
  AddTestStepRequest,
  ExecuteTestRequest,
  TestExecution,
  TestScenario,
  CreateTestScenarioRequest,
  UpdateTestScenarioRequest,
  AddTestCaseToScenarioRequest,
  ReorderTestCasesRequest,
  TestScenarioExecution,
} from '../types'

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
})

// Test Cases
export const testCaseApi = {
  getAll: (systemId?: number, activeOnly?: boolean) =>
    api.get<TestCase[]>('/testcases', { params: { systemId, activeOnly } }),
  
  create: (data: CreateTestCaseRequest) =>
    api.post<TestCase>('/testcases', data),
  
  getById: (id: number) =>
    api.get<TestCase>(`/testcases/${id}`),

  update: (id: number, data: { name: string; description: string; isHeadless: boolean }) =>
    api.put<TestCase>(`/testcases/${id}`, data),
  
  addStep: (id: number, data: AddTestStepRequest) =>
    api.post<TestCase>(`/testcases/${id}/steps`, data),

  updateStep: (testCaseId: number, stepId: number, data: {
    actionTypeId: number
    elementId?: number | null
    parametersJson?: string | null
    description?: string | null
  }) =>
    api.put<TestCase>(`/testcases/${testCaseId}/steps/${stepId}`, data),

  deleteStep: (testCaseId: number, stepId: number) =>
    api.delete<TestCase>(`/testcases/${testCaseId}/steps/${stepId}`),
  
  reorderSteps: (testCaseId: number, stepIds: number[]) =>
    api.put<TestCase>(`/testcases/${testCaseId}/steps/reorder`, { stepIds }),
  
  execute: (id: number, data: ExecuteTestRequest) =>
    api.post<TestExecution>(`/testcases/${id}/execute`, data),
}

// Page Objects
export const pageObjectApi = {
  create: (data: { systemId: number; pageName: string; description?: string; url?: string }) =>
    api.post<PageObject>('/pageobjects', data),
  
  getById: (id: number) =>
    api.get<PageObject>(`/pageobjects/${id}`),
  
  getBySystem: (systemId: number) =>
    api.get<PageObject[]>(`/pageobjects/system/${systemId}`),
  
  addElement: (id: number, data: {
    elementName: string
    elementType: string
    selectorType: number
    selectorValue: string
    priority?: number
  }) =>
    api.post<PageObject>(`/pageobjects/${id}/elements`, data),
}

// Action Types (cached)
let actionTypesCache: ActionType[] | null = null

export const getActionTypes = async (): Promise<ActionType[]> => {
  if (actionTypesCache) return actionTypesCache
  
  // Mock data for now - replace with API call when endpoint exists
  actionTypesCache = [
    { id: 1, code: 'OPEN_BROWSER', name: 'Abrir Navegador', description: 'Abre o navegador e inicia a sessão' },
    { id: 2, code: 'NAVIGATE', name: 'Navegar', description: 'Navega para uma URL' },
    { id: 3, code: 'CLICK', name: 'Clicar', description: 'Clica em um elemento' },
    { id: 4, code: 'FILL', name: 'Preencher', description: 'Preenche um campo com texto' },
    { id: 5, code: 'SELECT', name: 'Selecionar', description: 'Seleciona uma opção de dropdown' },
    { id: 6, code: 'CHECK', name: 'Marcar', description: 'Marca um checkbox' },
    { id: 7, code: 'UNCHECK', name: 'Desmarcar', description: 'Desmarca um checkbox' },
    { id: 8, code: 'VERIFY_TEXT', name: 'Verificar Texto', description: 'Verifica se elemento contém texto' },
    { id: 9, code: 'VERIFY_VISIBLE', name: 'Verificar Visibilidade', description: 'Verifica se elemento está visível' },
    { id: 10, code: 'WAIT', name: 'Aguardar', description: 'Aguarda um tempo especificado' },
    { id: 11, code: 'UPLOAD_FILE', name: 'Enviar Arquivo', description: 'Faz upload de arquivo' },
    { id: 12, code: 'SWITCH_FRAME', name: 'Trocar Frame', description: 'Muda para um iframe' },
    { id: 13, code: 'CUSTOM', name: 'Script Customizado', description: 'Executa código C# personalizado' },
    { id: 14, code: 'HTTP_REQUEST', name: 'Requisição HTTP', description: 'Executa uma chamada HTTP (GET, POST, PUT, PATCH, DELETE)' },
    { id: 15, code: 'ASSERT_STATUS', name: 'Verificar Status Code', description: 'Valida o status code da última resposta HTTP' },
    { id: 16, code: 'ASSERT_BODY', name: 'Verificar Corpo da Resposta', description: 'Valida o body JSON da resposta usando JSONPath' },
    { id: 17, code: 'ASSERT_HEADER', name: 'Verificar Header', description: 'Valida headers da última resposta HTTP' },
    { id: 18, code: 'EXTRACT_VALUE', name: 'Extrair Valor', description: 'Extrai valor da resposta e salva em variável de sessão' },
    { id: 19, code: 'SET_VARIABLE', name: 'Definir Variável', description: 'Define valor de variável para uso nos próximos steps' },
    { id: 20, code: 'USE_VARIABLE', name: 'Usar Variável', description: 'Usa variáveis no formato {{nomeDaVariavel}}' },
    { id: 21, code: 'ASSERT_RESPONSE_TIME', name: 'Verificar Tempo de Resposta', description: 'Valida o tempo máximo de resposta em ms' },
  ]
  
  return actionTypesCache
}

// Test Scenarios
export const testScenarioApi = {
  getAll: (systemId?: number, activeOnly?: boolean) =>
    api.get<TestScenario[]>('/testscenarios', { params: { systemId, activeOnly } }),
  
  getById: (id: number) =>
    api.get<TestScenario>(`/testscenarios/${id}`),
  
  create: (data: CreateTestScenarioRequest) =>
    api.post<TestScenario>('/testscenarios', data),
  
  update: (id: number, data: UpdateTestScenarioRequest) =>
    api.put<TestScenario>(`/testscenarios/${id}`, data),
  
  addTestCase: (id: number, data: AddTestCaseToScenarioRequest) =>
    api.post<TestScenario>(`/testscenarios/${id}/testcases`, data),
  
  removeTestCase: (id: number, testCaseId: number) =>
    api.delete<TestScenario>(`/testscenarios/${id}/testcases/${testCaseId}`),
  
  reorderTestCases: (id: number, data: ReorderTestCasesRequest) =>
    api.put<TestScenario>(`/testscenarios/${id}/reorder`, data),
  
  execute: (id: number) =>
    api.post<TestScenarioExecution>(`/testscenarios/${id}/execute`),
  
  getExecutions: (id: number) =>
    api.get<TestScenarioExecution[]>(`/testscenarios/${id}/executions`),
  
  activate: (id: number) =>
    api.post(`/testscenarios/${id}/activate`),
  
  deactivate: (id: number) =>
    api.post(`/testscenarios/${id}/deactivate`),
}

export default api
