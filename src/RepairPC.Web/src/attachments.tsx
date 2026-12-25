import { useEffect, useRef, useState, type DragEvent } from 'react'

const formats = ['image/jpeg', 'image/png']
const maxCount = 3
const maxBytes = 28 * 1024 * 1024

type Props = {
  files: File[]
  disabled: boolean
  onChange: (files: File[]) => void
  onChecking: (checking: boolean) => void
}

function Thumbnail({ file }: { file: File }) {
  const [src, setSrc] = useState<string>()
  useEffect(() => {
    const url = URL.createObjectURL(file)
    setSrc(url)
    return () => URL.revokeObjectURL(url)
  }, [file])
  return <img src={src} alt="" />
}

export function Attachments({ files, disabled, onChange, onChecking }: Props) {
  const picker = useRef<HTMLInputElement>(null)
  const [dragging, setDragging] = useState(false)
  const [error, setError] = useState('')

  async function add(selected: File[]) {
    if (disabled || !selected.length) return
    const next = [...files, ...selected]
    if (next.length > maxCount) return setError('Можно прикрепить не более трёх изображений.')
    if (selected.some(file => !formats.includes(file.type)))
      return setError('Выберите изображения в формате JPG или PNG.')
    if (next.reduce((sum, file) => sum + file.size, 0) > maxBytes)
      return setError('Общий размер изображений превышает 28 МиБ. Выберите файлы меньшего размера.')

    setError('')
    onChecking(true)
    try {
      for (const file of selected) {
        const image = new Image()
        image.src = URL.createObjectURL(file)
        try {
          await image.decode()
        } catch {
          setError('Не удалось открыть «' + file.name + '». Выберите другое изображение.')
          return
        } finally {
          URL.revokeObjectURL(image.src)
        }
      }
      onChange(next)
    } finally {
      onChecking(false)
    }
  }

  useEffect(() => {
    function paste(event: ClipboardEvent) {
      const pasted = Array.from(event.clipboardData?.files ?? [])
      if (pasted.length) {
        event.preventDefault()
        void add(pasted)
      }
    }
    document.addEventListener('paste', paste)
    return () => document.removeEventListener('paste', paste)
  })

  function drag(event: DragEvent) {
    event.preventDefault()
    if (!disabled) setDragging(true)
  }

  return <section className="attachments" aria-label="Изображения"
    onDragOver={drag}
    onDragLeave={e => { if (!e.currentTarget.contains(e.relatedTarget as Node | null)) setDragging(false) }}
    onDrop={e => {
      e.preventDefault()
      setDragging(false)
      void add(Array.from(e.dataTransfer.files))
    }}>
    <input type="file" ref={picker} hidden multiple accept={formats.join(',')}
      disabled={disabled || files.length === maxCount}
      onChange={event => {
        const selected = Array.from(event.target.files ?? [])
        event.target.value = ''
        void add(selected)
      }} />
    <div className={'upload' + (dragging ? ' dragging' : '')}>
      <button type="button" className="attach" disabled={disabled || files.length === maxCount}
        aria-describedby="image-limit" onClick={() => picker.current?.click()}>
        <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M21 11.5 12 20.5a6.36 6.36 0 0 1-9-9l10-10a4.24 4.24 0 0 1 6 6L9 17.5a2.12 2.12 0 0 1-3-3L15 5.5"/></svg>
        {files.length === maxCount ? 'Фото добавлены' : 'Прикрепить фото'}
      </button>
      <small id="image-limit">JPG, PNG · до 28 МиБ всего</small>
      <small aria-live="polite">{files.length} / {maxCount}</small>
    </div>
    {files.length > 0 && <ul className="previews">
      {files.map((file, index) => <li key={index}>
        <Thumbnail file={file} />
        <span title={file.name}>{file.name}</span>
        <button type="button" disabled={disabled} aria-label={'Удалить ' + file.name}
          onClick={() => {
            setError('')
            onChange(files.filter((_, i) => i !== index))
          }}>
          <svg viewBox="0 0 24 24" aria-hidden="true"><path d="m6 6 12 12M6 18 18 6"/></svg>
        </button>
      </li>)}
    </ul>}
    <p role="alert">{error}</p>
  </section>
}
