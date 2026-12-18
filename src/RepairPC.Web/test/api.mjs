import { createServer } from 'node:http'
import { once } from 'node:events'
import assert from 'node:assert/strict'
import { test } from 'node:test'
import { mkdtemp, readFile, readdir, rm } from 'node:fs/promises'
import { tmpdir } from 'node:os'
import { join } from 'node:path'
import { setTimeout as delay } from 'node:timers/promises'
import { createServer as viteServer } from 'vite'
import { createTicket, readTicket } from '../src/api.ts'

test('Vite forwards setup, request and status calls', async t => {
  const setupId = 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'
  const requestId = 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb'
  const calls = []
  const dir = await mkdtemp(join(tmpdir(), 'repairpc-test-'))
  process.env.API_LOG_DIR = dir
  t.after(() => rm(dir, { recursive: true, force: true }))
  const api = createServer(async (req, res) => {
    if (req.url.includes('missing')) return res.writeHead(404).end()
    if (req.url.includes('disconnect')) return req.socket.destroy()
    let body = ''
    for await (const chunk of req) body += chunk
    calls.push([req.method, req.url, body && JSON.parse(body)])
    res.setHeader('Content-Type', 'application/json')
    res.end(JSON.stringify(calls.length === 1 ? { setupId } :
      { requestId, answerBody: calls.length === 4 ? 'Готово' : null }))
  })
  api.listen(0, '127.0.0.1')
  await once(api, 'listening')
  t.after(() => api.close())
  process.env.API_URL = 'http://127.0.0.1:' + api.address().port
  const vite = await viteServer({
    logLevel: 'silent',
    optimizeDeps: { noDiscovery: true, include: [] },
    server: { host: '127.0.0.1', hmr: false },
  })
  t.after(() => vite.close())
  await vite.listen()
  const original = globalThis.fetch
  t.after(() => { globalThis.fetch = original })
  globalThis.fetch = (path, options) => original(new URL(path, vite.resolvedUrls.local[0]), options)
  const setup = { cpuName: 'CPU', gpuName: 'GPU' }
  const ticket = await createTicket(setup, 'Ошибка')
  const signal = new AbortController().signal
  assert.equal((await readTicket(ticket.requestId, signal)).answerBody, null)
  assert.equal((await readTicket(ticket.requestId, signal)).answerBody, 'Готово')
  assert.deepEqual(calls, [
    ['POST', '/api/v1/Setup', setup],
    ['POST', '/api/v1/Request', { setupId, questionBody: 'Ошибка' }],
    ['GET', '/api/v1/Request/' + requestId, ''],
    ['GET', '/api/v1/Request/' + requestId, ''],
  ])
  await fetch('/api/v1/Request/missing?secret=private')
  await fetch('/api/v1/Request/disconnect')
  let lines = []
  for (let i = 0; i < 100; i++) {
    await delay(20)
    const files = await readdir(dir)
    const contents = await Promise.all(files.map(file => readFile(join(dir, file), 'utf8')))
    lines = contents.join('').trim().split('\n')
    if (lines.length === 6) {
      assert.deepEqual(files.map(f => f.split(/-\d/)[0]).sort(), ['http-errors', 'network-errors', 'success'])
      break
    }
  }
  assert.equal(lines.length, 6)
  assert.doesNotMatch(lines.join(''), /aaaaaaaa|bbbbbbbb|private|Ошибка|Готово/)
  assert.deepEqual(lines.map(line => JSON.parse(line).status).sort(), [200, 200, 200, 200, 404, null])
})

