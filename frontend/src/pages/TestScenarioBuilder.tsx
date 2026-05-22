import { useState, useEffect } from 'react'
import { useNavigate, useParams, Link } from 'react-router-dom'
import { useQuery, useMutation } from '@tanstack/react-query'
import { testScenarioApi, testCaseApi } from '../services/api'
import { Save, ArrowLeft, X, GripVertical } from 'lucide-react'
import type { TestCase, TestScenario } from '../types'
import {
  DndContext,
  closestCenter,
  KeyboardSensor,
  PointerSensor,
  useSensor,
  useSensors,
  type DragEndEvent,
  type DragStartEvent,
  useDraggable,
  useDroppable,
  DragOverlay,
} from '@dnd-kit/core'
import {
  arrayMove,
  SortableContext,
  sortableKeyboardCoordinates,
  useSortable,
  verticalListSortingStrategy,
} from '@dnd-kit/sortable'
import { CSS } from '@dnd-kit/utilities'

interface SortableTestCaseProps {
  testCase: { testCaseId: number; testCaseName: string; executionOrder: number }
  onRemove: (id: number) => void
}

interface DraggableTestCaseProps {
  testCase: TestCase
}

function DraggableTestCase({ testCase }: DraggableTestCaseProps) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({
    id: `available-${testCase.id}`,
    data: { testCase },
  })

  const style = {
    transform: transform ? `translate3d(${transform.x}px, ${transform.y}px, 0)` : undefined,
    opacity: isDragging ? 0.5 : 1,
  }

  return (
    <li
      ref={setNodeRef}
      style={style}
      className="p-3 hover:bg-gray-50 border border-transparent hover:border-indigo-200 rounded transition-colors"
    >
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2 flex-1 min-w-0">
          <div
            {...attributes}
            {...listeners}
            className="cursor-grab active:cursor-grabbing touch-none p-1 -ml-1"
          >
            <GripVertical className="w-4 h-4 text-gray-400" />
          </div>
          <div className="flex-1 min-w-0">
            <Link
              to={`/test-cases/${testCase.id}/edit`}
              className="text-sm font-medium text-gray-900 hover:text-indigo-600 hover:underline truncate block"
            >
              {testCase.name}
            </Link>
            {testCase.description && (
              <p className="text-xs text-gray-500 truncate">{testCase.description}</p>
            )}
          </div>
        </div>
      </div>
    </li>
  )
}

interface DroppableSelectedAreaProps {
  children: React.ReactNode
}

function DroppableSelectedArea({ children }: DroppableSelectedAreaProps) {
  const { setNodeRef, isOver } = useDroppable({
    id: 'selected-droppable',
  })

  return (
    <div
      ref={setNodeRef}
      className={`border border-gray-300 rounded-md bg-gray-50 min-h-[400px] max-h-[600px] overflow-y-auto p-3 transition-colors ${
        isOver ? 'border-indigo-500 bg-indigo-50' : ''
      }`}
    >
      {children}
    </div>
  )
}

function SortableTestCase({ testCase, onRemove }: SortableTestCaseProps) {
  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ id: testCase.testCaseId })

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1,
  }

  return (
    <li
      ref={setNodeRef}
      style={style}
      className="p-3 bg-white border border-gray-200 rounded-md hover:border-indigo-300 transition-colors"
    >
      <div className="flex items-center gap-3">
        <div
          {...attributes}
          {...listeners}
          className="cursor-grab active:cursor-grabbing touch-none p-1 -ml-1"
        >
          <GripVertical className="w-5 h-5 text-gray-400" />
        </div>
        <span className="flex items-center justify-center w-6 h-6 rounded-full bg-indigo-100 text-indigo-800 font-medium text-xs">
          {testCase.executionOrder}
        </span>
        <Link
          to={`/test-cases/${testCase.testCaseId}/edit`}
          className="flex-1 text-sm text-gray-900 hover:text-indigo-600 hover:underline"
        >
          {testCase.testCaseName}
        </Link>
        <button
          type="button"
          onClick={() => onRemove(testCase.testCaseId)}
          className="text-red-600 hover:text-red-800 p-1"
        >
          <X className="w-4 h-4" />
        </button>
      </div>
    </li>
  )
}

export default function TestScenarioBuilder() {
  const { id } = useParams()
  const navigate = useNavigate()
  const isEditMode = !!id

  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [systemId] = useState(1) // TODO: Make this dynamic
  const [selectedTestCases, setSelectedTestCases] = useState<Array<{ testCaseId: number; testCaseName: string; executionOrder: number }>>([])
  const [availableFilter, setAvailableFilter] = useState('')
  const [activeTestCase, setActiveTestCase] = useState<TestCase | null>(null)

  const sensors = useSensors(
    useSensor(PointerSensor),
    useSensor(KeyboardSensor, {
      coordinateGetter: sortableKeyboardCoordinates,
    })
  )

  // Fetch existing scenario if editing
  const { data: scenario } = useQuery({
    queryKey: ['testScenario', id],
    queryFn: async () => {
      if (!id) return null
      const response = await testScenarioApi.getById(parseInt(id))
      return response.data
    },
    enabled: isEditMode,
  })

  // Fetch all test cases
  const { data: allTestCases = [] } = useQuery({
    queryKey: ['testCases'],
    queryFn: async () => {
      const response = await testCaseApi.getAll()
      return response.data
    },
  })

  // Initialize form with scenario data
  useEffect(() => {
    if (scenario) {
      setName(scenario.name)
      setDescription(scenario.description)
      setSelectedTestCases(scenario.testCases)
    }
  }, [scenario])

  // Filter available test cases (not yet added)
  const availableTestCases = allTestCases.filter(
    tc => !selectedTestCases.some(stc => stc.testCaseId === tc.id) &&
    (availableFilter === '' || tc.name.toLowerCase().includes(availableFilter.toLowerCase()))
  )

  const createMutation = useMutation({
    mutationFn: async () => {
      // Create scenario
      const createResponse = await testScenarioApi.create({ name, description, systemId })
      const scenarioId = createResponse.data.id

      // Add test cases in order
      for (const tc of selectedTestCases) {
        await testScenarioApi.addTestCase(scenarioId, {
          testCaseId: tc.testCaseId,
          executionOrder: tc.executionOrder,
        })
      }

      return scenarioId
    },
    onSuccess: () => {
      navigate('/scenarios')
    },
  })

  const updateMutation = useMutation({
    mutationFn: async () => {
      if (!id) return

      // Update basic info
      await testScenarioApi.update(parseInt(id), { name, description })

      // Get current scenario
      const currentScenario = await testScenarioApi.getById(parseInt(id))
      const currentTestCaseIds = currentScenario.data.testCases.map(tc => tc.testCaseId)
      const selectedTestCaseIds = selectedTestCases.map(tc => tc.testCaseId)

      // Remove test cases that are no longer selected
      for (const currentId of currentTestCaseIds) {
        if (!selectedTestCaseIds.includes(currentId)) {
          await testScenarioApi.removeTestCase(parseInt(id), currentId)
        }
      }

      // Add new test cases
      for (const tc of selectedTestCases) {
        if (!currentTestCaseIds.includes(tc.testCaseId)) {
          await testScenarioApi.addTestCase(parseInt(id), {
            testCaseId: tc.testCaseId,
            executionOrder: tc.executionOrder,
          })
        }
      }

      // Reorder all test cases
      const orderedIds = selectedTestCases.map(tc => tc.testCaseId)
      await testScenarioApi.reorderTestCases(parseInt(id), { orderedTestCaseIds: orderedIds })
    },
    onSuccess: () => {
      navigate('/scenarios')
    },
  })

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    if (isEditMode) {
      updateMutation.mutate()
    } else {
      createMutation.mutate()
    }
  }

  const removeTestCase = (testCaseId: number) => {
    const filtered = selectedTestCases.filter(tc => tc.testCaseId !== testCaseId)
    // Reorder after removal
    const reordered = filtered.map((tc, index) => ({
      ...tc,
      executionOrder: index + 1,
    }))
    setSelectedTestCases(reordered)
  }

  const handleDragStart = (event: DragStartEvent) => {
    if (String(event.active.id).startsWith('available-')) {
      const testCase = event.active.data.current?.testCase as TestCase
      setActiveTestCase(testCase)
    }
  }

  const handleDragEnd = (event: DragEndEvent) => {
    setActiveTestCase(null)
    const { active, over } = event

    if (!over) return

    // Check if dragging from available to selected
    if (String(active.id).startsWith('available-')) {
      const testCase = active.data.current?.testCase as TestCase
      if (testCase && (over.id === 'selected-droppable' || typeof over.id === 'number')) {
        // Add to selected
        const maxOrder = selectedTestCases.length > 0
          ? Math.max(...selectedTestCases.map(tc => tc.executionOrder))
          : 0

        const newTestCase = {
          testCaseId: testCase.id,
          testCaseName: testCase.name,
          executionOrder: maxOrder + 1,
        }

        // If dropped on a specific item, insert at that position
        if (typeof over.id === 'number') {
          const overIndex = selectedTestCases.findIndex((item) => item.testCaseId === over.id)
          const newList = [...selectedTestCases]
          newList.splice(overIndex, 0, newTestCase)
          // Renumber
          setSelectedTestCases(newList.map((tc, index) => ({
            ...tc,
            executionOrder: index + 1,
          })))
        } else {
          // Add to end
          setSelectedTestCases([...selectedTestCases, newTestCase])
        }
      }
    } else if (active.id !== over.id && typeof active.id === 'number' && typeof over.id === 'number') {
      // Reordering within selected list
      setSelectedTestCases((items) => {
        const oldIndex = items.findIndex((item) => item.testCaseId === active.id)
        const newIndex = items.findIndex((item) => item.testCaseId === over.id)

        const reordered = arrayMove(items, oldIndex, newIndex)
        // Renumber execution order
        return reordered.map((tc, index) => ({
          ...tc,
          executionOrder: index + 1,
        }))
      })
    }
  }

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div className="mb-8">
        <button
          onClick={() => navigate('/scenarios')}
          className="inline-flex items-center gap-2 text-gray-600 hover:text-gray-900"
        >
          <ArrowLeft className="w-5 h-5" />
          Voltar para Cenários
        </button>
      </div>

      <div className="bg-white shadow sm:rounded-lg">
        <div className="px-6 py-5 border-b border-gray-200">
          <h2 className="text-2xl font-bold text-gray-900">
            {isEditMode ? 'Editar Cenário' : 'Novo Cenário de Teste'}
          </h2>
        </div>

        <form onSubmit={handleSubmit} className="px-6 py-6 space-y-6">
          {/* Basic Info */}
          <div className="space-y-4">
            <div>
              <label htmlFor="name" className="block text-sm font-medium text-gray-700">
                Nome do Cenário *
              </label>
              <input
                type="text"
                id="name"
                required
                maxLength={200}
                value={name}
                onChange={(e) => setName(e.target.value)}
                className="mt-1 block w-full border border-gray-300 rounded-md shadow-sm py-2 px-3 focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"
                placeholder="Ex: Regressão Completa - Sistema XYZ"
              />
            </div>

            <div>
              <label htmlFor="description" className="block text-sm font-medium text-gray-700">
                Descrição
              </label>
              <textarea
                id="description"
                rows={3}
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                className="mt-1 block w-full border border-gray-300 rounded-md shadow-sm py-2 px-3 focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"
                placeholder="Descrição do que este cenário valida..."
              />
            </div>
          </div>

          {/* Test Cases Selection */}
          <DndContext
            sensors={sensors}
            collisionDetection={closestCenter}
            onDragStart={handleDragStart}
            onDragEnd={handleDragEnd}
          >
            <div className="border-t border-gray-200 pt-6">
              <h3 className="text-lg font-medium text-gray-900 mb-4">Casos de Teste</h3>

              <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
                {/* Selected Test Cases */}
                <div>
                  <h4 className="text-sm font-medium text-gray-700 mb-3">
                    Selecionados ({selectedTestCases.length})
                  </h4>
                  <DroppableSelectedArea>
                    {selectedTestCases.length === 0 ? (
                      <div className="flex items-center justify-center h-40 text-sm text-gray-500">
                        Arraste casos de teste para cá ou clique em "Adicionar"
                      </div>
                    ) : (
                      <SortableContext
                        items={selectedTestCases.map(tc => tc.testCaseId)}
                        strategy={verticalListSortingStrategy}
                      >
                        <ul className="space-y-2">
                          {selectedTestCases.map((tc) => (
                            <SortableTestCase
                              key={tc.testCaseId}
                              testCase={tc}
                              onRemove={removeTestCase}
                            />
                          ))}
                        </ul>
                      </SortableContext>
                    )}
                  </DroppableSelectedArea>
                </div>

                {/* Available Test Cases */}
                <div>
                  <h4 className="text-sm font-medium text-gray-700 mb-3">
                    Disponíveis ({availableTestCases.length})
                  </h4>
                  <div className="mb-3">
                    <input
                      type="text"
                      placeholder="Filtrar casos de teste..."
                      value={availableFilter}
                      onChange={(e) => setAvailableFilter(e.target.value)}
                      className="block w-full border border-gray-300 rounded-md shadow-sm py-2 px-3 text-sm focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"
                    />
                  </div>
                  <div className="border border-gray-300 rounded-md bg-white min-h-[400px] max-h-[600px] overflow-y-auto">
                    {availableTestCases.length === 0 ? (
                      <div className="flex items-center justify-center h-40 text-sm text-gray-500">
                        {availableFilter ? 'Nenhum caso encontrado' : 'Todos os casos já foram adicionados'}
                      </div>
                    ) : (
                      <ul className="divide-y divide-gray-200">
                        {availableTestCases.map((tc) => (
                          <DraggableTestCase key={tc.id} testCase={tc} />
                        ))}
                      </ul>
                    )}
                  </div>
                </div>
              </div>
            </div>
            <DragOverlay>
              {activeTestCase ? (
                <div className="p-3 bg-white border-2 border-indigo-500 rounded-md shadow-lg">
                  <div className="flex items-center gap-2">
                    <GripVertical className="w-4 h-4 text-gray-400" />
                    <div className="flex-1">
                      <p className="text-sm font-medium text-gray-900">{activeTestCase.name}</p>
                      {activeTestCase.description && (
                        <p className="text-xs text-gray-500 truncate">{activeTestCase.description}</p>
                      )}
                    </div>
                  </div>
                </div>
              ) : null}
            </DragOverlay>
          </DndContext>

          {/* Actions */}
          <div className="flex justify-end gap-3 pt-6 border-t border-gray-200">
            <button
              type="button"
              onClick={() => navigate('/scenarios')}
              className="px-4 py-2 border border-gray-300 rounded-md shadow-sm text-sm font-medium text-gray-700 bg-white hover:bg-gray-50"
            >
              Cancelar
            </button>
            <button
              type="submit"
              disabled={!name || selectedTestCases.length === 0 || createMutation.isPending || updateMutation.isPending}
              className="inline-flex items-center gap-2 px-4 py-2 border border-transparent rounded-md shadow-sm text-sm font-medium text-white bg-indigo-600 hover:bg-indigo-700 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              <Save className="w-4 h-4" />
              {isEditMode ? 'Salvar Alterações' : 'Criar Cenário'}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
