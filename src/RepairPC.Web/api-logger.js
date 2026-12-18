import { appendFile, mkdir } from 'node:fs/promises'
import { join } from 'node:path'

export function apiLogger(directory) {
  const pending = new WeakMap()
  let writes = Promise.resolve()

  function start(req, res) {
    if (!res) return
    const started = performance.now()
    const resource = req.url.split('?')[0].match(/^\/api\/v1\/(Setup|Request)(\/.*)?$/i)
    const route = resource
      ? '/api/v1/' + resource[1] + (resource[2] ? '/:id' : '')
      : '/api/v1/other'

    function record(category, status, errorCode) {
      if (!pending.delete(req)) return
      const timestamp = new Date().toISOString()
      const entry = {
        timestamp, method: req.method, route, status,
        durationMs: Math.round(performance.now() - started), errorCode,
      }
      const file = join(directory, category + '-' + timestamp.slice(0, 10) + '.jsonl')
      writes = writes.then(async () => {
        await mkdir(directory, { recursive: true })
        await appendFile(file, JSON.stringify(entry) + '\n', { mode: 0o600 })
      }).catch(error => console.error('API log write failed:', error.code))
    }

    pending.set(req, record)
    res.once('finish', () => {
      const status = res.statusCode
      record(status >= 400 ? 'http-errors' : 'success', status)
    })
    res.once('close', () => record('interrupted', null, 'CONNECTION_CLOSED'))
  }

  function configure(proxy) {
    proxy.on('error', (error, req) => {
      pending.get(req)?.('network-errors', null, error.code || 'PROXY_ERROR')
    })
  }

  return { bypass: start, configure }
}

