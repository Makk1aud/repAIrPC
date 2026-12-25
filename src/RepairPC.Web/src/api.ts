export type Setup = { cpuName: string; gpuName: string }
export type Ticket = {
  requestId: string
  questionBody: string
  answerBody: string | null
  setupResponse: Setup
}

export const validId = /^[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}$/i

async function api<T>(path: string, data?: Setup | FormData, signal?: AbortSignal): Promise<T> {
  const timeout = AbortSignal.timeout(data instanceof FormData && data.has('files') ? 90_000 : 15_000)
  const response = await fetch('/api/v1/' + path, {
    signal: signal ? AbortSignal.any([signal, timeout]) : timeout,
    cache: 'no-store',
    ...(data && {
      method: 'POST',
      headers: data instanceof FormData ? undefined : { 'Content-Type': 'application/json' },
      body: data instanceof FormData ? data : JSON.stringify(data),
    }),
  })
  if (!response.ok) throw new Error(String(response.status))
  return response.json()
}

export async function createTicket(setup: Setup, questionBody: string, files: readonly File[] = []) {
  const { setupId } = await api<{ setupId: string }>('Setup', setup)
  if (!validId.test(setupId)) throw new Error('Invalid setup ID')
  const form = new FormData()
  form.set('setupId', setupId)
  form.set('questionBody', questionBody)
  for (const file of files) form.append('files', file)
  const ticket = await api<Ticket>('Request', form)
  if (!validId.test(ticket.requestId)) throw new Error('Invalid request ID')
  return ticket
}

export function readTicket(id: string, signal: AbortSignal) {
  return api<Ticket>('Request/' + id, undefined, signal)
}

