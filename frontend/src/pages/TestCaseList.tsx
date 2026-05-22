import { useState, useEffect } from 'react'
import { useQuery, useMutation } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { Plus, Play, Edit, Trash2, Search, Filter, ChevronDown, ChevronRight, CheckCircle, XCircle, Clock } from 'lucide-react'
import { testCaseApi, getActionTypes } from '../services/api'
import type { TestCase, TestExecution, TestStep, StepResult } from '../types'
import { ExecutionMode, TestStatus } from '../types'
import ExecutionModal from '../components/ExecutionModal'

export default function TestCaseList() {
  const [searchTerm, setSearchTerm] = useState('')
  const [activeOnly, setActiveOnly] = useState(false)
  const [expandedId, setExpandedId] = useState<number | null>(null)
  const [actionTypes, setActionTypes] = useState<any[]>([])
  const [isExecutionModalOpen, setIsExecutionModalOpen] = useState(false)
  const [currentExecution, setCurrentExecution] = useState<TestExecution | null>(null)
  const [isExecuting, setIsExecuting] = useState(false)

  useEffect(() => {
    getActionTypes().then(setActionTypes)
  }, [])

  const getActionTypeName = (actionTypeId: number) => {
    const actionType = actionTypes.find(at => at.id === actionTypeId)
    return actionType ? actionType.name : `Action ${actionTypeId}`
  }

  const getLastStepResult = (testCase: TestCase, stepId: number): StepResult | undefined => {
    if (!testCase.executions || testCase.executions.length === 0) return undefined
    
    // Pegar a última execução (mais recente)
    const lastExecution = testCase.executions.sort((a, b) => 
      new Date(b.startedAt).getTime() - new Date(a.startedAt).getTime()
    )[0]
    
    // Buscar o resultado deste step naquela execução
    return lastExecution.stepResults?.find(sr => sr.testStepId === stepId)
  }

  const getStepStatusIcon = (stepResult?: StepResult) => {
    if (!stepResult) return null
    
    switch (stepResult.status) {
      case TestStatus.Success:
        return <CheckCircle className="h-4 w-4 text-green-600" />
      case TestStatus.Failed:
        return <XCircle className="h-4 w-4 text-red-600" />
      case TestStatus.Running:
        return <Clock className="h-4 w-4 text-blue-600 animate-spin" />
      default:
        return <Clock className="h-4 w-4 text-gray-400" />
    }
  }

  const getStepStatusText = (stepResult?: StepResult) => {
    if (!stepResult) return 'Nunca executado'
    
    switch (stepResult.status) {
      case TestStatus.Success:
        return 'Sucesso'
      case TestStatus.Failed:
        return `Falha${stepResult.errorMessage ? ': ' + stepResult.errorMessage : ''}`
      case TestStatus.Running:
        return 'Executando...'
      default:
        return 'Pendente'
    }
  }

  const { data: testCases = [], isLoading } = useQuery({
    queryKey: ['testCases', activeOnly],
    queryFn: async () => {
      const response = await testCaseApi.getAll(undefined, activeOnly)
      return response.data
    },
  })

  const executeTestMutation = useMutation({
    mutationFn: ({ id, mode }: { id: number; mode: number }) =>
      testCaseApi.execute(id, { mode }),
    onMutate: () => {
      setIsExecuting(true)
      setIsExecutionModalOpen(true)
    },
    onSuccess: (response) => {
      setCurrentExecution(response.data)
      setIsExecuting(false)
    },
    onError: (error: any) => {
      setIsExecuting(false)
      alert('Erro ao executar teste: ' + (error.response?.data?.error || error.message))
      setIsExecutionModalOpen(false)
    },
  })

  const handleExecuteTest = (testCaseId: number, mode: number = ExecutionMode.Headless) => {
    setCurrentExecution(null)
    executeTestMutation.mutate({ id: testCaseId, mode })
  }

  const handleCloseExecutionModal = () => {
    setIsExecutionModalOpen(false)
    setCurrentExecution(null)
  }

  const filteredTestCases = testCases.filter((tc: TestCase) =>
    tc.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
    tc.description.toLowerCase().includes(searchTerm.toLowerCase())
  )

  return (
    <div>
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Test Cases</h1>
          <p className="mt-2 text-gray-600">
            Gerencie todos os casos de teste
          </p>
        </div>
        <Link
          to="/test-cases/new"
          className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700 font-medium shadow-md"
        >
          <Plus className="h-5 w-5" />
          Novo Test Case
        </Link>
      </div>

      {/* Filters */}
      <div className="bg-white rounded-lg shadow border border-gray-200 p-4 mb-6">
        <div className="flex flex-col sm:flex-row gap-4">
          <div className="flex-1 relative">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-5 w-5 text-gray-400" />
            <input
              type="text"
              placeholder="Buscar test cases..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            />
          </div>
          <div className="flex items-center gap-4">
            <label className="flex items-center gap-2 cursor-pointer">
              <input
                type="checkbox"
                checked={activeOnly}
                onChange={(e) => setActiveOnly(e.target.checked)}
                className="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
              />
              <span className="text-sm text-gray-700">Apenas ativos</span>
            </label>
            <button className="flex items-center gap-2 px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">
              <Filter className="h-4 w-4" />
              Filtros
            </button>
          </div>
        </div>
      </div>

      {/* List */}
      {isLoading ? (
        <div className="bg-white rounded-lg shadow border border-gray-200 p-12 text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto"></div>
          <p className="mt-4 text-gray-600">Carregando test cases...</p>
        </div>
      ) : filteredTestCases.length === 0 ? (
        <div className="bg-white rounded-lg shadow border border-gray-200 p-12 text-center">
          <div className="text-gray-400 mb-4">
            <Plus className="h-16 w-16 mx-auto" />
          </div>
          <h3 className="text-lg font-semibold text-gray-900 mb-2">
            Nenhum test case encontrado
          </h3>
          <p className="text-gray-600 mb-6">
            {searchTerm ? 'Tente outra busca' : 'Crie seu primeiro test case para começar'}
          </p>
          {!searchTerm && (
            <Link
              to="/test-cases/new"
              className="inline-flex items-center gap-2 bg-blue-600 text-white px-6 py-3 rounded-lg hover:bg-blue-700 font-medium shadow-md"
            >
              <Plus className="h-5 w-5" />
              Criar Test Case
            </Link>
          )}
        </div>
      ) : (
        <div className="bg-white rounded-lg shadow border border-gray-200 overflow-hidden">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Nome
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Sistema
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Steps
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Status
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Criado
                </th>
                <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Ações
                </th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {filteredTestCases.map((testCase: TestCase) => (
                <>
                  <tr key={testCase.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="flex items-center gap-2">
                        <button
                          onClick={() => setExpandedId(expandedId === testCase.id ? null : testCase.id)}
                          className="text-gray-400 hover:text-gray-600"
                        >
                          {expandedId === testCase.id ? (
                            <ChevronDown className="h-4 w-4" />
                          ) : (
                            <ChevronRight className="h-4 w-4" />
                          )}
                        </button>
                        <div>
                          <div className="text-sm font-medium text-gray-900">{testCase.name}</div>
                          <div className="text-sm text-gray-500 truncate max-w-md">{testCase.description}</div>
                        </div>
                      </div>
                    </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="flex items-center gap-2">
                      <span className="px-2 py-1 text-xs font-medium bg-blue-100 text-blue-800 rounded-full">
                        {testCase.systemName || `System ${testCase.systemId}`}
                      </span>
                      <span className={`px-2 py-1 text-xs font-medium rounded-full ${
                        testCase.isHeadless 
                          ? 'bg-indigo-100 text-indigo-800' 
                          : 'bg-purple-100 text-purple-800'
                      }`}>
                        {testCase.isHeadless ? 'Headless' : 'Headed'}
                      </span>
                    </div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {testCase.steps?.length || 0} steps
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    {testCase.isActive ? (
                      <span className="px-2 py-1 text-xs font-medium bg-green-100 text-green-800 rounded-full">
                        Ativo
                      </span>
                    ) : (
                      <span className="px-2 py-1 text-xs font-medium bg-gray-100 text-gray-800 rounded-full">
                        Inativo
                      </span>
                    )}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {new Date(testCase.createdAt).toLocaleDateString('pt-BR')}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                    <div className="flex items-center justify-end gap-2">
                      <Link
                        to={`/test-cases/${testCase.id}/edit`}
                        className="text-blue-600 hover:text-blue-900"
                        title="Editar"
                      >
                        <Edit className="h-4 w-4" />
                      </Link>
                      <button
                        onClick={() => handleExecuteTest(testCase.id)}
                        className="text-green-600 hover:text-green-900"
                        title="Executar"
                      >
                        <Play className="h-4 w-4" />
                      </button>
                      <button
                        className="text-red-600 hover:text-red-900"
                        title="Deletar"
                      >
                        <Trash2 className="h-4 w-4" />
                      </button>
                    </div>
                  </td>
                </tr>
                {/* Linha expandida com steps */}
                {expandedId === testCase.id && (
                  <tr>
                    <td colSpan={6} className="px-6 py-4 bg-slate-50">
                      <div className="space-y-3">
                        <h4 className="font-semibold text-sm text-slate-900">Steps do Teste:</h4>
                        {testCase.steps && testCase.steps.length > 0 ? (
                          <div className="space-y-2">
                            {testCase.steps.map((step: any, index: number) => {
                              const lastResult = getLastStepResult(testCase, step.id)
                              return (
                              <div key={step.id || index} className="bg-white rounded-lg p-3 border border-slate-200">
                                <div className="flex items-start gap-3">
                                  <span className="flex-shrink-0 w-6 h-6 bg-indigo-100 text-indigo-700 rounded-full flex items-center justify-center text-xs font-semibold">
                                    {index + 1}
                                  </span>
                                  <div className="flex-1">
                                    <div className="flex items-center gap-2">
                                      <div className="text-sm font-medium text-slate-900">
                                        {step.description || `Step ${index + 1}`}
                                      </div>
                                      <div className="flex items-center gap-1">
                                        {getStepStatusIcon(lastResult)}
                                      </div>
                                    </div>
                                    <div className="text-xs text-slate-500 mt-1">
                                      <span className="font-semibold text-indigo-600">{getActionTypeName(step.actionTypeId)}</span>
                                      {step.parameters && (
                                        <span className="ml-2">
                                          • {typeof step.parameters === 'string' ? step.parameters : JSON.stringify(step.parameters)}
                                        </span>
                                      )}
                                    </div>
                                    {lastResult && (
                                      <div className={`text-xs mt-1 ${
                                        lastResult.status === TestStatus.Success ? 'text-green-600' : 
                                        lastResult.status === TestStatus.Failed ? 'text-red-600' : 
                                        'text-gray-500'
                                      }`}>
                                        Última execução: {getStepStatusText(lastResult)}
                                        {lastResult.durationMs && ` (${lastResult.durationMs}ms)`}
                                      </div>
                                    )}
                                    {lastResult?.evidences && lastResult.evidences.length > 0 && (
                                      <div className="mt-2">
                                        <p className="text-xs font-medium text-gray-700 mb-1">Evidências:</p>
                                        <div className="flex gap-2 flex-wrap">
                                          {lastResult.evidences.map((evidence, evidenceIndex) => (
                                            <div key={evidence.id}>
                                              {evidence.base64Data ? (
                                                <button
                                                  onClick={() => {
                                                    const w = window.open('', '_blank')
                                                    if (w) {
                                                      w.document.write(`
                                                        <html>
                                                          <head>
                                                            <title>Screenshot - Step ${index + 1}</title>
                                                            <style>
                                                              body {
                                                                margin: 0;
                                                                padding: 20px;
                                                                display: flex;
                                                                justify-content: center;
                                                                align-items: center;
                                                                background: #1a1a1a;
                                                                min-height: 100vh;
                                                              }
                                                              img {
                                                                max-width: 100%;
                                                                max-height: 90vh;
                                                                width: auto;
                                                                height: auto;
                                                                object-fit: contain;
                                                                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.3);
                                                                cursor: zoom-in;
                                                              }
                                                              img.zoomed {
                                                                max-width: none;
                                                                max-height: none;
                                                                cursor: zoom-out;
                                                              }
                                                            </style>
                                                          </head>
                                                          <body>
                                                            <img 
                                                              src="data:image/png;base64,${evidence.base64Data}" 
                                                              alt="Screenshot - Step ${index + 1}"
                                                              onclick="this.classList.toggle('zoomed')"
                                                            />
                                                          </body>
                                                        </html>
                                                      `)
                                                      w.document.close()
                                                    }
                                                  }}
                                                  className="inline-flex items-center gap-1 text-xs bg-white border border-gray-300 rounded px-2 py-1 hover:bg-gray-50"
                                                >
                                                  📸 Screenshot {evidenceIndex + 1}
                                                </button>
                                              ) : null}
                                            </div>
                                          ))}
                                        </div>
                                      </div>
                                    )}
                                  </div>
                                </div>
                              </div>
                            )})}
                          </div>
                        ) : (
                          <p className="text-sm text-slate-500">Nenhum step configurado</p>
                        )}
                      </div>
                    </td>
                  </tr>
                )}
              </>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Stats */}
      {filteredTestCases.length > 0 && (
        <div className="mt-4 text-sm text-gray-600">
          Mostrando {filteredTestCases.length} de {testCases.length} test case(s)
        </div>
      )}

      {/* Execution Modal */}
      <ExecutionModal
        isOpen={isExecutionModalOpen}
        onClose={handleCloseExecutionModal}
        execution={currentExecution}
        isExecuting={isExecuting}
      />
    </div>
  )
}
