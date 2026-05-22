import { X, CheckCircle, XCircle, Clock, Loader2 } from 'lucide-react'
import type { TestExecution } from '../types'
import { TestStatus, ExecutionMode } from '../types'

interface ExecutionModalProps {
  isOpen: boolean
  onClose: () => void
  execution: TestExecution | null
  isExecuting: boolean
}

export default function ExecutionModal({ isOpen, onClose, execution, isExecuting }: ExecutionModalProps) {
  if (!isOpen) return null

  const getStatusColor = (status: number) => {
    switch (status) {
      case TestStatus.Success: return 'text-green-600'
      case TestStatus.Failed: return 'text-red-600'
      case TestStatus.Running: return 'text-blue-600'
      default: return 'text-gray-600'
    }
  }

  const getStatusIcon = (status: number) => {
    switch (status) {
      case TestStatus.Success: return <CheckCircle className="h-5 w-5 text-green-600" />
      case TestStatus.Failed: return <XCircle className="h-5 w-5 text-red-600" />
      case TestStatus.Running: return <Loader2 className="h-5 w-5 text-blue-600 animate-spin" />
      default: return <Clock className="h-5 w-5 text-gray-600" />
    }
  }

  const getStatusText = (status: number) => {
    switch (status) {
      case TestStatus.Success: return 'Sucesso'
      case TestStatus.Failed: return 'Falhou'
      case TestStatus.Running: return 'Executando'
      default: return 'Pendente'
    }
  }

  const formatDuration = (ms: number) => {
    if (ms < 1000) return `${ms}ms`
    return `${(ms / 1000).toFixed(2)}s`
  }

  const formatDateTime = (dateString: string) => {
    return new Date(dateString).toLocaleString('pt-BR')
  }

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-lg shadow-xl max-w-3xl w-full max-h-[90vh] overflow-hidden flex flex-col">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b border-gray-200">
          <h2 className="text-2xl font-bold text-gray-900">
            {isExecuting ? 'Executando Test Case...' : 'Resultado da Execução'}
          </h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition"
            disabled={isExecuting}
          >
            <X className="h-6 w-6" />
          </button>
        </div>

        {/* Content */}
        <div className="flex-1 overflow-y-auto p-6">
          {isExecuting ? (
            <div className="flex flex-col items-center justify-center py-12">
              <Loader2 className="h-16 w-16 text-indigo-600 animate-spin mb-4" />
              <p className="text-lg text-gray-600">Executando testes...</p>
              <p className="text-sm text-gray-500 mt-2">Aguarde enquanto o Playwright executa os steps</p>
            </div>
          ) : execution ? (
            <div className="space-y-6">
              {/* Execution Summary */}
              <div className="bg-gray-50 rounded-lg p-4">
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <p className="text-sm text-gray-500">Status</p>
                    <div className="flex items-center gap-2 mt-1">
                      {getStatusIcon(execution.status)}
                      <span className={`font-semibold ${getStatusColor(execution.status)}`}>
                        {getStatusText(execution.status)}
                      </span>
                    </div>
                  </div>
                  <div>
                    <p className="text-sm text-gray-500">Modo de Execução</p>
                    <p className="font-medium text-gray-900 mt-1">
                      {execution.executionMode === ExecutionMode.Headed ? 'Com Interface (Headed)' : 'Headless'}
                    </p>
                  </div>
                  <div>
                    <p className="text-sm text-gray-500">Iniciado em</p>
                    <p className="font-medium text-gray-900 mt-1">{formatDateTime(execution.startedAt)}</p>
                  </div>
                  {execution.finishedAt && (
                    <div>
                      <p className="text-sm text-gray-500">Finalizado em</p>
                      <p className="font-medium text-gray-900 mt-1">{formatDateTime(execution.finishedAt)}</p>
                    </div>
                  )}
                  <div>
                    <p className="text-sm text-gray-500">Navegador</p>
                    <p className="font-medium text-gray-900 mt-1 capitalize">{execution.browserType}</p>
                  </div>
                </div>
                
                {execution.errorMessage && (
                  <div className="mt-4 p-3 bg-red-50 border border-red-200 rounded">
                    <p className="text-sm font-medium text-red-800">Erro:</p>
                    <p className="text-sm text-red-600 mt-1">{execution.errorMessage}</p>
                  </div>
                )}
              </div>

              {/* Step Results */}
              {execution.stepResults && execution.stepResults.length > 0 && (
                <div>
                  <h3 className="text-lg font-semibold text-gray-900 mb-4">Steps Executados</h3>
                  <div className="space-y-3">
                    {execution.stepResults.map((stepResult, index) => (
                      <div
                        key={stepResult.id}
                        className={`border rounded-lg p-4 ${
                          stepResult.status === TestStatus.Success ? 'border-green-200 bg-green-50' :
                          stepResult.status === TestStatus.Failed ? 'border-red-200 bg-red-50' :
                          'border-gray-200 bg-white'
                        }`}
                      >
                        <div className="flex items-start gap-3">
                          <span className="flex-shrink-0 w-8 h-8 bg-indigo-600 text-white rounded-full flex items-center justify-center text-sm font-semibold">
                            {index + 1}
                          </span>
                          <div className="flex-1">
                            <div className="flex items-center justify-between">
                              <div className="flex items-center gap-2">
                                {getStatusIcon(stepResult.status)}
                                <span className={`font-medium ${getStatusColor(stepResult.status)}`}>
                                  Step {index + 1}
                                  {stepResult.testStep?.description && (
                                    <span className="text-gray-700 font-normal ml-2">
                                      - {stepResult.testStep.description}
                                    </span>
                                  )}
                                </span>
                              </div>
                              <span className="text-sm text-gray-500">
                                {formatDuration(stepResult.durationMs)}
                              </span>
                            </div>
                            
                            {stepResult.errorMessage && (
                              <div className="mt-2 text-sm text-red-600">
                                <p className="font-medium">Erro:</p>
                                <p>{stepResult.errorMessage}</p>
                              </div>
                            )}

                            {stepResult.evidences && stepResult.evidences.length > 0 && (
                              <div className="mt-3">
                                <p className="text-sm font-medium text-gray-700 mb-2">Evidências:</p>
                                <div className="flex gap-2 flex-wrap">
                                  {stepResult.evidences.map((evidence, evidenceIndex) => (
                                    <div key={evidence.id} className="relative group">
                                      {evidence.base64Data ? (
                                        <button
                                          onClick={() => {
                                            const w = window.open('', '_blank')
                                            if (w) {
                                              w.document.write(`
                                                <html>
                                                  <head>
                                                    <title>Screenshot - Step ${evidenceIndex + 1}</title>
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
                                                      alt="Screenshot - Step ${evidenceIndex + 1}"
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
                    ))}
                  </div>
                </div>
              )}
            </div>
          ) : (
            <div className="text-center py-12 text-gray-500">
              Nenhuma execução disponível
            </div>
          )}
        </div>

        {/* Footer */}
        {!isExecuting && (
          <div className="border-t border-gray-200 p-6 flex justify-end">
            <button onClick={onClose} className="btn-secondary">
              Fechar
            </button>
          </div>
        )}
      </div>
    </div>
  )
}
