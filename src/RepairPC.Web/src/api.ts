export type Setup = { cpuName: string; gpuName: string }
export type Ticket = {
  requestId: string
  questionBody: string
  answerBody: string | null
  setupResponse: Setup
}

export const validId = /^[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}$/i

async function api<T>(path: string, data?: object, signal?: AbortSignal): Promise<T> {
  const timeout = AbortSignal.timeout(15000)
  const response = await fetch('/api/v1/' + path, {
    signal: signal ? AbortSignal.any([signal, timeout]) : timeout,
    cache: 'no-store',
    ...(data && {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    }),
  })
  if (!response.ok) throw new Error(String(response.status))
  return response.json()
}

export async function createTicket(setup: Setup, questionBody: string) {
  const { setupId } = await api<{ setupId: string }>('Setup', setup)
  if (!validId.test(setupId)) throw new Error('Invalid setup ID')
  const ticket = await api<Ticket>('Request', { setupId, questionBody })
  if (!validId.test(ticket.requestId)) throw new Error('Invalid request ID')
  return ticket
}

export function readTicket(id: string, signal: AbortSignal) {
  return api<Ticket>('Request/' + id, undefined, signal)
}

