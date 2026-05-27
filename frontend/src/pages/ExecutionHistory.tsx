import { useEffect, useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Clock, CheckCircle, XCircle, Loader, Calendar, PlayCircle, Filter, RotateCcw, ChevronLeft, ChevronRight, ChevronDown, ChevronUp, Download, Search } from 'lucide-react'
import { format, subDays } from 'date-fns'
import { getExecutions, getSystems } from '../services/dashboardApi'
import { useSearchParams } from 'react-router-dom'
import type { ExecutionHistoryItem, SystemDto } from '../types'

export default function ExecutionHistory() {
  const [urlSearchParams, setUrlSearchParams] = useSearchParams()
  const defaultStart = format(subDays(new Date(), 30), 'yyyy-MM-dd')
  const defaultEnd = format(new Date(), 'yyyy-MM-dd')

  const initialSystemId = urlSearchParams.get('systemId')
  const initialPage = Number(urlSearchParams.get('page') || '1')

  const [filtersExpanded, setFiltersExpanded] = useState(true)
  const [systemId, setSystemId] = useState<number | undefined>(initialSystemId ? Number(initialSystemId) : undefined)
  const [testType, setTestType] = useState<string>(urlSearchParams.get('testType') || '')
  const [status, setStatus] = useState<string>(urlSearchParams.get('status') || '')
  const [search, setSearch] = useState<string>(urlSearchParams.get('search') || '')
  const [page, setPage] = useState(Number.isFinite(initialPage) && initialPage > 0 ? initialPage : 1)
  const [pageSize] = useState(10)
  const [dateRange, setDateRange] = useState<{ start?: string; end?: string }>({
    start: urlSearchParams.get('startDate') || defaultStart,
    end: urlSearchParams.get('endDate') || defaultEnd
  })
  const [isExporting, setIsExporting] = useState(false)

  useEffect(() => {
    setPage(1)
  }, [systemId, testType, status, search, dateRange.start, dateRange.end])

  useEffect(() => {
    const params = new URLSearchParams()

    if (systemId) params.set('systemId', String(systemId))
    if (testType) params.set('testType', testType)
    if (status) params.set('status', status)
    if (search) params.set('search', search)
    if (dateRange.start) params.set('startDate', dateRange.start)
    if (dateRange.end) params.set('endDate', dateRange.end)
    params.set('page', String(page))

    setUrlSearchParams(params, { replace: true })
  }, [systemId, testType, status, search, dateRange.start, dateRange.end, page, setUrlSearchParams])

  const { data: systems = [] } = useQuery<SystemDto[]>({
    queryKey: ['systems-history'],
    queryFn: getSystems,
  })

  const { data: executionsResponse, isLoading } = useQuery({
    queryKey: ['executions-history', systemId, testType, status, search, dateRange.start, dateRange.end, page, pageSize],
    queryFn: () => getExecutions({
      systemId,
      testType: testType || undefined,
      status: status || undefined,
      search: search || undefined,
      startDate: dateRange.start,
      endDate: dateRange.end,
      page,
      pageSize,
    }),
  })

  const executions: ExecutionHistoryItem[] = executionsResponse?.items || []
  const totalPages = executionsResponse?.totalPages || 0
  const totalCount = executionsResponse?.totalCount || 0
  const successCount = executionsResponse?.successCount || 0
  const failedCount = executionsResponse?.failedCount || 0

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

  const getStatusIcon = (status: string) => {
    switch (status) {
      case 'Pending': return <Clock className="w-5 h-5 text-gray-400" />
      case 'Running': return <Loader className="w-5 h-5 text-blue-500 animate-spin" />
      case 'Success': return <CheckCircle className="w-5 h-5 text-green-500" />
      case 'Failed': return <XCircle className="w-5 h-5 text-red-500" />
      default: return null
    }
  }

  const getStatusText = (status: string) => {
    switch (status) {
      case 'Pending': return 'Pendente'
      case 'Running': return 'Executando'
      case 'Success': return 'Sucesso'
      case 'Failed': return 'Falhou'
      default: return status || 'Desconhecido'
    }
  }

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Pending': return 'bg-gray-100 text-gray-800'
      case 'Running': return 'bg-blue-100 text-blue-800'
      case 'Success': return 'bg-green-100 text-green-800'
      case 'Failed': return 'bg-red-100 text-red-800'
      default: return 'bg-gray-100 text-gray-800'
    }
  }

  const clearFilters = () => {
    setSystemId(undefined)
    setTestType('')
    setStatus('')
    setSearch('')
    setDateRange({
      start: defaultStart,
      end: defaultEnd
    })
    setPage(1)
  }

  const downloadCsv = (rows: ExecutionHistoryItem[]) => {
    const header = ['ID', 'TestCaseId', 'TestCaseName', 'SystemName', 'TestType', 'Status', 'StartedAt', 'FinishedAt', 'DurationSec', 'TotalSteps', 'SuccessfulSteps', 'ErrorMessage']

    const escapeCsv = (value: unknown) => {
      const text = String(value ?? '')
      if (text.includes('"') || text.includes(',') || text.includes('\n')) {
        return `"${text.replaceAll('"', '""')}"`
      }
      return text
    }

    const lines = [
      header.join(','),
      ...rows.map((row) => [
        row.id,
        row.testCaseId,
        row.testCaseName,
        row.systemName,
        row.testType,
        row.status,
        row.startedAt,
        row.finishedAt || '',
        row.duration.toFixed(2),
        row.totalSteps,
        row.successfulSteps,
        row.errorMessage || ''
      ].map(escapeCsv).join(','))
    ]

    const content = lines.join('\n')
    const blob = new Blob([content], { type: 'text/csv;charset=utf-8;' })
    const url = URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = `historico-execucoes-${format(new Date(), 'yyyyMMdd-HHmmss')}.csv`
    document.body.appendChild(link)
    link.click()
    link.remove()
    URL.revokeObjectURL(url)
  }

  const handleExportCsv = async () => {
    if (totalCount === 0) return

    try {
      setIsExporting(true)
      const exportPageSize = 100
      const pages = Math.max(1, Math.ceil(totalCount / exportPageSize))
      const rows: ExecutionHistoryItem[] = []

      for (let current = 1; current <= pages; current++) {
        const response = await getExecutions({
          systemId,
          testType: testType || undefined,
          status: status || undefined,
          search: search || undefined,
          startDate: dateRange.start,
          endDate: dateRange.end,
          page: current,
          pageSize: exportPageSize,
        })

        rows.push(...response.items)
      }

      downloadCsv(rows)
    } finally {
      setIsExporting(false)
    }
  }

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <Loader className="w-8 h-8 text-blue-600 animate-spin" />
      </div>
    )
  }

  const successRate = totalCount > 0 ? Math.round((successCount / totalCount) * 100) : 0;

  return (
    <div>
      <div className="mb-6">
        <div className="flex items-center justify-between gap-3">
          <div>
            <h1 className="text-3xl font-bold text-gray-900">Histórico de Execuções</h1>
            <p className="mt-2 text-gray-600">
              Visualize todas as execuções de testes realizadas
            </p>
          </div>

          <button
            type="button"
            onClick={handleExportCsv}
            disabled={isExporting || totalCount === 0}
            className="inline-flex items-center gap-2 rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-60"
          >
            <Download className="h-4 w-4" />
            {isExporting ? 'Exportando...' : 'Exportar CSV'}
          </button>
        </div>
      </div>

      <div className="bg-white rounded-lg shadow border border-gray-200 overflow-hidden mb-6">
        <button
          type="button"
          onClick={() => setFiltersExpanded((current) => !current)}
          className="flex w-full items-center justify-between px-4 py-3 text-left hover:bg-gray-50"
          aria-expanded={filtersExpanded}
        >
          <div className="flex items-center gap-2">
            <Filter className="h-5 w-5 text-gray-500" />
            <span className="font-medium text-gray-700">Filtros</span>
          </div>
          <div className="flex items-center gap-2 text-sm text-gray-600">
            {filtersExpanded ? (
              <ChevronUp className="h-5 w-5 text-gray-500" />
            ) : (
              <ChevronDown className="h-5 w-5 text-gray-500" />
            )}
          </div>
        </button>

        {filtersExpanded && (
          <div className="border-t border-gray-200 p-4">
            <div className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-4">
              <div>
                <label className="mb-1 block text-sm text-gray-600">Busca textual</label>
                <div className="relative">
                  <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
                  <input
                    type="text"
                    value={search}
                    onChange={(e) => setSearch(e.target.value)}
                    placeholder="Test case, sistema, tipo ou erro"
                    className="w-full border border-gray-300 rounded-md py-2 pl-9 pr-3 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
              </div>

              <div>
                <label className="mb-1 block text-sm text-gray-600">Sistema</label>
                <select
                  value={systemId ?? ''}
                  onChange={(e) => setSystemId(e.target.value ? Number(e.target.value) : undefined)}
                  className="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                >
                  <option value="">Todos os Sistemas</option>
                  {systems.map((system) => (
                    <option key={system.id} value={system.id}>
                      {system.name}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label className="mb-1 block text-sm text-gray-600">Tipo</label>
                <select
                  value={testType}
                  onChange={(e) => setTestType(e.target.value)}
                  className="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                >
                  <option value="">Todos os Tipos</option>
                  <option value="UI">UI</option>
                  <option value="API">API</option>
                </select>
              </div>

              <div>
                <label className="mb-1 block text-sm text-gray-600">Status</label>
                <select
                  value={status}
                  onChange={(e) => setStatus(e.target.value)}
                  className="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                >
                  <option value="">Todos os Status</option>
                  <option value="Success">Sucesso</option>
                  <option value="Failed">Falha</option>
                  <option value="Running">Executando</option>
                  <option value="Pending">Pendente</option>
                </select>
              </div>

              <div className="grid grid-cols-2 gap-2">
                <div>
                  <label className="mb-1 block text-sm text-gray-600">De</label>
                  <input
                    type="date"
                    value={dateRange.start || ''}
                    onChange={(e) => setDateRange({ ...dateRange, start: e.target.value })}
                    className="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
                <div>
                  <label className="mb-1 block text-sm text-gray-600">Até</label>
                  <input
                    type="date"
                    value={dateRange.end || ''}
                    onChange={(e) => setDateRange({ ...dateRange, end: e.target.value })}
                    className="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
              </div>

              <div className="xl:col-span-4 flex justify-end">
                <button
                  type="button"
                  onClick={clearFilters}
                  className="inline-flex items-center gap-2 rounded-md border border-gray-300 px-3 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50"
                >
                  <RotateCcw className="h-4 w-4" />
                  Limpar filtros
                </button>
              </div>
            </div>
          </div>
        )}
      </div>

      <div className="grid grid-cols-1 md:grid-cols-4 gap-4 mb-6">
        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <PlayCircle className="w-8 h-8 text-blue-500" />
            <div>
              <p className="text-sm text-gray-600">Total de Execuções</p>
              <p className="text-2xl font-bold text-gray-900">{totalCount}</p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <CheckCircle className="w-8 h-8 text-green-500" />
            <div>
              <p className="text-sm text-gray-600">Sucessos</p>
              <p className="text-2xl font-bold text-gray-900">{successCount}</p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <XCircle className="w-8 h-8 text-red-500" />
            <div>
              <p className="text-sm text-gray-600">Falhas</p>
              <p className="text-2xl font-bold text-gray-900">{failedCount}</p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-4 border border-gray-200">
          <div className="flex items-center gap-3">
            <Calendar className="w-8 h-8 text-indigo-500" />
            <div>
              <p className="text-sm text-gray-600">Taxa de Sucesso</p>
              <p className="text-2xl font-bold text-gray-900">{successRate}%</p>
            </div>
          </div>
        </div>
      </div>

      {executions.length === 0 ? (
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
                  Sistema
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Tipo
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
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Conclusão
                </th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {executions.map((execution) => (
                <tr key={execution.id} className="hover:bg-gray-50">
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="text-sm font-medium text-gray-900">{execution.testCaseName}</div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {execution.systemName}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    <span className={`inline-flex items-center px-2 py-1 text-xs font-medium rounded-full ${execution.testType === 'API' ? 'bg-amber-100 text-amber-800' : 'bg-sky-100 text-sky-800'}`}>
                      {execution.testType}
                    </span>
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
                    {formatDateTime(execution.startedAt)}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {execution.duration > 0 ? `${execution.duration.toFixed(0)}s` : '-'}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="flex items-center gap-2">
                      <span className="text-sm text-gray-900">
                        {execution.successfulSteps} / {execution.totalSteps}
                      </span>
                      <span className="text-xs text-gray-500">aprovados</span>
                    </div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {execution.finishedAt ? formatDateTime(execution.finishedAt) : '-'}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          <div className="flex items-center justify-between gap-3 border-t border-gray-200 bg-gray-50 px-6 py-4">
            <div className="text-sm text-gray-600">
              Página {page} de {Math.max(totalPages, 1)} — {totalCount} execuções
            </div>
            <div className="flex items-center gap-2">
              <button
                type="button"
                onClick={() => setPage((currentPage) => Math.max(currentPage - 1, 1))}
                disabled={page <= 1}
                className="inline-flex items-center gap-1 rounded-md border border-gray-300 px-3 py-2 text-sm font-medium text-gray-700 disabled:cursor-not-allowed disabled:opacity-50 hover:bg-white"
              >
                <ChevronLeft className="h-4 w-4" />
                Anterior
              </button>
              <button
                type="button"
                onClick={() => setPage((currentPage) => Math.min(currentPage + 1, Math.max(totalPages, 1)))}
                disabled={page >= totalPages}
                className="inline-flex items-center gap-1 rounded-md border border-gray-300 px-3 py-2 text-sm font-medium text-gray-700 disabled:cursor-not-allowed disabled:opacity-50 hover:bg-white"
              >
                Próxima
                <ChevronRight className="h-4 w-4" />
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
