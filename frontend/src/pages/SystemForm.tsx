import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { ArrowLeft, Save, Server } from 'lucide-react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import * as systemApi from '../services/systemApi';
import type { CreateSystemRequest, UpdateSystemRequest } from '../services/systemApi';

export default function SystemForm() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const isEditMode = !!id;

  const [formData, setFormData] = useState({
    name: '',
    description: '',
    baseUrl: '',
    environment: '',
  });

  const [errors, setErrors] = useState<Record<string, string>>({});

  // Buscar sistema se for edição
  const { data: system, isLoading } = useQuery({
    queryKey: ['systems', id],
    queryFn: () => systemApi.getById(Number(id)),
    enabled: isEditMode,
  });

  useEffect(() => {
    if (system) {
      setFormData({
        name: system.name,
        description: system.description,
        baseUrl: system.baseUrl || '',
        environment: system.environment || '',
      });
    }
  }, [system]);

  const createMutation = useMutation({
    mutationFn: (data: CreateSystemRequest) => systemApi.create(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['systems'] });
      alert('Sistema criado com sucesso!');
      navigate('/systems');
    },
    onError: (error: any) => {
      alert(`Erro ao criar sistema: ${error.response?.data?.message || error.message}`);
    },
  });

  const updateMutation = useMutation({
    mutationFn: (data: UpdateSystemRequest) => systemApi.update(Number(id), data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['systems'] });
      queryClient.invalidateQueries({ queryKey: ['systems', id] });
      alert('Sistema atualizado com sucesso!');
      navigate('/systems');
    },
    onError: (error: any) => {
      alert(`Erro ao atualizar sistema: ${error.response?.data?.message || error.message}`);
    },
  });

  const validate = () => {
    const newErrors: Record<string, string> = {};

    if (!formData.name.trim()) {
      newErrors.name = 'Nome é obrigatório';
    }

    if (formData.baseUrl && !formData.baseUrl.match(/^https?:\/\/.+/)) {
      newErrors.baseUrl = 'URL deve começar com http:// ou https://';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    if (!validate()) {
      return;
    }

    const data: CreateSystemRequest = {
      name: formData.name.trim(),
      description: formData.description.trim() || undefined,
      baseUrl: formData.baseUrl.trim() || undefined,
      environment: formData.environment.trim() || undefined,
    };

    if (isEditMode) {
      updateMutation.mutate(data);
    } else {
      createMutation.mutate(data);
    }
  };

  if (isEditMode && isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="spinner"></div>
        <span className="ml-3 text-slate-600">Carregando sistema...</span>
      </div>
    );
  }

  return (
    <div>
      <div className="mb-8">
        <button
          onClick={() => navigate('/systems')}
          className="flex items-center gap-2 text-gray-600 hover:text-gray-900 mb-4"
        >
          <ArrowLeft className="h-5 w-5" />
          Voltar para Sistemas
        </button>
        <div className="flex items-center gap-3">
          <div className="p-3 bg-blue-100 rounded-lg">
            <Server className="h-8 w-8 text-blue-600" />
          </div>
          <div>
            <h1 className="text-3xl font-bold text-gray-900">
              {isEditMode ? 'Editar Sistema' : 'Novo Sistema'}
            </h1>
            <p className="mt-1 text-gray-600">
              {isEditMode
                ? 'Atualize as informações do sistema'
                : 'Defina um novo sistema/aplicação para teste'}
            </p>
          </div>
        </div>
      </div>

      <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
        <form onSubmit={handleSubmit}>
          <div className="space-y-6">
            {/* Nome */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Nome do Sistema *
              </label>
              <input
                type="text"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                placeholder="Ex: CRM, E-commerce, Portal Administrativo"
                className={`w-full px-4 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 ${
                  errors.name ? 'border-red-500' : 'border-gray-300'
                }`}
              />
              {errors.name && <p className="mt-1 text-sm text-red-600">{errors.name}</p>}
            </div>

            {/* Descrição */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Descrição
              </label>
              <textarea
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                placeholder="Descreva o propósito e funcionalidades deste sistema..."
                rows={4}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
              <p className="mt-1 text-sm text-gray-500">
                Opcional. Ajuda a identificar rapidamente o sistema.
              </p>
            </div>

            {/* URL Base */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                URL Base
              </label>
              <input
                type="url"
                value={formData.baseUrl}
                onChange={(e) => setFormData({ ...formData, baseUrl: e.target.value })}
                placeholder="https://app.exemplo.com"
                className={`w-full px-4 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 ${
                  errors.baseUrl ? 'border-red-500' : 'border-gray-300'
                }`}
              />
              {errors.baseUrl && <p className="mt-1 text-sm text-red-600">{errors.baseUrl}</p>}
              <p className="mt-1 text-sm text-gray-500">
                Opcional. URL principal do sistema (útil para testes automatizados).
              </p>
            </div>

            {/* Ambiente */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Ambiente
              </label>
              <select
                value={formData.environment}
                onChange={(e) => setFormData({ ...formData, environment: e.target.value })}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              >
                <option value="">Selecione o ambiente (opcional)</option>
                <option value="DEV">Desenvolvimento (DEV)</option>
                <option value="QA">Quality Assurance (QA)</option>
                <option value="STAGING">Staging/Homologação</option>
                <option value="PROD">Produção (PROD)</option>
              </select>
              <p className="mt-1 text-sm text-gray-500">
                Opcional. Identifica o ambiente onde o sistema está rodando.
              </p>
            </div>
          </div>

          {/* Ações */}
          <div className="mt-8 flex gap-4">
            <button
              type="submit"
              disabled={createMutation.isPending || updateMutation.isPending}
              className="flex items-center gap-2 bg-blue-600 text-white px-6 py-2 rounded-lg hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              <Save className="h-5 w-5" />
              {createMutation.isPending || updateMutation.isPending
                ? 'Salvando...'
                : isEditMode
                ? 'Salvar Alterações'
                : 'Criar Sistema'}
            </button>
            <button
              type="button"
              onClick={() => navigate('/systems')}
              className="px-6 py-2 border border-gray-300 rounded-lg hover:bg-gray-50"
            >
              Cancelar
            </button>
          </div>
        </form>
      </div>

      {/* Info Box */}
      <div className="mt-6 bg-blue-50 border border-blue-200 rounded-lg p-4">
        <h3 className="font-medium text-blue-900 mb-2">💡 Dica</h3>
        <ul className="text-sm text-blue-800 space-y-1 list-disc list-inside">
          <li>Organize seus testes criando um sistema para cada aplicação</li>
          <li>Use nomes claros que identifiquem facilmente cada sistema</li>
          <li>A URL base pode ser usada como padrão inicial para testes</li>
          <li>Ambientes ajudam a separar testes de DEV, QA e Produção</li>
        </ul>
      </div>
    </div>
  );
}
