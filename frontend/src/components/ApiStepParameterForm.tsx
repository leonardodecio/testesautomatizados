import { useState } from 'react'

interface ApiStepParameterFormProps {
  actionTypeId: number
  parametersJson: string
  onChange: (json: string) => void
}

// Helpers
function parseParams(json: string): Record<string, string> {
  try { return JSON.parse(json) || {} } catch { return {} }
}
function toJson(obj: Record<string, string>): string {
  return JSON.stringify(obj)
}

// ─── HTTP_REQUEST (14) ──────────────────────────────────────────────────────
function HttpRequestForm({ params, onChange }: { params: Record<string, string>; onChange: (p: Record<string, string>) => void }) {
  const [headers, setHeaders] = useState<{ key: string; value: string }[]>(() => {
    try {
      const h = JSON.parse(params.headers || '{}')
      return Object.entries(h).map(([key, value]) => ({ key, value: value as string }))
    } catch { return [] }
  })

  const updateHeaders = (newHeaders: { key: string; value: string }[]) => {
    setHeaders(newHeaders)
    const obj = Object.fromEntries(newHeaders.filter(h => h.key).map(h => [h.key, h.value]))
    onChange({ ...params, headers: JSON.stringify(obj) })
  }

  return (
    <div className="space-y-3">
      <div className="flex gap-2">
        <div className="w-28">
          <label className="block text-xs font-medium text-gray-700 mb-1">Método</label>
          <select
            value={params.method || 'GET'}
            onChange={e => onChange({ ...params, method: e.target.value })}
            className="input text-sm"
          >
            {['GET', 'POST', 'PUT', 'PATCH', 'DELETE'].map(m => (
              <option key={m} value={m}>{m}</option>
            ))}
          </select>
        </div>
        <div className="flex-1">
          <label className="block text-xs font-medium text-gray-700 mb-1">URL</label>
          <input
            type="text"
            value={params.url || ''}
            onChange={e => onChange({ ...params, url: e.target.value })}
            placeholder="https://api.exemplo.com/v1/recurso  ou  {{baseUrl}}/recurso"
            className="input text-sm"
          />
        </div>
      </div>

      <div>
        <div className="flex items-center justify-between mb-1">
          <label className="text-xs font-medium text-gray-700">Headers</label>
          <button
            type="button"
            onClick={() => updateHeaders([...headers, { key: '', value: '' }])}
            className="text-xs text-indigo-600 hover:text-indigo-800"
          >+ Adicionar</button>
        </div>
        <div className="space-y-1">
          {headers.map((h, i) => (
            <div key={i} className="flex gap-1">
              <input
                type="text"
                placeholder="Header"
                value={h.key}
                onChange={e => {
                  const updated = [...headers]; updated[i] = { ...h, key: e.target.value }; updateHeaders(updated)
                }}
                className="input text-xs flex-1"
              />
              <input
                type="text"
                placeholder="Valor (ex: Bearer {{token}})"
                value={h.value}
                onChange={e => {
                  const updated = [...headers]; updated[i] = { ...h, value: e.target.value }; updateHeaders(updated)
                }}
                className="input text-xs flex-[2]"
              />
              <button
                type="button"
                onClick={() => updateHeaders(headers.filter((_, idx) => idx !== i))}
                className="text-red-400 hover:text-red-600 px-1"
              >×</button>
            </div>
          ))}
        </div>
      </div>

      {(params.method || 'GET') !== 'GET' && (params.method || 'GET') !== 'DELETE' && (
        <div>
          <label className="block text-xs font-medium text-gray-700 mb-1">Body (JSON)</label>
          <textarea
            rows={4}
            value={params.body || ''}
            onChange={e => onChange({ ...params, body: e.target.value })}
            placeholder={'{\n  "campo": "valor",\n  "outro": "{{variavel}}"\n}'}
            className="input text-xs font-mono resize-y"
          />
        </div>
      )}
    </div>
  )
}

// ─── ASSERT_STATUS (15) ─────────────────────────────────────────────────────
function AssertStatusForm({ params, onChange }: { params: Record<string, string>; onChange: (p: Record<string, string>) => void }) {
  return (
    <div>
      <label className="block text-xs font-medium text-gray-700 mb-1">Status Code esperado</label>
      <input
        type="number"
        value={params.expected || '200'}
        onChange={e => onChange({ ...params, expected: e.target.value })}
        className="input text-sm w-32"
        placeholder="200"
      />
      <p className="text-xs text-gray-400 mt-1">Ex: 200 (OK), 201 (Created), 204 (No Content), 404 (Not Found)</p>
    </div>
  )
}

// ─── ASSERT_BODY (16) ───────────────────────────────────────────────────────
const OPERATORS = [
  { value: 'exists',      label: 'Existe' },
  { value: 'notEmpty',    label: 'Não está vazio' },
  { value: 'equals',      label: 'É igual a' },
  { value: 'contains',    label: 'Contém' },
  { value: 'greaterThan', label: 'É maior que' },
]
function AssertBodyForm({ params, onChange }: { params: Record<string, string>; onChange: (p: Record<string, string>) => void }) {
  const op = params.operator || 'exists'
  const needsValue = op === 'equals' || op === 'contains' || op === 'greaterThan'
  return (
    <div className="space-y-2">
      <div>
        <label className="block text-xs font-medium text-gray-700 mb-1">JSONPath</label>
        <input
          type="text"
          value={params.path || ''}
          onChange={e => onChange({ ...params, path: e.target.value })}
          placeholder="$.data.id  ou  $.token"
          className="input text-sm font-mono"
        />
      </div>
      <div className="flex gap-2">
        <div className="flex-1">
          <label className="block text-xs font-medium text-gray-700 mb-1">Operador</label>
          <select
            value={op}
            onChange={e => onChange({ ...params, operator: e.target.value })}
            className="input text-sm"
          >
            {OPERATORS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
        </div>
        {needsValue && (
          <div className="flex-1">
            <label className="block text-xs font-medium text-gray-700 mb-1">Valor esperado</label>
            <input
              type="text"
              value={params.value || ''}
              onChange={e => onChange({ ...params, value: e.target.value })}
              placeholder="valor esperado"
              className="input text-sm"
            />
          </div>
        )}
      </div>
    </div>
  )
}

// ─── ASSERT_HEADER (17) ─────────────────────────────────────────────────────
function AssertHeaderForm({ params, onChange }: { params: Record<string, string>; onChange: (p: Record<string, string>) => void }) {
  const op = params.operator || 'exists'
  const needsValue = op === 'equals' || op === 'contains'
  return (
    <div className="space-y-2">
      <div>
        <label className="block text-xs font-medium text-gray-700 mb-1">Nome do Header</label>
        <input
          type="text"
          value={params.header || ''}
          onChange={e => onChange({ ...params, header: e.target.value })}
          placeholder="Content-Type"
          className="input text-sm"
        />
      </div>
      <div className="flex gap-2">
        <div className="flex-1">
          <label className="block text-xs font-medium text-gray-700 mb-1">Operador</label>
          <select
            value={op}
            onChange={e => onChange({ ...params, operator: e.target.value })}
            className="input text-sm"
          >
            {[
              { value: 'exists',   label: 'Existe' },
              { value: 'equals',   label: 'É igual a' },
              { value: 'contains', label: 'Contém' },
            ].map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
        </div>
        {needsValue && (
          <div className="flex-1">
            <label className="block text-xs font-medium text-gray-700 mb-1">Valor esperado</label>
            <input
              type="text"
              value={params.value || ''}
              onChange={e => onChange({ ...params, value: e.target.value })}
              placeholder="application/json"
              className="input text-sm"
            />
          </div>
        )}
      </div>
    </div>
  )
}

// ─── EXTRACT_VALUE (18) ─────────────────────────────────────────────────────
function ExtractValueForm({ params, onChange }: { params: Record<string, string>; onChange: (p: Record<string, string>) => void }) {
  return (
    <div className="space-y-2">
      <div>
        <label className="block text-xs font-medium text-gray-700 mb-1">JSONPath</label>
        <input
          type="text"
          value={params.path || ''}
          onChange={e => onChange({ ...params, path: e.target.value })}
          placeholder="$.data.id"
          className="input text-sm font-mono"
        />
      </div>
      <div>
        <label className="block text-xs font-medium text-gray-700 mb-1">Salvar como variável</label>
        <input
          type="text"
          value={params.variableName || ''}
          onChange={e => onChange({ ...params, variableName: e.target.value })}
          placeholder="userId  (use com {{userId}} nos próximos steps)"
          className="input text-sm"
        />
      </div>
    </div>
  )
}

// ─── SET_VARIABLE (19) ──────────────────────────────────────────────────────
function SetVariableForm({ params, onChange }: { params: Record<string, string>; onChange: (p: Record<string, string>) => void }) {
  return (
    <div className="space-y-2">
      <div>
        <label className="block text-xs font-medium text-gray-700 mb-1">Nome da variável</label>
        <input
          type="text"
          value={params.name || ''}
          onChange={e => onChange({ ...params, name: e.target.value })}
          placeholder="baseUrl"
          className="input text-sm"
        />
      </div>
      <div>
        <label className="block text-xs font-medium text-gray-700 mb-1">Valor</label>
        <input
          type="text"
          value={params.value || ''}
          onChange={e => onChange({ ...params, value: e.target.value })}
          placeholder="https://api.exemplo.com  ou  Bearer {{token}}"
          className="input text-sm"
        />
      </div>
    </div>
  )
}

// ─── ASSERT_RESPONSE_TIME (21) ──────────────────────────────────────────────
function AssertResponseTimeForm({ params, onChange }: { params: Record<string, string>; onChange: (p: Record<string, string>) => void }) {
  return (
    <div>
      <label className="block text-xs font-medium text-gray-700 mb-1">Tempo máximo (ms)</label>
      <input
        type="number"
        value={params.maxMs || '2000'}
        onChange={e => onChange({ ...params, maxMs: e.target.value })}
        className="input text-sm w-36"
        placeholder="2000"
      />
      <p className="text-xs text-gray-400 mt-1">O step falhará se a última resposta HTTP demorar mais que este limite.</p>
    </div>
  )
}

// ─── Componente principal ────────────────────────────────────────────────────

/**
 * Formulário contextual de parâmetros para ActionTypes de API (IDs 14-21).
 * Substitui o campo genérico de JSON no SortableStepItem quando o caso é do tipo API.
 */
export default function ApiStepParameterForm({ actionTypeId, parametersJson, onChange }: ApiStepParameterFormProps) {
  const params = parseParams(parametersJson)
  const update = (updated: Record<string, string>) => onChange(toJson(updated))

  const form = (() => {
    switch (actionTypeId) {
      case 14: return <HttpRequestForm params={params} onChange={update} />
      case 15: return <AssertStatusForm params={params} onChange={update} />
      case 16: return <AssertBodyForm params={params} onChange={update} />
      case 17: return <AssertHeaderForm params={params} onChange={update} />
      case 18: return <ExtractValueForm params={params} onChange={update} />
      case 19: return <SetVariableForm params={params} onChange={update} />
      case 20: return (
        <p className="text-xs text-gray-500 italic">
          A substituição de variáveis <code className="bg-gray-100 px-1 rounded">{'{{variavel}}'}</code> é
          aplicada automaticamente em todos os parâmetros dos outros steps.
          Este step não requer configuração adicional.
        </p>
      )
      case 21: return <AssertResponseTimeForm params={params} onChange={update} />
      default:  return <p className="text-xs text-gray-400">Sem configuração para este tipo de ação.</p>
    }
  })()

  return (
    <div className="mt-2 p-3 bg-emerald-50 border border-emerald-200 rounded-lg">
      <p className="text-xs font-semibold text-emerald-700 mb-2 uppercase tracking-wide">Parâmetros da Ação</p>
      {form}
    </div>
  )
}

/** Retorna true se o actionTypeId pertence ao grupo de ações de API */
export function isApiActionType(actionTypeId: number): boolean {
  return actionTypeId >= 14 && actionTypeId <= 21
}
