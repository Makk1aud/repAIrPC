import { useEffect, useState, type FormEvent } from 'react'
import { createRoot } from 'react-dom/client'
import { createTicket, readTicket, validId, type Ticket } from './api'
import { Attachments } from './attachments'

function NewRequest() {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [count, setCount] = useState(0)
  const [files, setFiles] = useState<File[]>([])
  const [checking, setChecking] = useState(false)

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busy || checking) return
    const data = new FormData(event.currentTarget)
    const value = (name: string) => String(data.get(name) ?? '').trim()
    const cpuName = value('cpuName')
    const gpuName = value('gpuName')
    const question = value('questionBody')
    if (!cpuName || !gpuName || !question) {
      setError('Заполните конфигурацию и опишите проблему.')
      return
    }
    setBusy(true)
    setError('')
    try {
      const ticket = await createTicket({ cpuName, gpuName }, question, files)
      location.hash = 'ticket/' + ticket.requestId
    } catch (err) {
      setError(err instanceof Error && err.message === '413'
        ? 'Слишком большой объём вложений. Уменьшите размер изображений.'
        : 'Не удалось подтвердить отправку. Проверьте подключение к серверу.')
    } finally {
      setBusy(false)
    }
  }

  return <form id="create" onSubmit={submit}>
    <h2><svg viewBox="0 0 24 24"><rect x="2" y="3" width="20" height="14" rx="2"/><path d="M12 17v4m-5 0h10"/></svg>Конфигурация ПК</h2>
    <div className="grid">
      <label>Процессор <span>(CPU)</span>
        <span className="field"><svg viewBox="0 0 24 24"><rect x="5" y="5" width="14" height="14" rx="2"/><path d="M9 9h6v6H9zM9 2v3m6-3v3M9 19v3m6-3v3M2 9h3m-3 6h3m14-6h3m-3 6h3"/></svg>
          <input name="cpuName" required maxLength={128} placeholder="Например, Intel Core i5-12400F" />
        </span>
      </label>
      <label>Видеокарта <span>(GPU)</span>
        <span className="field"><svg viewBox="0 0 24 24"><path d="M2 4v16M2 6h19v11H2m5 0v2h9v-2"/><circle cx="8" cy="11.5" r="3"/><circle cx="16" cy="11.5" r="3"/></svg>
          <input name="gpuName" required maxLength={128} placeholder="Например, NVIDIA RTX 3060" />
        </span>
      </label>
    </div>
    <hr />
    <h2><svg viewBox="0 0 24 24"><path d="M21 14a4 4 0 0 1-4 4H9l-6 4V7a4 4 0 0 1 4-4h10a4 4 0 0 1 4 4zM8 8h8m-8 5h5"/></svg>Описание проблемы</h2>
    <div className="description">
      <textarea aria-label="Описание проблемы" onChange={e => setCount(e.target.value.length)} name="questionBody" required maxLength={1000} placeholder="Расскажите, что произошло, когда появилась проблема и что вы уже пробовали сделать…"></textarea>
      <small id="count">{count} / 1000</small>
    </div>
    <Attachments files={files} onChange={setFiles} disabled={busy || checking} onChecking={setChecking} />
    <p role="alert">{error}</p>
    <div className="actions">
      <small><svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="9"/><path d="M12 11v5m0-9v.4"/></svg>После отправки вы получите ID заявки</small>
      <button disabled={busy || checking}>{busy ? "Отправляем…" : checking ? "Проверяем фото…" : "Отправить заявку"} <svg viewBox="0 0 24 24"><path d="M4 12h16m-7-7 7 7-7 7"/></svg></button>
    </div>
  </form>
}

function Lookup() {
  const [error, setError] = useState('')
  return <form id="lookup" onSubmit={event => {
    event.preventDefault()
    const id = String(new FormData(event.currentTarget).get('requestId')).trim()
    if (validId.test(id)) location.hash = 'ticket/' + id
    else setError('Проверьте формат ID. Вставьте все 36 символов вместе с дефисами.')
  }}>
    <label>ID заявки<input name="requestId" placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx" required /></label>
    <p role="alert">{error}</p>
    <button>Проверить статус</button>
  </form>
}

function Status({ id }: { id: string }) {
  const [ticket, setTicket] = useState<Ticket>()
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    let timer: number
    async function refresh() {
      try {
        const result = await readTicket(id, controller.signal)
        if (controller.signal.aborted) return
        setTicket(result)
        setError('')
        if (result.answerBody?.trim()) return
      } catch (err) {
        if (controller.signal.aborted) return
        setError(err instanceof Error && err.message === '404'
          ? 'Заявка не найдена. Проверьте ID.'
          : 'Не удалось получить заявку. Проверьте ID и доступность сервера.')
        return
      }
      timer = window.setTimeout(refresh, 5000)
    }
    refresh()
    return () => {
      controller.abort()
      clearTimeout(timer)
    }
  }, [id, attempt])

  async function copy() {
    try {
      await navigator.clipboard.writeText(id)
      setMessage('ID скопирован')
    } catch {
      setMessage('Выделите ID и скопируйте его вручную.')
    }
  }

  const answer = ticket?.answerBody?.trim()
  return <article>
    <h2>ID заявки</h2>
    <div className="ticket">
      <input readOnly aria-label="ID заявки" value={id} onFocus={e => e.target.select()} />
      <button onClick={copy}>Скопировать</button>
    </div>
    <p role="status">{message}</p>
    <hr />
    {error ? <>
      <p role="alert">{error}</p>
      <div className="actions">
        <a href="#lookup">Ввести другой ID</a>
        <button onClick={() => { setError(''); setAttempt(n => n + 1) }}>Повторить</button>
      </div>
    </> : <div aria-live="polite">
      <h2 id="state">{answer ? 'Ответ готов' : ticket ? 'В обработке' : 'Проверяем статус…'}</h2>
      <p id="answer">{answer || (ticket && 'Проверяем статус каждые 5 секунд. Ответ появится здесь автоматически.')}</p>
    </div>}
    {ticket && <details>
      <summary>Данные заявки</summary>
      <p>{ticket.setupResponse?.cpuName} · {ticket.setupResponse?.gpuName}</p>
      <p>{ticket.questionBody}</p>
    </details>}
  </article>
}

function App() {
  const [route, setRoute] = useState(location.hash)
  useEffect(() => {
    const change = () => {
      setRoute(location.hash)
      window.scrollTo(0, 0)
    }
    window.addEventListener('hashchange', change)
    return () => window.removeEventListener('hashchange', change)
  }, [])
  const lookup = route === '#lookup' || route.startsWith('#ticket/')
  const id = route.slice('#ticket/'.length)
  const status = route.startsWith('#ticket/') && validId.test(id)
  const [title, lead] = status
    ? ['Статус заявки', 'Сохраните ID или ссылку на эту страницу, чтобы вернуться к заявке позже.']
    : lookup
      ? ['Проверить статус', 'Введите ID, который вы получили после отправки заявки.']
      : ['Диагностика ПК', 'Укажите конфигурацию компьютера и опишите проблему, чтобы получить рекомендации по её устранению.']

  return <>
<header>
  <div className="wrap">
    <a className="logo" href="#new"><svg viewBox="0 0 32 32"><rect x="2" y="4" width="28" height="21" rx="5"/><path d="M7 15h5l3-6 3 11 3-5h4M11 29h10"/></svg>rep<b>AI</b>r PC</a>
    <nav>
      <a href="#new" aria-current={!lookup ? "page" : undefined}><svg viewBox="0 0 24 24"><path d="M12 5v14M5 12h14"/></svg>Новая заявка</a>
      <a href="#lookup" aria-current={lookup ? "page" : undefined}><svg viewBox="0 0 24 24"><circle cx="10" cy="10" r="7"/><path d="m15 15 6 6"/></svg>Проверить статус</a>
    </nav>
  </div>
</header>
<main className="wrap">
  <div className="intro">
    <h1 >{title}</h1>
    <p id="lead">{lead}</p>
  </div>
  {status ? <Status key={id} id={id} /> : lookup ? <Lookup /> : <NewRequest />}
  </main>
  </>
}

createRoot(document.getElementById('root')!).render(<App />)

