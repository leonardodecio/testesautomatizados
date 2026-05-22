import { X, BookOpen } from 'lucide-react'

interface ActionExample {
  id: number
  name: string
  description: string
  parameters: string
  examples: Array<{
    scenario: string
    json: string
  }>
}

const actionExamples: ActionExample[] = [
  {
    id: 1,
    name: 'Abrir Navegador',
    description: 'Inicia uma nova sessão do navegador.',
    parameters: '{"browser": "chromium" | "firefox" | "webkit"}',
    examples: [
      {
        scenario: 'Abrir Chrome/Chromium',
        json: '{"browser": "chromium"}'
      },
      {
        scenario: 'Abrir Firefox',
        json: '{"browser": "firefox"}'
      },
      {
        scenario: 'Abrir Safari/Webkit',
        json: '{"browser": "webkit"}'
      }
    ]
  },
  {
    id: 2,
    name: 'Navegar',
    description: 'Navega para uma URL específica.',
    parameters: '{"url": "https://..."}',
    examples: [
      {
        scenario: 'Acessar Google',
        json: '{"url": "https://www.google.com"}'
      },
      {
        scenario: 'Acessar sistema interno',
        json: '{"url": "https://sistema.empresa.com.br/login"}'
      }
    ]
  },
  {
    id: 3,
    name: 'Clicar',
    description: 'Clica em um elemento da página.',
    parameters: '{"selector": "seletor CSS ou texto"}',
    examples: [
      {
        scenario: 'Clicar em botão por ID',
        json: '{"selector": "#btnLogin"}'
      },
      {
        scenario: 'Clicar em link por texto',
        json: '{"selector": "text=Cadastrar"}'
      },
      {
        scenario: 'Clicar em botão por classe',
        json: '{"selector": ".btn-primary"}'
      },
      {
        scenario: 'Clicar em elemento por name',
        json: '{"selector": "[name=submitBtn]"}'
      }
    ]
  },
  {
    id: 4,
    name: 'Preencher',
    description: 'Preenche um campo de texto com um valor.',
    parameters: '{"selector": "...", "text": "valor"}',
    examples: [
      {
        scenario: 'Preencher campo de email',
        json: '{"selector": "#email", "text": "usuario@email.com"}'
      },
      {
        scenario: 'Preencher senha',
        json: '{"selector": "[name=password]", "text": "senha123"}'
      },
      {
        scenario: 'Preencher textarea',
        json: '{"selector": "#observacoes", "text": "Texto de exemplo"}'
      }
    ]
  },
  {
    id: 5,
    name: 'Selecionar',
    description: 'Seleciona uma opção em um dropdown/select.',
    parameters: '{"selector": "...", "value": "valor da opção"}',
    examples: [
      {
        scenario: 'Selecionar por valor',
        json: '{"selector": "#estado", "value": "SP"}'
      },
      {
        scenario: 'Selecionar por texto visível',
        json: '{"selector": "#pais", "value": "Brasil"}'
      }
    ]
  },
  {
    id: 6,
    name: 'Marcar',
    description: 'Marca um checkbox.',
    parameters: '{"selector": "seletor do checkbox"}',
    examples: [
      {
        scenario: 'Marcar aceite de termos',
        json: '{"selector": "#aceiteTermos"}'
      },
      {
        scenario: 'Marcar checkbox por name',
        json: '{"selector": "[name=newsletter]"}'
      }
    ]
  },
  {
    id: 7,
    name: 'Desmarcar',
    description: 'Desmarca um checkbox.',
    parameters: '{"selector": "seletor do checkbox"}',
    examples: [
      {
        scenario: 'Desmarcar notificações',
        json: '{"selector": "#notificacoes"}'
      }
    ]
  },
  {
    id: 8,
    name: 'Verificar Texto',
    description: 'Valida se um elemento contém um texto específico.',
    parameters: '{"selector": "...", "text": "texto esperado"}',
    examples: [
      {
        scenario: 'Verificar mensagem de sucesso',
        json: '{"selector": ".alert-success", "text": "Login realizado com sucesso"}'
      },
      {
        scenario: 'Verificar título da página',
        json: '{"selector": "h1", "text": "Dashboard"}'
      },
      {
        scenario: 'Verificar texto parcial',
        json: '{"selector": "#mensagem", "text": "Bem-vindo"}'
      }
    ]
  },
  {
    id: 9,
    name: 'Verificar Visibilidade',
    description: 'Valida se um elemento está visível na página.',
    parameters: '{"selector": "seletor do elemento"}',
    examples: [
      {
        scenario: 'Verificar se campo está visível',
        json: '{"selector": "#nm_empresa"}'
      },
      {
        scenario: 'Verificar se modal apareceu',
        json: '{"selector": ".modal-dialog"}'
      },
      {
        scenario: 'Verificar botão por texto',
        json: '{"selector": "text=Salvar"}'
      }
    ]
  },
  {
    id: 10,
    name: 'Aguardar',
    description: 'Pausa a execução por um tempo determinado (em milissegundos).',
    parameters: '{"duration": tempo_em_ms}',
    examples: [
      {
        scenario: 'Aguardar 3 segundos',
        json: '{"duration": 3000}'
      },
      {
        scenario: 'Aguardar 5 segundos',
        json: '{"duration": 5000}'
      },
      {
        scenario: 'Aguardar 500ms',
        json: '{"duration": 500}'
      }
    ]
  },
  {
    id: 11,
    name: 'Enviar Arquivo',
    description: 'Faz upload de um arquivo através de um input file.',
    parameters: '{"selector": "...", "filePath": "caminho/do/arquivo"}',
    examples: [
      {
        scenario: 'Upload de imagem',
        json: '{"selector": "#upload", "filePath": "C:\\\\docs\\\\foto.jpg"}'
      },
      {
        scenario: 'Upload de PDF',
        json: '{"selector": "[type=file]", "filePath": "C:\\\\docs\\\\documento.pdf"}'
      }
    ]
  },
  {
    id: 12,
    name: 'Trocar Frame',
    description: 'Muda o contexto para um iframe específico.',
    parameters: '{"selector": "seletor do iframe"}',
    examples: [
      {
        scenario: 'Trocar para iframe por ID',
        json: '{"selector": "#frameConteudo"}'
      },
      {
        scenario: 'Trocar para iframe por name',
        json: '{"selector": "[name=mainFrame]"}'
      }
    ]
  },
  {
    id: 13,
    name: 'Script Customizado',
    description: 'Executa código JavaScript customizado na página.',
    parameters: '{"script": "código JavaScript"}',
    examples: [
      {
        scenario: 'Rolar página até o fim',
        json: '{"script": "window.scrollTo(0, document.body.scrollHeight)"}'
      },
      {
        scenario: 'Obter valor de variável',
        json: '{"script": "return document.title"}'
      },
      {
        scenario: 'Clicar via JavaScript',
        json: '{"script": "document.querySelector(\'#btnOculto\').click()"}'
      }
    ]
  }
]

interface ActionHelpModalProps {
  isOpen: boolean
  onClose: () => void
  selectedActionId?: number
}

export default function ActionHelpModal({ isOpen, onClose, selectedActionId }: ActionHelpModalProps) {
  if (!isOpen) return null

  const filteredExamples = selectedActionId
    ? actionExamples.filter(action => action.id === selectedActionId)
    : actionExamples

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-lg shadow-xl max-w-4xl w-full max-h-[90vh] overflow-hidden flex flex-col">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b border-gray-200">
          <div className="flex items-center gap-3">
            <BookOpen className="w-6 h-6 text-indigo-600" />
            <h2 className="text-2xl font-bold text-gray-900">
              Guia de Ações - Exemplos de Sintaxe
            </h2>
          </div>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <X className="w-6 h-6" />
          </button>
        </div>

        {/* Content */}
        <div className="flex-1 overflow-y-auto p-6">
          <div className="space-y-8">
            {filteredExamples.map((action) => (
              <div key={action.id} className="border border-gray-200 rounded-lg p-5 hover:border-indigo-300 transition-colors">
                <div className="flex items-start gap-3 mb-3">
                  <div className="bg-indigo-100 text-indigo-800 font-bold text-sm px-3 py-1 rounded-full">
                    {action.id}
                  </div>
                  <div className="flex-1">
                    <h3 className="text-lg font-bold text-gray-900">{action.name}</h3>
                    <p className="text-sm text-gray-600 mt-1">{action.description}</p>
                  </div>
                </div>

                {/* Parameters */}
                <div className="bg-gray-50 rounded-lg p-3 mb-4">
                  <p className="text-xs font-semibold text-gray-700 mb-1">Parâmetros:</p>
                  <code className="text-sm text-indigo-600 font-mono">{action.parameters}</code>
                </div>

                {/* Examples */}
                <div className="space-y-3">
                  <p className="text-sm font-semibold text-gray-700">Exemplos:</p>
                  {action.examples.map((example, idx) => (
                    <div key={idx} className="bg-white border border-gray-200 rounded-lg p-3">
                      <p className="text-xs font-medium text-gray-600 mb-2">
                        {example.scenario}
                      </p>
                      <div className="bg-gray-900 text-green-400 p-3 rounded font-mono text-sm overflow-x-auto">
                        {example.json}
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            ))}
          </div>

          {/* Footer Tips */}
          <div className="mt-8 bg-indigo-50 border border-indigo-200 rounded-lg p-4">
            <h4 className="font-semibold text-indigo-900 mb-2">💡 Dicas Importantes:</h4>
            <ul className="text-sm text-indigo-800 space-y-1">
              <li>• <strong>Seletores por ID:</strong> Use <code className="bg-white px-1 rounded">#id</code> para IDs (mais rápido e específico)</li>
              <li>• <strong>Seletores por texto:</strong> Use <code className="bg-white px-1 rounded">text=Texto</code> para clicar em elementos pelo texto visível</li>
              <li>• <strong>Seletores por atributo:</strong> Use <code className="bg-white px-1 rounded">[name="valor"]</code> para selecionar por qualquer atributo</li>
              <li>• <strong>JSON válido:</strong> Use aspas duplas para propriedades e valores de texto</li>
              <li>• <strong>Escape de barras:</strong> Use <code className="bg-white px-1 rounded">\\\\</code> em caminhos de arquivo Windows</li>
              <li>• <strong>Tempo de espera:</strong> Use "Aguardar" após navegação ou cliques que carregam nova página</li>
            </ul>
          </div>
        </div>

        {/* Footer */}
        <div className="border-t border-gray-200 p-4 bg-gray-50">
          <button
            onClick={onClose}
            className="w-full bg-indigo-600 text-white px-6 py-2 rounded-lg font-semibold hover:bg-indigo-700 transition-colors"
          >
            Fechar
          </button>
        </div>
      </div>
    </div>
  )
}
