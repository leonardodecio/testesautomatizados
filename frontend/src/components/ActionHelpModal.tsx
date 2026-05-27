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
  },

  // ─── Ações de API (IDs 14–21) ────────────────────────────────────────────
  {
    id: 14,
    name: 'Requisição HTTP',
    description: 'Executa uma chamada HTTP (GET, POST, PUT, PATCH, DELETE). A resposta fica disponível para os steps seguintes.',
    parameters: '{"method": "GET|POST|PUT|PATCH|DELETE", "url": "https://...", "headers": {}, "body": "..."}',
    examples: [
      {
        scenario: 'GET simples',
        json: '{"method": "GET", "url": "https://api.exemplo.com/usuarios/1"}'
      },
      {
        scenario: 'POST com body JSON',
        json: '{"method": "POST", "url": "https://api.exemplo.com/login", "headers": {"Content-Type": "application/json"}, "body": "{\"email\": \"user@exemplo.com\", \"password\": \"senha123\"}"}'
      },
      {
        scenario: 'GET com Authorization Bearer',
        json: '{"method": "GET", "url": "https://api.exemplo.com/pedidos", "headers": {"Authorization": "Bearer {{token}}"}}'
      },
      {
        scenario: 'PUT atualizando recurso',
        json: '{"method": "PUT", "url": "https://api.exemplo.com/produtos/42", "headers": {"Content-Type": "application/json", "Authorization": "Bearer {{token}}"}, "body": "{\"nome\": \"Produto Atualizado\", \"preco\": 99.90}"}'
      },
      {
        scenario: 'DELETE de recurso',
        json: '{"method": "DELETE", "url": "https://api.exemplo.com/itens/7", "headers": {"Authorization": "Bearer {{token}}"}}'
      }
    ]
  },
  {
    id: 15,
    name: 'Verificar Status Code',
    description: 'Valida o status HTTP da última resposta recebida.',
    parameters: '{"expected": 200}',
    examples: [
      {
        scenario: 'Verificar status 200 OK',
        json: '{"expected": 200}'
      },
      {
        scenario: 'Verificar status 201 Created',
        json: '{"expected": 201}'
      },
      {
        scenario: 'Verificar status 204 No Content',
        json: '{"expected": 204}'
      },
      {
        scenario: 'Verificar status 401 Unauthorized',
        json: '{"expected": 401}'
      },
      {
        scenario: 'Verificar status 404 Not Found',
        json: '{"expected": 404}'
      }
    ]
  },
  {
    id: 16,
    name: 'Verificar Corpo da Resposta',
    description: 'Valida um campo do body JSON da última resposta usando expressão JSONPath. Operadores: equals, contains, exists, notEmpty, greaterThan.',
    parameters: '{"path": "$.campo", "operator": "equals", "value": "esperado"}',
    examples: [
      {
        scenario: 'Verificar campo raiz igual a valor',
        json: '{"path": "$.status", "operator": "equals", "value": "ativo"}'
      },
      {
        scenario: 'Verificar campo aninhado',
        json: '{"path": "$.data.nome", "operator": "equals", "value": "João Silva"}'
      },
      {
        scenario: 'Verificar se campo contém texto',
        json: '{"path": "$.mensagem", "operator": "contains", "value": "sucesso"}'
      },
      {
        scenario: 'Verificar se campo existe na resposta',
        json: '{"path": "$.token", "operator": "exists"}'
      },
      {
        scenario: 'Verificar se campo não está vazio',
        json: '{"path": "$.id", "operator": "notEmpty"}'
      },
      {
        scenario: 'Verificar valor numérico maior que',
        json: '{"path": "$.total", "operator": "greaterThan", "value": "0"}'
      },
      {
        scenario: 'Verificar item de array',
        json: '{"path": "$.itens[0].descricao", "operator": "equals", "value": "Produto A"}'
      }
    ]
  },
  {
    id: 17,
    name: 'Verificar Header',
    description: 'Valida um header HTTP da última resposta. Operadores: equals, contains, exists.',
    parameters: '{"header": "nome-do-header", "operator": "equals", "value": "valor"}',
    examples: [
      {
        scenario: 'Verificar Content-Type JSON',
        json: '{"header": "content-type", "operator": "contains", "value": "application/json"}'
      },
      {
        scenario: 'Verificar se header existe',
        json: '{"header": "x-request-id", "operator": "exists"}'
      },
      {
        scenario: 'Verificar header de cache',
        json: '{"header": "cache-control", "operator": "equals", "value": "no-cache"}'
      },
      {
        scenario: 'Verificar header de CORS',
        json: '{"header": "access-control-allow-origin", "operator": "equals", "value": "*"}'
      }
    ]
  },
  {
    id: 18,
    name: 'Extrair Valor',
    description: 'Extrai um valor do body JSON da última resposta usando JSONPath e salva em variável de sessão para uso nos steps seguintes.',
    parameters: '{"path": "$.campo", "variable": "nomeDaVariavel"}',
    examples: [
      {
        scenario: 'Extrair token de login',
        json: '{"path": "$.token", "variable": "token"}'
      },
      {
        scenario: 'Extrair ID do recurso criado',
        json: '{"path": "$.data.id", "variable": "usuarioId"}'
      },
      {
        scenario: 'Extrair campo aninhado',
        json: '{"path": "$.usuario.email", "variable": "emailCadastrado"}'
      },
      {
        scenario: 'Extrair item de array',
        json: '{"path": "$.pedidos[0].numero", "variable": "numeroPedido"}'
      }
    ]
  },
  {
    id: 19,
    name: 'Definir Variável',
    description: 'Define uma variável de sessão com valor fixo para uso nos steps seguintes. Use {{nomeDaVariavel}} nos parâmetros para referenciar variáveis.',
    parameters: '{"name": "nomeDaVariavel", "value": "valor"}',
    examples: [
      {
        scenario: 'Definir URL base da API',
        json: '{"name": "baseUrl", "value": "https://api.exemplo.com"}'
      },
      {
        scenario: 'Definir token fixo de autenticação',
        json: '{"name": "apiKey", "value": "chave-secreta-12345"}'
      },
      {
        scenario: 'Definir ID de recurso de teste',
        json: '{"name": "produtoId", "value": "42"}'
      }
    ]
  },
  {
    id: 20,
    name: 'Usar Variável',
    description: 'Referência informativa. Para usar uma variável previamente definida ou extraída, basta inserir {{nomeDaVariavel}} em qualquer parâmetro de outro step.',
    parameters: 'Use {{nomeDaVariavel}} dentro do parâmetro desejado',
    examples: [
      {
        scenario: 'Usar token no header de requisição (no step HTTP_REQUEST)',
        json: '{"method": "GET", "url": "https://api.exemplo.com/me", "headers": {"Authorization": "Bearer {{token}}"}}'
      },
      {
        scenario: 'Usar ID extraído na URL (no step HTTP_REQUEST)',
        json: '{"method": "GET", "url": "https://api.exemplo.com/pedidos/{{numeroPedido}}"}'
      },
      {
        scenario: 'Usar URL base definida (no step HTTP_REQUEST)',
        json: '{"method": "POST", "url": "{{baseUrl}}/usuarios", "headers": {"Content-Type": "application/json"}, "body": "{\"nome\": \"Novo Usuário\"}"}'
      }
    ]
  },
  {
    id: 21,
    name: 'Verificar Tempo de Resposta',
    description: 'Valida que o tempo de resposta da última requisição não ultrapassa o limite configurado.',
    parameters: '{"maxMs": tempo_máximo_em_ms}',
    examples: [
      {
        scenario: 'Verificar resposta em até 500ms',
        json: '{"maxMs": 500}'
      },
      {
        scenario: 'Verificar resposta em até 1 segundo',
        json: '{"maxMs": 1000}'
      },
      {
        scenario: 'Verificar resposta em até 3 segundos',
        json: '{"maxMs": 3000}'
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
          <div className="mt-8 space-y-4">
            <div className="bg-indigo-50 border border-indigo-200 rounded-lg p-4">
              <h4 className="font-semibold text-indigo-900 mb-2">💡 Dicas — Testes de UI:</h4>
              <ul className="text-sm text-indigo-800 space-y-1">
                <li>• <strong>Seletores por ID:</strong> Use <code className="bg-white px-1 rounded">#id</code> para IDs (mais rápido e específico)</li>
                <li>• <strong>Seletores por texto:</strong> Use <code className="bg-white px-1 rounded">text=Texto</code> para clicar em elementos pelo texto visível</li>
                <li>• <strong>Seletores por atributo:</strong> Use <code className="bg-white px-1 rounded">[name="valor"]</code> para selecionar por qualquer atributo</li>
                <li>• <strong>JSON válido:</strong> Use aspas duplas para propriedades e valores de texto</li>
                <li>• <strong>Escape de barras:</strong> Use <code className="bg-white px-1 rounded">\\\\</code> em caminhos de arquivo Windows</li>
                <li>• <strong>Tempo de espera:</strong> Use "Aguardar" após navegação ou cliques que carregam nova página</li>
              </ul>
            </div>
            <div className="bg-emerald-50 border border-emerald-200 rounded-lg p-4">
              <h4 className="font-semibold text-emerald-900 mb-2">🔗 Dicas — Testes de API:</h4>
              <ul className="text-sm text-emerald-800 space-y-1">
                <li>• <strong>Ordem lógica:</strong> HTTP_REQUEST → ASSERT_STATUS → ASSERT_BODY (sempre nessa ordem)</li>
                <li>• <strong>Variáveis de sessão:</strong> Use <code className="bg-white px-1 rounded">{'{{nomeDaVariavel}}'}</code> em qualquer parâmetro após EXTRACT_VALUE ou SET_VARIABLE</li>
                <li>• <strong>JSONPath:</strong> Use <code className="bg-white px-1 rounded">$.campo</code> para raiz, <code className="bg-white px-1 rounded">$.data.id</code> para aninhado, <code className="bg-white px-1 rounded">$.itens[0].nome</code> para arrays</li>
                <li>• <strong>Headers sensíveis:</strong> Prefira SET_VARIABLE para tokens e depois use <code className="bg-white px-1 rounded">{'{{token}}'}</code> no header</li>
                <li>• <strong>Content-Type:</strong> Sempre inclua <code className="bg-white px-1 rounded">{'"Content-Type": "application/json"'}</code> em POST/PUT com body JSON</li>
                <li>• <strong>Tempo de resposta:</strong> ASSERT_RESPONSE_TIME deve vir logo após o HTTP_REQUEST que deseja medir</li>
              </ul>
            </div>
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
