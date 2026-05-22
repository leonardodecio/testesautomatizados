import { useState } from 'react';
import { Plus, Server, Edit, Trash2, Power, PowerOff, Search, FileText, TestTube } from 'lucide-react';
import { Link } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import * as systemApi from '../services/systemApi';
import type { System } from '../services/systemApi';

export default function SystemList() {
  const [searchTerm, setSearchTerm] = useState('');
  const [filterStatus, setFilterStatus] = useState<'all' | 'active' | 'inactive'>('all');
  const queryClient = useQueryClient();

  const { data: systems, isLoading } = useQuery<System[]>({
    queryKey: ['systems'],
    queryFn: systemApi.getAll,
  });

  const deleteMutation = useMutation({
    mutationFn: systemApi.remove,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['systems'] });
      alert('Sistema excluído com sucesso!');
    },
    onError: (error: any) => {
      alert(`Erro ao excluir sistema: ${error.response?.data?.message || error.message}`);
    },
  });

  const toggleStatusMutation = useMutation({
    mutationFn: ({ id, isActive }: { id: number; isActive: boolean }) =>
      isActive ? systemApi.deactivate(id) : systemApi.activate(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['systems'] });
    },
    onError: (error: any) => {
      alert(`Erro ao alterar status: ${error.response?.data?.message || error.message}`);
    },
  });

  const handleDelete = (system: System) => {
    if (system.testCaseCount > 0 || system.pageObjectCount > 0) {
      alert(
        `Não é possível excluir este sistema pois possui ${system.testCaseCount} test case(s) e ${system.pageObjectCount} page object(s) associados.`
      );
      return;
    }

    if (window.confirm(`Tem certeza que deseja excluir o sistema "${system.name}"?`)) {
      deleteMutation.mutate(system.id);
    }
  };

  const handleToggleStatus = (system: System) => {
    toggleStatusMutation.mutate({ id: system.id, isActive: system.isActive });
  };

  // Filtrar sistemas
  const filteredSystems = systems?.filter((system) => {
    const matchesSearch =
      system.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
      system.description.toLowerCase().includes(searchTerm.toLowerCase()) ||
      system.environment?.toLowerCase().includes(searchTerm.toLowerCase());

    const matchesStatus =
      filterStatus === 'all' ||
      (filterStatus === 'active' && system.isActive) ||
      (filterStatus === 'inactive' && !system.isActive);

    return matchesSearch && matchesStatus;
  }) || [];

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="spinner"></div>
        <span className="ml-3 text-slate-600">Carregando sistemas...</span>
      </div>
    );
  }

  return (
    <div>
      <div className="mb-8">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold text-gray-900">Gestão de Sistemas</h1>
            <p className="mt-2 text-gray-600">
              Gerencie os sistemas/aplicações que serão testados
            </p>
          </div>
          <Link
            to="/systems/new"
            className="bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700 flex items-center gap-2 shadow-md"
          >
            <Plus className="h-5 w-5" />
            Novo Sistema
          </Link>
        </div>
      </div>

      {/* Filtros e Busca */}
      <div className="bg-white rounded-lg shadow border border-gray-200 p-4 mb-6">
        <div className="flex items-center gap-4 flex-wrap">
          <div className="flex-1 min-w-[300px]">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-5 w-5 text-gray-400" />
              <input
                type="text"
                placeholder="Buscar por nome, descrição ou ambiente..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>
          </div>

          <div className="flex gap-2">
            <button
              onClick={() => setFilterStatus('all')}
              className={`px-4 py-2 rounded-lg border ${
                filterStatus === 'all'
                  ? 'bg-blue-100 border-blue-500 text-blue-700'
                  : 'bg-white border-gray-300 text-gray-700 hover:bg-gray-50'
              }`}
            >
              Todos ({systems?.length || 0})
            </button>
            <button
              onClick={() => setFilterStatus('active')}
              className={`px-4 py-2 rounded-lg border ${
                filterStatus === 'active'
                  ? 'bg-green-100 border-green-500 text-green-700'
                  : 'bg-white border-gray-300 text-gray-700 hover:bg-gray-50'
              }`}
            >
              Ativos ({systems?.filter((s) => s.isActive).length || 0})
            </button>
            <button
              onClick={() => setFilterStatus('inactive')}
              className={`px-4 py-2 rounded-lg border ${
                filterStatus === 'inactive'
                  ? 'bg-gray-100 border-gray-500 text-gray-700'
                  : 'bg-white border-gray-300 text-gray-700 hover:bg-gray-50'
              }`}
            >
              Inativos ({systems?.filter((s) => !s.isActive).length || 0})
            </button>
          </div>
        </div>
      </div>

      {/* Lista de Sistemas */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {filteredSystems.map((system) => (
          <div
            key={system.id}
            className="bg-white rounded-lg shadow border border-gray-200 hover:shadow-lg transition-shadow"
          >
            <div className="p-6">
              <div className="flex items-start justify-between mb-4">
                <div className="flex items-center gap-3">
                  <div className={`p-2 rounded-lg ${system.isActive ? 'bg-green-100' : 'bg-gray-100'}`}>
                    <Server className={`h-6 w-6 ${system.isActive ? 'text-green-600' : 'text-gray-400'}`} />
                  </div>
                  <div>
                    <h3 className="text-lg font-semibold text-gray-900">{system.name}</h3>
                    {system.environment && (
                      <span className="inline-block px-2 py-0.5 text-xs font-medium bg-blue-100 text-blue-800 rounded mt-1">
                        {system.environment}
                      </span>
                    )}
                  </div>
                </div>
                <span
                  className={`px-2 py-1 text-xs font-medium rounded ${
                    system.isActive
                      ? 'bg-green-100 text-green-800'
                      : 'bg-gray-100 text-gray-600'
                  }`}
                >
                  {system.isActive ? 'Ativo' : 'Inativo'}
                </span>
              </div>

              <p className="text-sm text-gray-600 mb-4 line-clamp-2 min-h-[40px]">
                {system.description || 'Sem descrição'}
              </p>

              {system.baseUrl && (
                <div className="mb-4 text-sm text-gray-500 truncate">
                  🌐 {system.baseUrl}
                </div>
              )}

              <div className="flex items-center gap-4 mb-4 text-sm">
                <div className="flex items-center gap-1 text-gray-600">
                  <TestTube className="h-4 w-4" />
                  <span>{system.testCaseCount} testes</span>
                </div>
                <div className="flex items-center gap-1 text-gray-600">
                  <FileText className="h-4 w-4" />
                  <span>{system.pageObjectCount} page objects</span>
                </div>
              </div>

              <div className="flex gap-2 pt-4 border-t border-gray-200">
                <Link
                  to={`/systems/${system.id}/edit`}
                  className="flex-1 flex items-center justify-center gap-2 px-3 py-2 border border-gray-300 rounded-lg hover:bg-gray-50 text-sm font-medium text-gray-700"
                >
                  <Edit className="h-4 w-4" />
                  Editar
                </Link>
                <button
                  onClick={() => handleToggleStatus(system)}
                  className={`flex items-center justify-center gap-2 px-3 py-2 border rounded-lg text-sm font-medium ${
                    system.isActive
                      ? 'border-yellow-300 text-yellow-700 hover:bg-yellow-50'
                      : 'border-green-300 text-green-700 hover:bg-green-50'
                  }`}
                  title={system.isActive ? 'Desativar' : 'Ativar'}
                >
                  {system.isActive ? (
                    <PowerOff className="h-4 w-4" />
                  ) : (
                    <Power className="h-4 w-4" />
                  )}
                </button>
                <button
                  onClick={() => handleDelete(system)}
                  disabled={system.testCaseCount > 0 || system.pageObjectCount > 0}
                  className={`flex items-center justify-center gap-2 px-3 py-2 border rounded-lg text-sm font-medium ${
                    system.testCaseCount > 0 || system.pageObjectCount > 0
                      ? 'border-gray-200 text-gray-400 cursor-not-allowed'
                      : 'border-red-300 text-red-700 hover:bg-red-50'
                  }`}
                  title={
                    system.testCaseCount > 0 || system.pageObjectCount > 0
                      ? 'Não é possível excluir sistema com test cases ou page objects'
                      : 'Excluir sistema'
                  }
                >
                  <Trash2 className="h-4 w-4" />
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {filteredSystems.length === 0 && (
        <div className="text-center py-12 bg-white rounded-lg shadow border border-gray-200">
          <Server className="h-12 w-12 text-gray-400 mx-auto mb-4" />
          <h3 className="text-lg font-medium text-gray-900 mb-2">Nenhum sistema encontrado</h3>
          <p className="text-gray-600 mb-4">
            {searchTerm || filterStatus !== 'all'
              ? 'Tente ajustar os filtros de busca'
              : 'Comece criando seu primeiro sistema'}
          </p>
          {!searchTerm && filterStatus === 'all' && (
            <Link
              to="/systems/new"
              className="inline-flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700 shadow-md"
            >
              <Plus className="h-5 w-5" />
              Criar Primeiro Sistema
            </Link>
          )}
        </div>
      )}
    </div>
  );
}
