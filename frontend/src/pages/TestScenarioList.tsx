import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { testScenarioApi } from '../services/api'
import { Play, Plus, Edit2, Trash2, ChevronDown, ChevronRight, Check, X, Clock, Loader } from 'lucide-react'
import { openEvidenceInNewTab } from '../components/ApiEvidenceViewer'

export default function TestScenarioList() {
  const [expandedScenarios, setExpandedScenarios] = useState<Set<number>>(new Set())
  const [expandedTestCases, setExpandedTestCases] = useState<Set<number>>(new Set())
  const [executingScenarios, setExecutingScenarios] = useState<Set<number>>(new Set())

  const { data: scenarios = [], isLoading, refetch } = useQuery({
    queryKey: ['testScenarios'],
    queryFn: async () => {
      const response = await testScenarioApi.getAll()
      return response.data
    },
  })

  const toggleExpand = (scenarioId: number) => {
    setExpandedScenarios(prev => {
      const newSet = new Set(prev)
      if (newSet.has(scenarioId)) {
        newSet.delete(scenarioId)
      } else {
        newSet.add(scenarioId)
      }
      return newSet
    })
  }

  const toggleTestCaseExpand = (testCaseId: number) => {
    setExpandedTestCases(prev => {
      const newSet = new Set(prev)
      if (newSet.has(testCaseId)) {
        newSet.delete(testCaseId)
      } else {
        newSet.add(testCaseId)
      }
      return newSet
    })
  }

  const handleExecute = async (scenarioId: number) => {
    try {
      setExecutingScenarios(prev => new Set(prev).add(scenarioId))
      const response = await testScenarioApi.execute(scenarioId)
      await refetch()
      
      // Verificar o status da execução
      const execution = response.data
      if (execution.status === 'Success' || execution.status === 'Completed') {
        alert('✅ Cenário executado com sucesso! Todos os casos de teste passaram.')
      } else if (execution.status === 'Failed') {
        const errorMsg = execution.errorMessage || 'Falha na execução'
        alert(`❌ Cenário executado com falhas!\n\nErro: ${errorMsg}\n\nVerifique os detalhes na lista.`)
      } else {
        alert(`⚠️ Cenário executado com status: ${execution.status}\n\nVerifique os detalhes na lista.`)
      }
    } catch (error) {
      console.error('Error executing scenario:', error)
      alert('❌ Erro ao executar cenário: ' + (error as any).message)
    } finally {
      setExecutingScenarios(prev => {
        const newSet = new Set(prev)
        newSet.delete(scenarioId)
        return newSet
      })
    }
  }

  const getStatusBadge = (status?: string) => {
    if (!status) return null

    const statusStyles = {
      Success: 'bg-green-100 text-green-800',
      Failed: 'bg-red-100 text-red-800',
      Running: 'bg-blue-100 text-blue-800',
      Pending: 'bg-gray-100 text-gray-800',
    }

    const statusIcons = {
      Success: <Check className="w-3 h-3" />,
      Failed: <X className="w-3 h-3" />,
      Running: <Clock className="w-3 h-3 animate-spin" />,
      Pending: <Clock className="w-3 h-3" />,
    }

    return (
      <span className={`inline-flex items-center gap-1 px-2 py-1 rounded-full text-xs font-medium ${statusStyles[status as keyof typeof statusStyles] || statusStyles.Pending}`}>
        {statusIcons[status as keyof typeof statusIcons]}
        {status}
      </span>
    )
  }

  const getStepStatusIcon = (status?: string) => {
    if (!status) return <div className="w-5 h-5 rounded-full border-2 border-gray-300 bg-gray-50" />

    const statusConfig = {
      Success: { icon: <Check className="w-3 h-3 text-white" />, bgColor: 'bg-green-500', label: 'Sucesso' },
      Failed: { icon: <X className="w-3 h-3 text-white" />, bgColor: 'bg-red-500', label: 'Falha' },
      Running: { icon: <Clock className="w-3 h-3 text-white animate-spin" />, bgColor: 'bg-blue-500', label: 'Executando' },
      Pending: { icon: <Clock className="w-3 h-3 text-white" />, bgColor: 'bg-gray-400', label: 'Pendente' },
    }

    const config = statusConfig[status as keyof typeof statusConfig]
    if (!config) return <div className="w-5 h-5 rounded-full border-2 border-gray-300 bg-gray-50" />

    return (
      <div className={`w-5 h-5 rounded-full flex items-center justify-center ${config.bgColor}`} title={config.label}>
        {config.icon}
      </div>
    )
  }

  if (isLoading) {
    return (
      <div className="flex justify-center items-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-indigo-600"></div>
      </div>
    )
  }

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div className="sm:flex sm:items-center sm:justify-between mb-8">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Cenários de Teste</h1>
          <p className="mt-2 text-sm text-gray-700">
            Gerencie conjuntos de casos de teste para execução em lote
          </p>
        </div>
        <div className="mt-4 sm:mt-0">
          <Link
            to="/scenarios/new"
            className="inline-flex items-center gap-2 px-4 py-2 border border-transparent rounded-md shadow-sm text-sm font-medium text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500"
          >
            <Plus className="w-5 h-5" />
            Novo Cenário
          </Link>
        </div>
      </div>

      {scenarios.length === 0 ? (
        <div className="text-center py-12 bg-white rounded-lg shadow">
          <h3 className="mt-2 text-sm font-medium text-gray-900">Nenhum cenário encontrado</h3>
          <p className="mt-1 text-sm text-gray-500">
            Comece criando um novo cenário de teste.
          </p>
          <div className="mt-6">
            <Link
              to="/scenarios/new"
              className="inline-flex items-center gap-2 px-4 py-2 border border-transparent rounded-md shadow-sm text-sm font-medium text-white bg-indigo-600 hover:bg-indigo-700"
            >
              <Plus className="w-5 h-5" />
              Novo Cenário
            </Link>
          </div>
        </div>
      ) : (
        <div className="bg-white shadow overflow-hidden sm:rounded-md">
          <ul className="divide-y divide-gray-200">
            {scenarios.map((scenario) => (
              <li key={scenario.id}>
                <div className="px-6 py-4">
                  <div className="flex items-center justify-between">
                    <div className="flex items-center flex-1 min-w-0">
                      <button
                        onClick={() => toggleExpand(scenario.id)}
                        className="mr-3 text-gray-400 hover:text-gray-600"
                      >
                        {expandedScenarios.has(scenario.id) ? (
                          <ChevronDown className="w-5 h-5" />
                        ) : (
                          <ChevronRight className="w-5 h-5" />
                        )}
                      </button>
                      <div className="flex-1 min-w-0">
                        <div className="flex items-center gap-3">
                          <h3 className="text-lg font-medium text-gray-900 truncate">
                            {scenario.name}
                          </h3>
                          {!scenario.isActive && (
                            <span className="px-2 py-1 text-xs font-medium rounded-full bg-gray-100 text-gray-800">
                              Inativo
                            </span>
                          )}
                          {scenario.lastExecution && getStatusBadge(scenario.lastExecution.status)}
                        </div>
                        <p className="mt-1 text-sm text-gray-500 truncate">
                          {scenario.description}
                        </p>
                        <div className="mt-2 flex items-center gap-4 text-sm text-gray-500">
                          <span>{scenario.testCasesCount} casos de teste</span>
                          {scenario.lastExecution?.startedAt && (
                            <span>
                              Última execução: {new Date(scenario.lastExecution.startedAt).toLocaleString('pt-BR')}
                            </span>
                          )}
                        </div>
                      </div>
                    </div>
                    <div className="ml-4 flex items-center gap-2">
                      <button
                        onClick={() => handleExecute(scenario.id)}
                        disabled={executingScenarios.has(scenario.id)}
                        className="inline-flex items-center gap-1 px-3 py-2 border border-transparent text-sm font-medium rounded-md text-white bg-green-600 hover:bg-green-700 disabled:opacity-50 disabled:cursor-not-allowed"
                      >
                        {executingScenarios.has(scenario.id) ? (
                          <>
                            <Loader className="w-4 h-4 animate-spin" />
                            Executando...
                          </>
                        ) : (
                          <>
                            <Play className="w-4 h-4" />
                            Executar
                          </>
                        )}
                      </button>
                      <Link
                        to={`/scenarios/${scenario.id}/edit`}
                        className="inline-flex items-center gap-1 px-3 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50"
                      >
                        <Edit2 className="w-4 h-4" />
                        Editar
                      </Link>
                      <button className="inline-flex items-center gap-1 px-3 py-2 border border-gray-300 text-sm font-medium rounded-md text-red-700 bg-white hover:bg-red-50">
                        <Trash2 className="w-4 h-4" />
                      </button>
                    </div>
                  </div>

                  {expandedScenarios.has(scenario.id) && scenario.testCases.length > 0 && (
                    <div className="mt-4 ml-8 border-l-2 border-gray-200 pl-4">
                      <h4 className="text-sm font-medium text-gray-700 mb-2">
                        Casos de Teste ({scenario.testCases.length}):
                      </h4>
                      <ol className="space-y-3">
                        {scenario.testCases.map((tc, index) => (
                          <li key={tc.testCaseId} className="border border-gray-200 rounded-lg bg-gray-50">
                            <div className="p-3">
                              <div className="flex items-center gap-2">
                                <button
                                  onClick={() => toggleTestCaseExpand(tc.testCaseId)}
                                  className="text-gray-400 hover:text-gray-600 transition-colors"
                                >
                                  {expandedTestCases.has(tc.testCaseId) ? (
                                    <ChevronDown className="w-4 h-4" />
                                  ) : (
                                    <ChevronRight className="w-4 h-4" />
                                  )}
                                </button>
                                <span className="flex items-center justify-center w-6 h-6 rounded-full bg-indigo-100 text-indigo-800 font-medium text-xs">
                                  {index + 1}
                                </span>
                                <Link 
                                  to={`/test-cases/${tc.testCaseId}/edit`}
                                  className="hover:text-indigo-600 hover:underline flex-1 font-medium text-sm"
                                >
                                  {tc.testCaseName}
                                </Link>
                                {tc.lastExecutionStatus && (
                                  <span className={`inline-flex items-center gap-1 px-2 py-1 rounded-full text-xs font-medium ${
                                    tc.lastExecutionStatus === 'Success' 
                                      ? 'bg-green-100 text-green-800' 
                                      : tc.lastExecutionStatus === 'Failed'
                                      ? 'bg-red-100 text-red-800'
                                      : 'bg-gray-100 text-gray-800'
                                  }`}>
                                    {tc.lastExecutionStatus === 'Success' && <Check className="w-3 h-3" />}
                                    {tc.lastExecutionStatus === 'Failed' && <X className="w-3 h-3" />}
                                    {tc.lastExecutionStatus === 'Success' ? 'Sucesso' : tc.lastExecutionStatus === 'Failed' ? 'Falha' : tc.lastExecutionStatus}
                                  </span>
                                )}
                              </div>

                              {/* Expandir para mostrar os steps */}
                              {expandedTestCases.has(tc.testCaseId) && tc.steps && tc.steps.length > 0 && (
                                <div className="mt-3 ml-6 space-y-2 border-l-2 border-indigo-200 pl-3">
                                  {tc.steps.map((step, stepIndex) => (
                                    <div key={step.id} className="flex items-start gap-2 text-xs">
                                      <div className="flex items-center gap-2 min-w-0 flex-1">
                                        {getStepStatusIcon(step.lastExecutionStatus)}
                                        <span className="text-gray-500 font-mono">{stepIndex + 1}.</span>
                                        <div className="min-w-0 flex-1">
                                          <div className="text-gray-700 font-medium truncate">
                                            {step.description || `Step ${stepIndex + 1}`}
                                          </div>
                                          <div className="text-gray-500 text-xs">
                                            {step.actionTypeName}
                                          </div>
                                        </div>
                                      </div>
                                      <div className="flex items-center gap-2 flex-shrink-0">
                                        {step.lastExecutionEvidenceBase64 && (
                                          <button
                                            onClick={() => openEvidenceInNewTab(
                                              step.lastExecutionEvidenceBase64!,
                                              `Evidência - ${step.description || `Step ${stepIndex + 1}`}`
                                            )}
                                            title="Ver evidência da última execução"
                                            className="inline-flex items-center gap-1 text-xs text-indigo-600 hover:text-indigo-800 hover:bg-indigo-50 rounded px-1.5 py-0.5 border border-indigo-200"
                                          >
                                            📎
                                          </button>
                                        )}
                                        {step.lastExecutionStatus && (
                                          <span className={`px-2 py-0.5 rounded text-xs font-medium whitespace-nowrap ${
                                            step.lastExecutionStatus === 'Success'
                                              ? 'bg-green-50 text-green-700'
                                              : step.lastExecutionStatus === 'Failed'
                                              ? 'bg-red-50 text-red-700'
                                              : 'bg-gray-50 text-gray-600'
                                          }`}>
                                            {step.lastExecutionStatus === 'Success' ? 'OK' : step.lastExecutionStatus === 'Failed' ? 'ERRO' : step.lastExecutionStatus}
                                          </span>
                                        )}
                                      </div>
                                    </div>
                                  ))}
                                </div>
                              )}
                            </div>
                          </li>
                        ))}
                      </ol>
                    </div>
                  )}
                </div>
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  )
}
