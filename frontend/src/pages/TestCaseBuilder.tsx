import { useState, useEffect } from 'react'
import { useForm } from 'react-hook-form'
import { useMutation, useQuery } from '@tanstack/react-query'
import { useNavigate, useParams } from 'react-router-dom'
import { Plus, Trash2, Play, Edit, HelpCircle, GripVertical } from 'lucide-react'
import { DndContext, closestCenter, KeyboardSensor, PointerSensor, useSensor, useSensors } from '@dnd-kit/core'
import type { DragEndEvent } from '@dnd-kit/core'
import { arrayMove, SortableContext, sortableKeyboardCoordinates, useSortable, verticalListSortingStrategy } from '@dnd-kit/sortable'
import { CSS } from '@dnd-kit/utilities'
import { testCaseApi, getActionTypes } from '../services/api'
import systemApi from '../services/systemApi'
import type { CreateTestCaseRequest, AddTestStepRequest } from '../types'
import ActionHelpModal from '../components/ActionHelpModal'
import ApiStepParameterForm, { isApiActionType } from '../components/ApiStepParameterForm'

// Componente para item individual drag-and-drop
function SortableStepItem({ step, index, isEditing, editFormData, actionTypes, onEdit, onSave, onCancel, onDelete, getActionTypeName, setEditFormData, setIsHelpModalOpen, setSelectedActionIdForHelp }: any) {
  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ id: step.id })

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1,
  }

  return (
    <div
      ref={setNodeRef}
      style={style}
      className="border border-gray-200 rounded-lg bg-white"
    >
      {isEditing ? (
        // Modo de edição
        <div className="p-4 space-y-3">
          <div className="flex items-center gap-2 mb-3">
            <span className="flex-shrink-0 w-8 h-8 bg-indigo-600 text-white rounded-full flex items-center justify-center text-sm font-semibold">
              {index + 1}
            </span>
            <span className="font-semibold text-gray-700">Editando Step</span>
          </div>
          
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Descrição</label>
            <input
              type="text"
              value={editFormData.description || ''}
              onChange={(e) => setEditFormData({ ...editFormData, description: e.target.value })}
              className="input"
              placeholder="Descrição do step"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Tipo de Ação</label>
            <div className="flex gap-2">
              <select
                value={editFormData.actionTypeId || 1}
                onChange={(e) => setEditFormData({ ...editFormData, actionTypeId: parseInt(e.target.value) })}
                className="input flex-1"
              >
                {actionTypes.map((actionType: any) => (
                  <option key={actionType.id} value={actionType.id}>
                    {actionType.name} - {actionType.description}
                  </option>
                ))}
              </select>
              <button
                type="button"
                onClick={() => {
                  setSelectedActionIdForHelp(editFormData.actionTypeId || 1)
                  setIsHelpModalOpen(true)
                }}
                className="flex-shrink-0 px-4 py-2 bg-indigo-100 text-indigo-700 rounded-lg hover:bg-indigo-200 transition-colors flex items-center gap-2 font-medium"
                title="Ver exemplos de sintaxe"
              >
                <HelpCircle className="w-5 h-5" />
                Exemplos
              </button>
            </div>
          </div>

          <div>
            {isApiActionType(editFormData.actionTypeId || 1) ? (
              <ApiStepParameterForm
                actionTypeId={editFormData.actionTypeId || 14}
                parametersJson={editFormData.parameters || '{}'}
                onChange={(json) => setEditFormData({ ...editFormData, parameters: json })}
              />
            ) : (
              <>
                <label className="block text-sm font-medium text-gray-700 mb-1">Parâmetros (JSON)</label>
                <textarea
                  value={editFormData.parameters || ''}
                  onChange={(e) => setEditFormData({ ...editFormData, parameters: e.target.value })}
                  className="input"
                  rows={3}
                  placeholder='{"key": "value"}'
                />
              </>
            )}
          </div>

          <div className="flex gap-2">
            <button
              onClick={onSave}
              className="btn-primary"
            >
              Salvar
            </button>
            <button
              onClick={onCancel}
              className="btn-secondary"
            >
              Cancelar
            </button>
          </div>
        </div>
      ) : (
        // Modo de visualização
        <div className="flex items-start gap-3 p-4">
          <button
            className="flex-shrink-0 cursor-grab active:cursor-grabbing text-gray-400 hover:text-gray-600 p-1 -ml-1"
            {...attributes}
            {...listeners}
          >
            <GripVertical className="h-5 w-5" />
          </button>
          <span className="flex-shrink-0 w-8 h-8 bg-indigo-600 text-white rounded-full flex items-center justify-center text-sm font-semibold">
            {index + 1}
          </span>
          <div className="flex-1">
            <p className="font-medium text-gray-900">
              {step.description || `Step ${index + 1}`}
            </p>
            <p className="text-sm text-gray-500 mt-1">
              <span className="font-semibold text-indigo-600">{getActionTypeName(step.actionTypeId)}</span>
              {step.parameters && (
                <span className="ml-2">
                  • {typeof step.parameters === 'string' ? step.parameters : JSON.stringify(step.parameters)}
                </span>
              )}
            </p>
          </div>
          <div className="flex gap-2">
            <button
              onClick={() => onEdit(step)}
              className="btn-icon text-blue-600 hover:bg-blue-50"
              title="Editar"
            >
              <Edit className="h-4 w-4" />
            </button>
            <button
              onClick={() => onDelete(step.id)}
              className="btn-icon text-red-600 hover:bg-red-50"
              title="Deletar"
            >
              <Trash2 className="h-4 w-4" />
            </button>
          </div>
        </div>
      )}
    </div>
  )
}

export default function TestCaseBuilder() {
  const navigate = useNavigate()
  const { id } = useParams()
  const isEditMode = !!id
  const [testCaseId, setTestCaseId] = useState<number | null>(id ? parseInt(id) : null)
  const [steps, setSteps] = useState<any[]>([])
  const [editingStepId, setEditingStepId] = useState<number | null>(null)
  const [editFormData, setEditFormData] = useState<any>({})
  const [actionTypes, setActionTypes] = useState<any[]>([])
  const [isHelpModalOpen, setIsHelpModalOpen] = useState(false)
  const [selectedActionIdForHelp, setSelectedActionIdForHelp] = useState<number | undefined>()
  const [isHeadless, setIsHeadless] = useState<boolean>(true)
  const [testType, setTestType] = useState<'UI' | 'API'>('UI')

  // Configurar sensores para drag-and-drop
  const sensors = useSensors(
    useSensor(PointerSensor),
    useSensor(KeyboardSensor, {
      coordinateGetter: sortableKeyboardCoordinates,
    })
  )

  const { register, handleSubmit, formState: { errors }, setValue } = useForm<CreateTestCaseRequest>()

  // Load systems for dropdown
  const { data: systems = [] } = useQuery({
    queryKey: ['systems'],
    queryFn: async () => {
      const data = await systemApi.getAll()
      return data || []
    },
  })

  // Load existing test case if editing
  const { data: existingTestCase } = useQuery({
    queryKey: ['testCase', id],
    queryFn: async () => {
      if (!id) return null
      const response = await testCaseApi.getById(parseInt(id))
      return response.data
    },
    enabled: isEditMode,
  })

  // Load test case data into form
  useEffect(() => {
    if (existingTestCase) {
      console.log('Existing test case loaded:', existingTestCase)
      console.log('Steps:', existingTestCase.steps)
      setValue('name', existingTestCase.name)
      setValue('description', existingTestCase.description)
      setValue('systemId', existingTestCase.systemId)
      setSteps(existingTestCase.steps || [])
      setTestCaseId(existingTestCase.id)
      setIsHeadless(existingTestCase.isHeadless)
      setTestType(existingTestCase.testType || 'UI')
    }
  }, [existingTestCase, setValue])

  const isApiCase = testType === 'API'
  const availableActionTypes = actionTypes.filter(at =>
    isApiCase ? at.id >= 14 && at.id <= 21 : at.id <= 13
  )

  // Debug: log steps state
  useEffect(() => {
    console.log('Current steps state:', steps)
  }, [steps])

  // Load action types
  useEffect(() => {
    getActionTypes().then(setActionTypes)
  }, [])

  const createTestCase = useMutation({
    mutationFn: (data: CreateTestCaseRequest) => testCaseApi.create(data),
    onSuccess: (response) => {
      console.log('Test case criado:', response.data)
      const newTestCaseId = response.data.id
      setTestCaseId(newTestCaseId)
      setSteps([]) // Inicializa steps vazios
      console.log('TestCaseId setado para:', newTestCaseId)
    },
    onError: (error: any) => {
      console.error('Erro ao criar test case:', error)
      alert('Erro ao criar test case: ' + (error.response?.data?.error || error.message))
    }
  })

  const addStep = useMutation({
    mutationFn: ({ id, data }: { id: number; data: AddTestStepRequest }) => {
      console.log('Adicionando step para testCaseId:', id, 'com dados:', data)
      return testCaseApi.addStep(id, data)
    },
    onSuccess: (response) => {
      console.log('Step adicionado, steps atualizados:', response.data.steps)
      setSteps(response.data.steps || [])
    },
    onError: (error: any) => {
      console.error('Erro ao adicionar step:', error)
      alert('Erro ao adicionar step: ' + (error.response?.data?.error || error.message))
    }
  })

  const onSubmit = (data: CreateTestCaseRequest) => {
    if (isEditMode) {
      // Em modo de edição, apenas mostra mensagem ou atualiza
      alert('Funcionalidade de atualização ainda não implementada')
    } else {
      // Modo de criação
      createTestCase.mutate({ ...data, testType })
    }
  }

  const handleAddStep = () => {
    console.log('handleAddStep chamado, testCaseId atual:', testCaseId)
    
    if (!testCaseId) {
      alert('Erro: Test Case ID não encontrado. Por favor, crie o test case primeiro.')
      return
    }
    
    const data: AddTestStepRequest = {
      actionTypeId: isApiCase ? 14 : 1,
    }
    
    console.log('Adicionando step com dados:', data)
    addStep.mutate({ id: testCaseId, data })
  }

  // Helper para obter nome da ação
  const getActionTypeName = (actionTypeId: number) => {
    const actionType = actionTypes.find(at => at.id === actionTypeId)
    return actionType ? actionType.name : `Action ${actionTypeId}`
  }

  const handleEditStep = (step: any) => {
    setEditingStepId(step.id)
    setEditFormData({
      description: step.description || '',
      actionTypeId: step.actionTypeId,
      parameters: typeof step.parameters === 'string' ? step.parameters : JSON.stringify(step.parameters || {})
    })
  }

  const handleSaveStep = async () => {
    if (!testCaseId || !editingStepId) return

    try {
      const response = await testCaseApi.updateStep(
        Number(testCaseId),
        editingStepId,
        {
          actionTypeId: editFormData.actionTypeId,
          elementId: null,
          parametersJson: editFormData.parameters,
          description: editFormData.description
        }
      )
      
      // Atualiza os steps localmente
      setSteps(response.data.steps || [])
      
      // Limpa o estado de edição
      setEditingStepId(null)
      setEditFormData({})
      
      alert('Step atualizado com sucesso!')
    } catch (error: any) {
      console.error('Erro ao atualizar step:', error)
      alert('Erro ao atualizar step: ' + (error.response?.data?.error || error.message))
    }
  }

  const handleCancelEdit = () => {
    setEditingStepId(null)
    setEditFormData({})
  }

  const handleDeleteStep = async (stepId: number) => {
    if (!testCaseId) return
    
    if (!confirm('Tem certeza que deseja deletar este step?')) return

    try {
      const response = await testCaseApi.deleteStep(Number(testCaseId), stepId)
      
      // Atualiza os steps localmente
      setSteps(response.data.steps || [])
      
      alert('Step deletado com sucesso!')
    } catch (error: any) {
      console.error('Erro ao deletar step:', error)
      alert('Erro ao deletar step: ' + (error.response?.data?.error || error.message))
    }
  }

  const handleToggleHeadless = async () => {
    if (!existingTestCase) return

    const newValue = !isHeadless
    setIsHeadless(newValue)

    try {
      // Atualiza via API
      await testCaseApi.update(existingTestCase.id, {
        name: existingTestCase.name,
        description: existingTestCase.description,
        isHeadless: newValue
      })
    } catch (error: any) {
      // Reverte em caso de erro
      setIsHeadless(!newValue)
      console.error('Erro ao atualizar modo de execução:', error)
      alert('Erro ao atualizar: ' + (error.response?.data?.error || error.message))
    }
  }

  const handleDragEnd = async (event: DragEndEvent) => {
    const { active, over } = event

    if (!over || active.id === over.id) {
      return
    }

    const oldIndex = steps.findIndex((step) => step.id === active.id)
    const newIndex = steps.findIndex((step) => step.id === over.id)

    if (oldIndex === -1 || newIndex === -1) {
      return
    }

    // Atualiza localmente primeiro para feedback imediato
    const newSteps = arrayMove(steps, oldIndex, newIndex)
    setSteps(newSteps)

    // Envia para o backend
    if (!testCaseId) return

    try {
      // Cria array com IDs na nova ordem
      const stepIdsInOrder = newSteps.map(s => s.id)
      await testCaseApi.reorderSteps(testCaseId, stepIdsInOrder)
    } catch (error: any) {
      console.error('Erro ao reordenar steps:', error)
      // Reverte a mudança local em caso de erro
      setSteps(steps)
      alert('Erro ao reordenar steps: ' + (error.response?.data?.error || error.message))
    }
  }

  return (
    <div className="max-w-4xl mx-auto">
      <h1 className="text-3xl font-bold text-gray-900 mb-8">
        {isEditMode ? 'Editar Test Case' : 'Novo Test Case'}
      </h1>

      {/* Formulário inicial - só mostra se não estiver editando e não tiver ID */}
      {!testCaseId && !isEditMode ? (
        <form onSubmit={handleSubmit(onSubmit)} className="bg-white rounded-lg shadow p-6">
          <div className="space-y-6">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">Tipo de Teste</label>
              <div className="grid grid-cols-2 gap-3">
                <button
                  type="button"
                  onClick={() => setTestType('UI')}
                  className={`px-4 py-2 rounded-lg border text-sm font-medium transition-colors ${
                    testType === 'UI'
                      ? 'bg-indigo-600 text-white border-indigo-600'
                      : 'bg-white text-gray-700 border-gray-300 hover:border-indigo-400'
                  }`}
                >
                  🖥️ Interface (UI)
                </button>
                <button
                  type="button"
                  onClick={() => setTestType('API')}
                  className={`px-4 py-2 rounded-lg border text-sm font-medium transition-colors ${
                    testType === 'API'
                      ? 'bg-emerald-600 text-white border-emerald-600'
                      : 'bg-white text-gray-700 border-gray-300 hover:border-emerald-400'
                  }`}
                >
                  🔌 API REST
                </button>
              </div>
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Nome do Test Case
              </label>
              <input
                {...register('name', { required: 'Nome é obrigatório' })}
                type="text"
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                placeholder="Ex: Login com credenciais válidas"
              />
              {errors.name && (
                <p className="mt-1 text-sm text-red-600">{errors.name.message}</p>
              )}
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Descrição
              </label>
              <textarea
                {...register('description', { required: 'Descrição é obrigatória' })}
                rows={3}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                placeholder="Descreva o que este teste valida..."
              />
              {errors.description && (
                <p className="mt-1 text-sm text-red-600">{errors.description.message}</p>
              )}
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Sistema
              </label>
              <select
                {...register('systemId', { required: 'Sistema é obrigatório', valueAsNumber: true })}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
              >
                <option value="">Selecione um sistema</option>
                {systems?.map((system) => (
                  <option key={system.id} value={system.id}>
                    {system.name} {system.environment ? `(${system.environment})` : ''}
                  </option>
                ))}
              </select>
              {errors.systemId && (
                <p className="mt-1 text-sm text-red-600">{errors.systemId.message}</p>
              )}
            </div>

            <div className="flex items-center gap-3 p-4 bg-gray-50 rounded-lg border border-gray-200">
              <input
                {...register('isHeadless')}
                type="checkbox"
                id="isHeadless"
                defaultChecked={true}
                className="w-5 h-5 text-indigo-600 border-gray-300 rounded focus:ring-2 focus:ring-indigo-500"
              />
              <div className="flex-1">
                <label htmlFor="isHeadless" className="text-sm font-medium text-gray-900 cursor-pointer">
                  Executar em modo Headless (sem interface visual)
                </label>
                <p className="text-xs text-gray-600 mt-1">
                  Headless: Execução mais rápida e leve (recomendado). Headed: Mostra o navegador durante a execução (útil para debug).
                </p>
              </div>
            </div>

            <button
              type="submit"
              disabled={createTestCase.isPending}
              className="w-full bg-blue-600 text-white px-6 py-3 rounded-lg font-semibold hover:bg-blue-700 disabled:opacity-50"
            >
              {createTestCase.isPending ? 'Criando...' : 'Criar Test Case'}
            </button>
          </div>
        </form>
      ) : (
        <div className="space-y-6">
          {/* Mensagem de sucesso - só mostra se acabou de criar */}
          {!isEditMode && (
            <div className="bg-green-50 border border-green-200 rounded-lg p-4">
              <p className="text-green-800 font-medium">
                ✓ Test Case criado com sucesso! ID: {testCaseId}
              </p>
              <p className="text-green-600 text-sm mt-1">
                Agora adicione os steps do teste.
              </p>
            </div>
          )}

          {/* Info do caso de teste em edição */}
          {isEditMode && existingTestCase && (
            <div className="bg-blue-50 border border-blue-200 rounded-lg p-4">
              <div className="flex items-start justify-between mb-3">
                <div className="flex-1">
                  <p className="text-blue-800 font-medium">{existingTestCase.name}</p>
                  <p className="text-blue-600 text-sm mt-1">{existingTestCase.description}</p>
                </div>
              </div>
              
              <div className="flex items-center gap-3 p-3 bg-white rounded-lg border border-blue-200">
                <input
                  type="checkbox"
                  id="headlessToggle"
                  checked={isHeadless}
                  onChange={handleToggleHeadless}
                  className="w-5 h-5 text-indigo-600 border-gray-300 rounded focus:ring-2 focus:ring-indigo-500"
                />
                <div className="flex-1">
                  <label htmlFor="headlessToggle" className="text-sm font-medium text-gray-900 cursor-pointer">
                    Executar em modo Headless (sem interface visual)
                  </label>
                  <p className="text-xs text-gray-600 mt-1">
                    {isHeadless 
                      ? '🚀 Headless: Execução rápida e leve (recomendado)' 
                      : '👁️ Headed: Mostra o navegador durante a execução (útil para debug)'}
                  </p>
                </div>
              </div>
            </div>
          )}

          <div className="bg-white rounded-lg shadow p-6">
            <div className="flex items-center justify-between mb-4">
              <h2 className="text-lg font-semibold text-gray-900">Steps do Teste</h2>
              <button
                onClick={handleAddStep}
                disabled={!testCaseId}
                className="flex items-center gap-2 bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700 shadow-md disabled:bg-gray-300 disabled:text-gray-500 disabled:cursor-not-allowed disabled:shadow-none"
                title={!testCaseId ? 'Crie o test case primeiro' : 'Adicionar novo step'}
              >
                <Plus className="h-4 w-4" />
                Adicionar Step
              </button>
            </div>

            {steps.length === 0 ? (
              <div className="text-center py-12 text-gray-500">
                <p className="font-medium">Nenhum step configurado</p>
                <p className="text-sm mt-2">
                  {testCaseId ? 'Clique em "Adicionar Step" acima para começar.' : 'Crie o test case primeiro.'}
                </p>
              </div>
            ) : (
              <DndContext
                sensors={sensors}
                collisionDetection={closestCenter}
                onDragEnd={handleDragEnd}
              >
                <SortableContext
                  items={steps.map(s => s.id)}
                  strategy={verticalListSortingStrategy}
                >
                  <div className="space-y-3">
                    {steps.map((step, index) => (
                      <SortableStepItem
                        key={step.id}
                        step={step}
                        index={index}
                        isEditing={editingStepId === step.id}
                        editFormData={editFormData}
                        actionTypes={availableActionTypes}
                        onEdit={handleEditStep}
                        onSave={handleSaveStep}
                        onCancel={handleCancelEdit}
                        onDelete={handleDeleteStep}
                        getActionTypeName={getActionTypeName}
                        setEditFormData={setEditFormData}
                        setIsHelpModalOpen={setIsHelpModalOpen}
                        setSelectedActionIdForHelp={setSelectedActionIdForHelp}
                      />
                    ))}
                  </div>
                </SortableContext>
              </DndContext>
            )}
          </div>

          <div className="flex gap-4">
            <button
              onClick={() => navigate('/test-cases')}
              className="flex-1 border-2 border-gray-300 text-gray-700 px-6 py-3 rounded-lg font-semibold hover:bg-gray-50"
            >
              Voltar
            </button>
            <button
              className="flex-1 bg-green-600 text-white px-6 py-3 rounded-lg font-semibold hover:bg-green-700 flex items-center justify-center gap-2"
            >
              <Play className="h-5 w-5" />
              Executar Teste
            </button>
          </div>
        </div>
      )}

      {/* Action Help Modal */}
      <ActionHelpModal
        isOpen={isHelpModalOpen}
        onClose={() => {
          setIsHelpModalOpen(false)
          setSelectedActionIdForHelp(undefined)
        }}
        selectedActionId={selectedActionIdForHelp}
      />
    </div>
  )
}
