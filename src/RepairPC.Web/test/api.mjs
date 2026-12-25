import { createServer } from 'node:http'
import { once } from 'node:events'
import { buffer } from 'node:stream/consumers'
import assert from 'node:assert/strict'
import { test } from 'node:test'
import { mkdtemp, readFile, readdir, rm } from 'node:fs/promises'
import { tmpdir } from 'node:os'
import { join } from 'node:path'
import { setTimeout as delay } from 'node:timers/promises'
import { createServer as viteServer } from 'vite'
import { createTicket, readTicket } from '../src/api.ts'

test('Vite forwards setup, requests with and without images, and status calls', async t => {
  const setupId = 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'
  const requestId = 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb'
  const calls = []
  const dir = await mkdtemp(join(tmpdir(), 'repairpc-test-'))
  process.env.API_LOG_DIR = dir
  t.after(() => rm(dir, { recursive: true, force: true }))
  const api = createServer(async (req, res) => {
    if (req.url.includes('missing')) return res.writeHead(404).end()
    if (req.url.includes('disconnect')) return req.socket.destroy()
    const body = await buffer(req)
    const type = req.headers['content-type']
    if (req.url === '/api/v1/Request') {
      assert.match(type, /^multipart\/form-data; boundary=/)
      const form = await new Response(body, { headers: { 'Content-Type': type } }).formData()
      const files = await Promise.all(form.getAll('files').map(async file => ({
        name: file.name, type: file.type, bytes: await file.bytes(),
      })))
      form.delete('files')
      calls.push([req.method, req.url, Object.fromEntries(form), files])
    } else {
      calls.push([req.method, req.url, body.length ? JSON.parse(body.toString()) : ''])
    }
    res.setHeader('Content-Type', 'application/json')
    res.end(JSON.stringify(req.url === '/api/v1/Setup' ? { setupId } :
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
  const images = [
    { name: 'screen.png', type: 'image/png', bytes: Uint8Array.of(137, 80, 78, 71, 0) },
    { name: 'board.jpg', type: 'image/jpeg', bytes: Uint8Array.of(255, 216, 255, 217) },
  ]
  await createTicket(setup, 'Ошибка', images.map(({ name, type, bytes }) => new File([bytes], name, { type })))
  assert.deepEqual(calls, [
    ['POST', '/api/v1/Setup', setup],
    ['POST', '/api/v1/Request', { setupId, questionBody: 'Ошибка' }, []],
    ['GET', '/api/v1/Request/' + requestId, ''],
    ['GET', '/api/v1/Request/' + requestId, ''],
    ['POST', '/api/v1/Setup', setup],
    ['POST', '/api/v1/Request', { setupId, questionBody: 'Ошибка' }, images],
  ])
  await fetch('/api/v1/Request/missing?secret=private')
  await fetch('/api/v1/Request/disconnect')
  let lines = []
  for (let i = 0; i < 100; i++) {
    await delay(20)
    const files = await readdir(dir)
    const contents = await Promise.all(files.map(file => readFile(join(dir, file), 'utf8')))
    lines = contents.join('').trim().split('\n')
    if (lines.length === 8) {
      assert.deepEqual(files.map(f => f.split(/-\d/)[0]).sort(), ['http-errors', 'network-errors', 'success'])
      break
    }
  }
  assert.equal(lines.length, 8)
  assert.doesNotMatch(lines.join(''), /aaaaaaaa|bbbbbbbb|private|Ошибка|Готово|screen\.png|board\.jpg/)
  assert.deepEqual(lines.map(line => JSON.parse(line).status).sort(), [200, 200, 200, 200, 200, 200, 404, null])
})

