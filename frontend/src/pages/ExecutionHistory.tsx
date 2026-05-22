import { useQuery } from '@tanstack/react-query'
import { testCaseApi } from '../services/api'
import { Clock, CheckCircle, XCircle, Loader, Calendar, PlayCircle } from 'lucide-react'
import type { TestCase, TestExecution } from '../types'

export default function ExecutionHistory() {
  const { data: testCases = [], isLoading } = useQuery({
    queryKey: ['testCases'],
    queryFn: async () => {
      const response = await testCaseApi.getAll()
      return response.data
    },
  })

  // Agrupa todas as execuções de todos os test cases
  const allExecutions: Array<TestExecution & { testCaseName: string }> = testCases
    .flatMap((tc: TestCase) => 
      (tc.executions || []).map(exec => ({
        ...exec,
        testCaseName: tc.name
      }))
    )
    .sort((a, b) => new Date(b.startedAt).getTime() - new Date(a.startedAt).getTime())

  const formatDateTime = (dateString: string) => {
    const date = new Date(dateString)
    return date.toLocaleString('pt-BR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    })
  }

  const getStatusIcon = (status: number) => {
    switch (status) {
      case 1: return <Clock className="w-5 h-5 text-gray-400" />
      case 2: return <Loader className="w-5 h-5 text-blue-500 animate-spin" />
      case 3: return <CheckCircle className="w-5 h-5 text-green-500" />
      case 4: return <XCircle className="w-5 h-5 text-red-500" />
      default: return null
    }
  }

  const getStatusText = (status: number) => {
    switch (status) {
      case 1: return 'Pendente'
      case 2: return 'Executando'
      case 3: return 'Sucesso'
      case 4: return 'Falhou'
      default: return 'Desconhecido'
    }
  }

  const getStatusColor = (status: number) => {
    switch (status) {
      case 1: return 'bg-gray-100 text-gray-800'
      case 2: return 'bg-blue-100 text-blue-800'
      case 3: return 'bg-green-100 text-green-800'
      case 4: return 'bg-red-100 text-red-800'
      default: return 'bg-gray-100 text-gray-800'
    }
  }

  const calculateDuration = (exec: TestExecution) => {
    if (!exec.startedAt) return '-'
    const start = new Date(exec.startedAt).getTime()
    const end = exec.finishedAt ? new Date(exec.finishedAt).getTime() : Date.now()
    const duration = Math.round((end - start) / 1000)
    return `${duration}s`
  }

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <Loader className="w-8 h-8 text-blue-600 animate-spin" />
      </div>
    )
  }

  return (
    <div>
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-gray-900">Histórico de Execuções</h1>
        <p className="mt-2 text-gray-600">
          Visualize todas as execuções de testes realizadas
        </p>
      </div>

      {/* Estatísticas */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4 mb-6">
        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <PlayCircle className="w-8 h-8 text-blue-500" />
            <div>
              <p className="text-sm text-gray-600">Total de Execuções</p>
              <p className="text-2xl font-bold text-gray-900">{allExecutions.length}</p>
            </div>
          </div>
        </div>
        
        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <CheckCircle className="w-8 h-8 text-green-500" />
            <div>
              <p className="text-sm text-gray-600">Sucessos</p>
              <p className="text-2xl font-bold text-gray-900">
                {allExecutions.filter(e => e.status === 3).length}
              </p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <XCircle className="w-8 h-8 text-red-500" />
            <div>
              <p className="text-sm text-gray-600">Falhas</p>
              <p className="text-2xl font-bold text-gray-900">
                {allExecutions.filter(e => e.status === 4).length}
              </p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <Calendar className="w-8 h-8 text-indigo-500" />
            <div>
              <p className="text-sm text-gray-600">Taxa de Sucesso</p>
              <p className="text-2xl font-bold text-gray-900">
                {allExecutions.length > 0 
                  ? Math.round((allExecutions.filter(e => e.status === 3).length / allExecutions.length) * 100) 
                  : 0}%
              </p>
            </div>
          </div>
        </div>
      </div>

      {/* Tabela de Execuções */}
      {allExecutions.length === 0 ? (
        <div className="bg-white rounded-lg shadow border border-gray-200 p-12 text-center">
          <PlayCircle className="w-16 h-16 text-gray-400 mx-auto mb-4" />
          <h3 className="text-lg font-medium text-gray-900 mb-2">Nenhuma execução encontrada</h3>
          <p className="text-gray-600">Execute alguns test cases para ver o histórico aqui.</p>
        </div>
      ) : (
        <div className="bg-white rounded-lg shadow border border-gray-200 overflow-hidden">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Test Case
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Status
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Iniciado
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Duração
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Steps
                </th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {allExecutions.map((execution) => (
                <tr key={execution.id} className="hover:bg-gray-50">
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="text-sm font-medium text-gray-900">{execution.testCaseName}</div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="flex items-center gap-2">
                      {getStatusIcon(execution.status)}
                      <span className={`px-2 py-1 text-xs font-medium rounded-full ${getStatusColor(execution.status)}`}>
                        {getStatusText(execution.status)}
                      </span>
                    </div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {execution.startedAt 
                      ? formatDateTime(execution.startedAt)
                      : '-'}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {calculateDuration(execution)}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="flex items-center gap-2">
                      <span className="text-sm text-gray-900">
                        {execution.stepResults?.filter(sr => sr.status === 3).length || 0} / {execution.stepResults?.length || 0}
                      </span>
                      <span className="text-xs text-gray-500">aprovados</span>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
