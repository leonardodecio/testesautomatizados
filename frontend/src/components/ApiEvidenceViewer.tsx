import { useMemo } from 'react'

interface ApiEvidenceViewerProps {
  base64Data?: string
  compact?: boolean
}

interface ParsedApiEvidence {
  request?: {
    method?: string
    url?: string
    headers?: Record<string, string>
    body?: string
  }
  response?: {
    statusCode?: number
    headers?: Record<string, string>
    body?: string
    durationMs?: number
  }
}

function tryParseApiEvidence(base64Data?: string): ParsedApiEvidence | null {
  if (!base64Data) return null
  try {
    const decoded = atob(base64Data)
    const parsed = JSON.parse(decoded)
    if (parsed?.request && parsed?.response) return parsed as ParsedApiEvidence
    return null
  } catch {
    return null
  }
}

function prettyJson(value: unknown): string {
  try {
    return JSON.stringify(typeof value === 'string' ? JSON.parse(value) : value, null, 2)
  } catch {
    return String(value ?? '')
  }
}

/**
 * Abre uma evidência em nova aba.
 * - Se for API evidence (JSON com request/response), abre painel formatado.
 * - Caso contrário, abre como screenshot (imagem base64).
 */
export function openEvidenceInNewTab(base64Data: string, title = 'Evidência'): void {
  const parsed = tryParseApiEvidence(base64Data)
  const w = window.open('', '_blank')
  if (!w) return

  if (parsed) {
    const statusClass = (parsed.response?.statusCode ?? 0) >= 200 && (parsed.response?.statusCode ?? 0) < 300
      ? '#065f46' : '#991b1b'

    w.document.write(`
      <html>
        <head>
          <title>${title}</title>
          <style>
            body { font-family: Inter, system-ui, sans-serif; margin: 0; background: #f8fafc; color: #0f172a; }
            .wrap { max-width: 1100px; margin: 24px auto; padding: 0 16px; }
            .card { background: white; border: 1px solid #e2e8f0; border-radius: 10px; margin-bottom: 16px; overflow: hidden; }
            .head { padding: 10px 14px; background: #f1f5f9; border-bottom: 1px solid #e2e8f0; font-weight: 600; }
            .content { padding: 12px 14px; }
            pre { margin: 0; white-space: pre-wrap; word-break: break-word; font-size: 12px; background: #0f172a; color: #e2e8f0; padding: 10px; border-radius: 8px; }
            .badge { display: inline-block; padding: 2px 8px; border-radius: 999px; font-size: 12px; font-weight: 600; }
            .status { color: ${statusClass}; background: #ecfeff; border: 1px solid #a5f3fc; }
            .row { display: flex; gap: 10px; align-items: center; flex-wrap: wrap; }
          </style>
        </head>
        <body>
          <div class="wrap">
            <div class="card">
              <div class="head">📡 Request</div>
              <div class="content">
                <div class="row" style="margin-bottom:8px">
                  <strong>${parsed.request?.method || 'HTTP'}</strong>
                  <span>${parsed.request?.url || ''}</span>
                </div>
                <p><strong>Headers</strong></p>
                <pre>${prettyJson(parsed.request?.headers || {})}</pre>
                <p style="margin-top:10px"><strong>Body</strong></p>
                <pre>${prettyJson(parsed.request?.body || '')}</pre>
              </div>
            </div>
            <div class="card">
              <div class="head">📥 Response</div>
              <div class="content">
                <div class="row" style="margin-bottom:8px">
                  <span class="badge status">Status: ${parsed.response?.statusCode ?? '-'}</span>
                  <span class="badge">⏱ ${(parsed.response?.durationMs ?? 0)}ms</span>
                </div>
                <p><strong>Headers</strong></p>
                <pre>${prettyJson(parsed.response?.headers || {})}</pre>
                <p style="margin-top:10px"><strong>Body</strong></p>
                <pre>${prettyJson(parsed.response?.body || '')}</pre>
              </div>
            </div>
          </div>
        </body>
      </html>
    `)
    w.document.close()
    return
  }

  w.document.write(`
    <html>
      <head>
        <title>${title}</title>
        <style>
          body { margin: 0; padding: 20px; display: flex; justify-content: center; align-items: center; background: #1a1a1a; min-height: 100vh; }
          img { max-width: 100%; max-height: 90vh; width: auto; height: auto; object-fit: contain; box-shadow: 0 4px 6px rgba(0, 0, 0, 0.3); cursor: zoom-in; }
          img.zoomed { max-width: none; max-height: none; cursor: zoom-out; }
        </style>
      </head>
      <body>
        <img src="data:image/png;base64,${base64Data}" alt="${title}" onclick="this.classList.toggle('zoomed')" />
      </body>
    </html>
  `)
  w.document.close()
}

export default function ApiEvidenceViewer({ base64Data, compact = false }: ApiEvidenceViewerProps) {
  const parsed = useMemo(() => tryParseApiEvidence(base64Data), [base64Data])

  if (!parsed) {
    return (
      <div className="text-xs text-gray-500 italic">
        Evidência de API inválida ou não disponível.
      </div>
    )
  }

  const statusCode = parsed.response?.statusCode ?? 0
  const ok = statusCode >= 200 && statusCode < 300

  return (
    <div className={`rounded-lg border ${compact ? 'p-2' : 'p-3'} bg-white border-slate-200`}>
      <div className="flex items-center gap-2 flex-wrap text-xs mb-2">
        <span className={`px-2 py-0.5 rounded-full font-semibold ${ok ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
          {parsed.request?.method || 'HTTP'} {statusCode || '-'}
        </span>
        <span className="text-slate-600 truncate max-w-[520px]">{parsed.request?.url}</span>
        <span className="text-slate-500">⏱ {parsed.response?.durationMs ?? 0}ms</span>
      </div>
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-2">
        <div>
          <p className="text-[11px] font-semibold text-slate-600 mb-1">Request Body</p>
          <pre className="text-[11px] bg-slate-900 text-slate-100 rounded p-2 overflow-auto max-h-44">{prettyJson(parsed.request?.body || '')}</pre>
        </div>
        <div>
          <p className="text-[11px] font-semibold text-slate-600 mb-1">Response Body</p>
          <pre className="text-[11px] bg-slate-900 text-slate-100 rounded p-2 overflow-auto max-h-44">{prettyJson(parsed.response?.body || '')}</pre>
        </div>
      </div>
    </div>
  )
}
