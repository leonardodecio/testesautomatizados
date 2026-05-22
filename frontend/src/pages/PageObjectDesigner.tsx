import { useState } from 'react'
import { Plus, Layers, Code, AlertCircle } from 'lucide-react'

export default function PageObjectDesigner() {
  const [showComingSoon] = useState(true)

  return (
    <div>
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-gray-900">Page Object Designer</h1>
        <p className="mt-2 text-gray-600">
          Defina elementos de páginas para reutilização em seus testes
        </p>
      </div>

      {/* Coming Soon Banner */}
      {showComingSoon && (
        <div className="bg-gradient-to-r from-indigo-500 to-purple-600 rounded-lg shadow-lg p-8 text-white mb-6">
          <div className="flex items-start gap-4">
            <AlertCircle className="w-8 h-8 flex-shrink-0 mt-1" />
            <div className="flex-1">
              <h2 className="text-2xl font-bold mb-2">Em Desenvolvimento</h2>
              <p className="text-indigo-100 mb-4">
                O Page Object Designer está sendo desenvolvido e estará disponível em breve!
              </p>
              <p className="text-sm text-indigo-200">
                Enquanto isso, você pode criar seus testes usando seletores CSS diretamente nos steps.
              </p>
            </div>
          </div>
        </div>
      )}

      {/* Features Preview */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
          <div className="bg-indigo-100 w-12 h-12 rounded-lg flex items-center justify-center mb-4">
            <Layers className="w-6 h-6 text-indigo-600" />
          </div>
          <h3 className="text-lg font-semibold text-gray-900 mb-2">
            Organização por Páginas
          </h3>
          <p className="text-sm text-gray-600">
            Agrupe elementos por página para facilitar manutenção e reutilização
          </p>
        </div>

        <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
          <div className="bg-purple-100 w-12 h-12 rounded-lg flex items-center justify-center mb-4">
            <Code className="w-6 h-6 text-purple-600" />
          </div>
          <h3 className="text-lg font-semibold text-gray-900 mb-2">
            Múltiplos Seletores
          </h3>
          <p className="text-sm text-gray-600">
            Defina estratégias alternativas (ID, CSS, XPath, texto) com priorização automática
          </p>
        </div>

        <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
          <div className="bg-green-100 w-12 h-12 rounded-lg flex items-center justify-center mb-4">
            <Plus className="w-6 h-6 text-green-600" />
          </div>
          <h3 className="text-lg font-semibold text-gray-900 mb-2">
            Reutilização Fácil
          </h3>
          <p className="text-sm text-gray-600">
            Referencie elementos nos seus steps sem repetir seletores complexos
          </p>
        </div>
      </div>

      {/* Preview/Example */}
      <div className="bg-white rounded-lg shadow border border-gray-200 p-6">
        <h2 className="text-xl font-semibold text-gray-900 mb-4">
          Como Funcionará
        </h2>
        
        <div className="space-y-4">
          <div className="border-l-4 border-indigo-500 pl-4 py-2">
            <p className="text-sm font-medium text-gray-900 mb-1">1. Criar Page Object</p>
            <p className="text-sm text-gray-600">
              Defina uma página do seu sistema (ex: "Login Page", "Dashboard")
            </p>
          </div>

          <div className="border-l-4 border-purple-500 pl-4 py-2">
            <p className="text-sm font-medium text-gray-900 mb-1">2. Adicionar Elementos</p>
            <p className="text-sm text-gray-600">
              Para cada elemento (botão, campo, etc), defina nome e seletores
            </p>
          </div>

          <div className="border-l-4 border-green-500 pl-4 py-2">
            <p className="text-sm font-medium text-gray-900 mb-1">3. Usar nos Testes</p>
            <p className="text-sm text-gray-600">
              Referencie elementos pelo nome em vez de repetir seletores CSS
            </p>
          </div>
        </div>

        <div className="mt-6 bg-gray-50 rounded-lg p-4 border border-gray-200">
          <p className="text-sm font-mono text-gray-800">
            <span className="text-indigo-600">// Exemplo futuro:</span><br/>
            <span className="text-gray-600">// Em vez de:</span> {`{"selector": "#username"}`}<br/>
            <span className="text-gray-600">// Você usará:</span> {`{"element": "LoginPage.UsernameField"}`}
          </p>
        </div>
      </div>

      {/* Workaround atual */}
      <div className="mt-6 bg-blue-50 border border-blue-200 rounded-lg p-4">
        <div className="flex items-start gap-3">
          <AlertCircle className="w-5 h-5 text-blue-600 flex-shrink-0 mt-0.5" />
          <div>
            <p className="text-sm font-medium text-blue-900 mb-1">
              Solução Temporária
            </p>
            <p className="text-sm text-blue-800">
              Use seletores CSS diretamente nos parâmetros dos steps. Veja o botão "Exemplos" ao editar steps para referência de sintaxe.
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}
