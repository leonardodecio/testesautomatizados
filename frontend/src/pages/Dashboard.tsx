import { useEffect, useState } from 'react';
import { Play, Plus, TrendingUp, AlertCircle, CheckCircle, XCircle, Clock, Filter, Calendar, ChevronDown, ChevronUp } from 'lucide-react';
import { Link, useSearchParams } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getStatistics, getSystems, type DashboardStatistics } from '../services/dashboardApi';
import { AreaChart, Area, BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, LineChart, Line } from 'recharts';
import { format, subDays } from 'date-fns';

export default function Dashboard() {
  const [urlSearchParams, setUrlSearchParams] = useSearchParams();
  const defaultStart = format(subDays(new Date(), 30), 'yyyy-MM-dd');
  const defaultEnd = format(new Date(), 'yyyy-MM-dd');

  const initialSystemId = urlSearchParams.get('systemId');

  const [filtersExpanded, setFiltersExpanded] = useState(true);
  const [systemFilter, setSystemFilter] = useState<number | undefined>(initialSystemId ? Number(initialSystemId) : undefined);
  const [testTypeFilter, setTestTypeFilter] = useState<string>(urlSearchParams.get('testType') || '');
  const [statusFilter, setStatusFilter] = useState<string>(urlSearchParams.get('status') || '');
  const [dateRange, setDateRange] = useState<{ start?: string; end?: string }>({
    start: urlSearchParams.get('startDate') || defaultStart,
    end: urlSearchParams.get('endDate') || defaultEnd
  });

  useEffect(() => {
    const params = new URLSearchParams();

    if (systemFilter) params.set('systemId', String(systemFilter));
    if (testTypeFilter) params.set('testType', testTypeFilter);
    if (statusFilter) params.set('status', statusFilter);
    if (dateRange.start) params.set('startDate', dateRange.start);
    if (dateRange.end) params.set('endDate', dateRange.end);

    setUrlSearchParams(params, { replace: true });
  }, [systemFilter, testTypeFilter, statusFilter, dateRange.start, dateRange.end, setUrlSearchParams]);

  const { data: systems } = useQuery({
    queryKey: ['systems'],
    queryFn: getSystems,
  });

  const { data: stats, isLoading } = useQuery<DashboardStatistics>({
    queryKey: ['dashboard-stats', systemFilter, testTypeFilter, statusFilter, dateRange.start, dateRange.end],
    queryFn: () => getStatistics(
      systemFilter,
      testTypeFilter || undefined,
      statusFilter || undefined,
      dateRange.start,
      dateRange.end
    ),
    refetchInterval: 30000,
  });

  const clearFilters = () => {
    setSystemFilter(undefined);
    setTestTypeFilter('');
    setStatusFilter('');
    setDateRange({
      start: defaultStart,
      end: defaultEnd
    });
  };

  if (isLoading || !stats) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="spinner"></div>
        <span className="ml-3 text-slate-600">Carregando estatísticas...</span>
      </div>
    );
  }

  const mainStats = [
    {
      name: 'Total de Testes',
      value: stats.totalTests.toString(),
      icon: Play,
      color: 'bg-blue-500',
      textColor: 'text-blue-600',
      bgLight: 'bg-blue-50'
    },
    {
      name: 'Testes Ativos',
      value: stats.activeTests.toString(),
      icon: CheckCircle,
      color: 'bg-green-500',
      textColor: 'text-green-600',
      bgLight: 'bg-green-50'
    },
    {
      name: 'Testes UI',
      value: stats.uiTests.toString(),
      icon: Play,
      color: 'bg-sky-500',
      textColor: 'text-sky-600',
      bgLight: 'bg-sky-50'
    },
    {
      name: 'Testes API',
      value: stats.apiTests.toString(),
      icon: Play,
      color: 'bg-amber-500',
      textColor: 'text-amber-600',
      bgLight: 'bg-amber-50'
    },
    {
      name: 'Execuções Hoje',
      value: stats.executionsToday.toString(),
      icon: Clock,
      color: 'bg-purple-500',
      textColor: 'text-purple-600',
      bgLight: 'bg-purple-50'
    },
    {
      name: 'Taxa de Sucesso',
      value: `${stats.successRate.toFixed(1)}%`,
      icon: TrendingUp,
      color: stats.successRate >= 80 ? 'bg-green-500' : stats.successRate >= 60 ? 'bg-yellow-500' : 'bg-red-500',
      textColor: stats.successRate >= 80 ? 'text-green-600' : stats.successRate >= 60 ? 'text-yellow-600' : 'text-red-600',
      bgLight: stats.successRate >= 80 ? 'bg-green-50' : stats.successRate >= 60 ? 'bg-yellow-50' : 'bg-red-50'
    },
  ];

  return (
    <div className="space-y-6">
      <div className="mb-8">
        <h1 className="text-3xl font-bold text-gray-900">Dashboard</h1>
        <p className="mt-2 text-gray-600">
          Visão geral da plataforma de automação de testes
        </p>
      </div>

      {/* Filtros */}
      <div className="bg-white rounded-lg shadow border border-gray-200 p-4">
        <div className="flex items-center gap-4 flex-wrap">
          <div className="flex items-center gap-2">
            <Filter className="h-5 w-5 text-gray-500" />
            <span className="font-medium text-gray-700">Filtros:</span>
          </div>
          
          <div className="flex items-center gap-2">
            <label className="text-sm text-gray-600">Sistema:</label>
            <select
              value={systemFilter || ''}
              onChange={(e) => setSystemFilter(e.target.value ? Number(e.target.value) : undefined)}
              className="border border-gray-300 rounded-md px-3 py-1.5 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              <option value="">Todos os Sistemas</option>
              {systems?.map((system) => (
                <option key={system.id} value={system.id}>
                  {system.name}
                </option>
              ))}
            </select>
          </div>

          <div className="flex items-center gap-2">
            <label className="text-sm text-gray-600">Tipo:</label>
            <select
              value={testTypeFilter}
              onChange={(e) => setTestTypeFilter(e.target.value)}
              className="border border-gray-300 rounded-md px-3 py-1.5 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              <option value="">Todos</option>
              <option value="UI">UI</option>
              <option value="API">API</option>
            </select>
          </div>

          <div className="flex items-center gap-2">
            <label className="text-sm text-gray-600">Status:</label>
            <select
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value)}
              className="border border-gray-300 rounded-md px-3 py-1.5 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              <option value="">Todos</option>
              <option value="Success">Sucesso</option>
              <option value="Failed">Falha</option>
              <option value="Running">Executando</option>
              <option value="Pending">Pendente</option>
            </select>
          </div>

          <div className="flex items-center gap-2">
            <Calendar className="h-4 w-4 text-gray-500" />
            <label className="text-sm text-gray-600">De:</label>
            <input
              type="date"
              value={dateRange.start || ''}
              onChange={(e) => setDateRange({ ...dateRange, start: e.target.value })}
              className="border border-gray-300 rounded-md px-3 py-1.5 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
            <label className="text-sm text-gray-600">Até:</label>
            <input
              type="date"
              value={dateRange.end || ''}
              onChange={(e) => setDateRange({ ...dateRange, end: e.target.value })}
              className="border border-gray-300 rounded-md px-3 py-1.5 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>

          <button
            type="button"
            onClick={clearFilters}
            className="inline-flex items-center gap-2 rounded-md border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50"
          >
            Limpar filtros
          </button>
        </div>
      </div>

      {/* Cards de Estatísticas */}
      <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        {mainStats.map((stat) => {
          const Icon = stat.icon;
          return (
            <div
              key={stat.name}
              className="bg-white rounded-lg shadow border border-gray-200 p-6 hover:shadow-lg transition-shadow"
            >
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-sm font-medium text-gray-600">{stat.name}</p>
                  <p className={`mt-2 text-3xl font-semibold ${stat.textColor}`}>
                    {stat.value}
                  </p>
                </div>
                <div className={`${stat.color} p-3 rounded-lg`}>
                  <Icon className="h-6 w-6 text-white" />
                </div>
              </div>
            </div>
          );
        })}
      </div>

      {/* Resumo por tipo */}
      {stats.testTypeStatistics.length > 0 && (
        <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">
            Distribuição por Tipo de Teste
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {stats.testTypeStatistics.map((typeStat) => (
              <div key={typeStat.testType} className="rounded-lg border border-gray-200 p-4">
                <div className="flex items-center justify-between mb-3">
                  <h3 className="font-medium text-gray-900">{typeStat.testType}</h3>
                  <span className="text-xs font-semibold uppercase tracking-wide text-gray-500">
                    {typeStat.testType}
                  </span>
                </div>
                <div className="grid grid-cols-2 gap-3 text-sm">
                  <div>
                    <p className="text-gray-500">Testes</p>
                    <p className="font-semibold text-gray-900">{typeStat.totalTests}</p>
                  </div>
                  <div>
                    <p className="text-gray-500">Execuções</p>
                    <p className="font-semibold text-gray-900">{typeStat.totalExecutions}</p>
                  </div>
                  <div>
                    <p className="text-gray-500">Sucessos</p>
                    <p className="font-semibold text-green-600">{typeStat.successExecutions}</p>
                  </div>
                  <div>
                    <p className="text-gray-500">Falhas</p>
                    <p className="font-semibold text-red-600">{typeStat.failedExecutions}</p>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Gráficos */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Timeline de Execuções */}
        <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">
            Timeline de Execuções (últimos 7 dias)
          </h2>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={stats.timeline}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="date" />
              <YAxis />
              <Tooltip />
              <Legend />
              <Bar dataKey="success" fill="#10b981" name="Sucesso" />
              <Bar dataKey="failed" fill="#ef4444" name="Falha" />
            </BarChart>
          </ResponsiveContainer>
        </div>

        {/* Taxa de Sucesso */}
        <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">
            Evolução da Taxa de Sucesso
          </h2>
          <ResponsiveContainer width="100%" height={300}>
            <LineChart data={stats.timeline}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="date" />
              <YAxis domain={[0, 100]} />
              <Tooltip />
              <Legend />
              <Line 
                type="monotone" 
                dataKey="successRate" 
                stroke="#8b5cf6" 
                strokeWidth={2}
                name="Taxa de Sucesso (%)"
              />
            </LineChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* Execuções Recentes */}
      <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-lg font-semibold text-gray-900">
            Últimas Execuções
          </h2>
          <Link
            to="/executions"
            className="text-sm text-blue-600 hover:text-blue-700 font-medium"
          >
            Ver todas →
          </Link>
        </div>
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Test Case
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Tipo
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Status
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Data/Hora
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Duração
                </th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Ação
                </th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {stats.recentExecutions.map((execution) => (
                <tr key={execution.id} className="hover:bg-gray-50">
                  <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">
                    {execution.testCaseName}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${execution.testType === 'API' ? 'bg-amber-100 text-amber-800' : 'bg-sky-100 text-sky-800'}`}>
                      {execution.testType}
                    </span>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    {execution.status === 'Success' ? (
                      <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
                        <CheckCircle className="h-3 w-3 mr-1" />
                        Sucesso
                      </span>
                    ) : execution.status === 'Failed' ? (
                      <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-800">
                        <XCircle className="h-3 w-3 mr-1" />
                        Falha
                      </span>
                    ) : (
                      <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800">
                        <Clock className="h-3 w-3 mr-1" />
                        {execution.status}
                      </span>
                    )}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {new Date(execution.startedAt).toLocaleString('pt-BR')}
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                    {execution.duration.toFixed(2)}s
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm">
                    <Link
                      to={`/test-cases/${execution.testCaseId}/edit`}
                      className="text-blue-600 hover:text-blue-900"
                    >
                      Ver detalhes
                    </Link>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          {stats.recentExecutions.length === 0 && (
            <div className="text-center py-8 text-gray-500">
              Nenhuma execução recente encontrada
            </div>
          )}
        </div>
      </div>

      {/* Estatísticas por Sistema */}
      {stats.systemStatistics.length > 0 && (
        <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">
            Testes por Sistema
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {stats.systemStatistics.map((system) => (
              <div
                key={system.systemId}
                className="border border-gray-200 rounded-lg p-4 hover:border-blue-500 transition-colors"
              >
                <div className="flex items-center justify-between mb-2">
                  <h3 className="font-medium text-gray-900">{system.systemName}</h3>
                  <span className="text-sm text-gray-500">ID: {system.systemId}</span>
                </div>
                <div className="space-y-1">
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-600">Total:</span>
                    <span className="font-medium">{system.testCount}</span>
                  </div>
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-600">Ativos:</span>
                    <span className="font-medium text-green-600">{system.activeTestCount}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Quick Actions */}
      <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">
          Ações Rápidas
        </h2>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          <Link
            to="/test-cases/new"
            className="flex items-center gap-3 p-4 border-2 border-dashed border-gray-300 rounded-lg hover:border-blue-500 hover:bg-blue-50 transition-colors group"
          >
            <div className="bg-blue-100 p-2 rounded-lg group-hover:bg-blue-200">
              <Plus className="h-5 w-5 text-blue-600" />
            </div>
            <div>
              <p className="font-medium text-gray-900">Novo Test Case</p>
              <p className="text-sm text-gray-500">Criar caso de teste</p>
            </div>
          </Link>

          <Link
            to="/scenarios/new"
            className="flex items-center gap-3 p-4 border-2 border-dashed border-gray-300 rounded-lg hover:border-blue-500 hover:bg-blue-50 transition-colors group"
          >
            <div className="bg-purple-100 p-2 rounded-lg group-hover:bg-purple-200">
              <Plus className="h-5 w-5 text-purple-600" />
            </div>
            <div>
              <p className="font-medium text-gray-900">Novo Cenário</p>
              <p className="text-sm text-gray-500">Criar cenário de teste</p>
            </div>
          </Link>

          <Link
            to="/page-objects"
            className="flex items-center gap-3 p-4 border-2 border-dashed border-gray-300 rounded-lg hover:border-blue-500 hover:bg-blue-50 transition-colors group"
          >
            <div className="bg-green-100 p-2 rounded-lg group-hover:bg-green-200">
              <Plus className="h-5 w-5 text-green-600" />
            </div>
            <div>
              <p className="font-medium text-gray-900">Page Object</p>
              <p className="text-sm text-gray-500">Definir elementos</p>
            </div>
          </Link>
        </div>
      </div>

      {/* Getting Started - mostrar só se não houver testes */}
      {stats.totalTests === 0 && (
        <div className="bg-gradient-to-r from-blue-500 to-blue-600 rounded-lg shadow-lg p-8 text-white">
          <h2 className="text-2xl font-bold mb-4">Bem-vindo ao TAMP!</h2>
          <p className="text-blue-50 mb-6">
            Comece criando seus primeiros test cases ou defina page objects para seus sistemas.
          </p>
          <div className="flex gap-4">
            <Link
              to="/test-cases/new"
              className="bg-white text-blue-600 px-6 py-3 rounded-lg font-semibold hover:bg-blue-50 transition-colors"
            >
              Criar Primeiro Teste
            </Link>
            <Link
              to="/systems/new"
              className="border-2 border-white text-white px-6 py-3 rounded-lg font-semibold hover:bg-white hover:text-blue-600 transition-colors"
            >
              Definir Page Objects
            </Link>
          </div>
        </div>
      )}
    </div>
  );
}
