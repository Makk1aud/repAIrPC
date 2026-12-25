# repAIrPC

**Локальная диагностика ПК по описанию проблемы и фотографиям.** Укажите процессор и видеокарту, опишите симптомы и приложите снимки. Qwen предложит вероятную причину сбоя и подскажет, что проверить в первую очередь.

[Быстрый старт](#быстрый-старт) · [Архитектура](#архитектура) · [HTTP API](#http-api) · [Разработка](#разработка) · [Решение проблем](#решение-проблем)

![Форма repAIrPC с примером заявки о пропавшем изображении после замены видеокарты](docs/images/new-request.png)

## Как пользоваться

1. Откройте **Новую заявку**. Укажите модели CPU и GPU, когда возникла проблема и какие проверки вы уже выполнили. На описание отведено 1000 символов.
2. При необходимости добавьте до трёх изображений JPG или PNG общим размером до 28 МиБ. Можно выбрать файлы, перетащить их в форму или вставить скриншот через `Ctrl+V`.
3. Отправьте заявку и сохраните ссылку или ID. Страницу можно закрыть — обработка продолжится на сервере.
4. Вернитесь по ссылке или введите ID в разделе **Проверить статус**. Открытая страница запрашивает результат каждые 5 секунд.

Модель опирается на описание и снимки. Прямого доступа к датчикам и журналам компьютера у неё нет. Считайте ответ диагностической гипотезой.

## Быстрый старт

Понадобятся Git, Docker с Linux-контейнерами и Docker Compose. В Windows используйте Docker Desktop с WSL 2. Для запуска через Docker устанавливать .NET и Node.js на хост не нужно.

```sh
git clone https://github.com/Makk1aud/repAIrPC.git
cd repAIrPC
```

Выберите один из двух вариантов. Все команды ниже выполняются из корня репозитория, если не указан другой каталог.

### Попробовать интерфейс без GPU

```sh
docker compose -f src/RepairPC.Api/compose.yaml up -d --build repairpc.web
```

Откройте [http://localhost:5173](http://localhost:5173). Вместе с UI запустятся API, PostgreSQL и MinIO. Можно создавать заявки и загружать фотографии. **Заявки останутся в очереди**, пока вы не запустите Worker и Qwen.

### Запустить диагностику с Qwen

Для [текущей конфигурации Compose](src/RepairPC.Api/compose.yaml) нужен доступ Docker к NVIDIA GPU с поддержкой CUDA. Модель запускается через llama.cpp. Если на компьютере уже работает отдельный сервер на порту `9931`, сначала остановите его.

Поместите в один каталог два файла из [OpenUncensored/Qwen4-35B-A3B-Uncensored-GGUF](https://huggingface.co/OpenUncensored/Qwen4-35B-A3B-Uncensored-GGUF). Вместе они занимают около 37 ГБ на диске.

| Файл | Назначение |
| --- | --- |
| `Qwen4-35B-A3B-Uncensored-Q4_K_M.gguf` | Веса языковой модели |
| `mmproj-Qwen4-35B-A3B-Uncensored-BF16.gguf` | Обработка изображений |

Compose подключает каталог только для чтения. Файлы модели автоматически не скачиваются. По умолчанию используется снимок из кэша Hugging Face, указанный в `compose.yaml`. Для другого пути задайте `QWEN_MODEL_DIR` в той же сессии терминала.

**PowerShell**

```powershell
$env:QWEN_MODEL_DIR = 'E:\Models\QwenGGUF'
```

**Bash**

```bash
export QWEN_MODEL_DIR="$HOME/models/QwenGGUF"
```

Запустите все шесть сервисов и проверьте готовность модели. Первая загрузка может занять несколько минут.

```sh
docker compose -f src/RepairPC.Api/compose.yaml up -d --build
docker compose -f src/RepairPC.Api/compose.yaml ps
curl http://127.0.0.1:9931/health
```

После ответа `{"status":"ok"}` Worker сможет обрабатывать заявки. Если вы начали с запуска без GPU, уже созданные заявки останутся в базе.

> [!WARNING]
> Конфигурация рассчитана на локальную разработку. В репозитории есть тестовые пароли, API не требует авторизации, а порт `5001` опубликован на всех сетевых интерфейсах. Qwen разрешено загружать изображения по внутренним адресам. Используйте доверенную сеть и не открывайте сервисы в интернет.

## Архитектура

```mermaid
flowchart LR
    UI["React + Nginx"] -->|"/api/v1"| API["ASP.NET Core"]
    API -->|Заявки| DB[("PostgreSQL")]
    API -->|Фотографии| S3[("MinIO")]
    Worker[".NET Worker"] <-->|Очередь и ответы| DB
    Worker -->|Список вложений| S3
    Worker -->|Вопрос и ссылки| Qwen["Qwen · llama.cpp"]
    Qwen -->|Чтение фото| S3
```

API применяет миграции EF Core при старте. Worker ждёт готовности PostgreSQL, MinIO и Qwen. Затем выбирает по одной заявке со статусом `Pending`, начиная с самой старой. Если очередь пуста, следующая проверка происходит через 10 секунд.

Для каждой заявки Worker объединяет [системные инструкции](src/RepairPC.Api/RepairPC.RequestProcessingService/Prompt/PromptGenerator.cs), конфигурацию ПК и вопрос пользователя. Изображения Qwen получает напрямую из закрытого бакета MinIO по подписанным ссылкам со сроком действия 5 минут.

| Сервис | Адрес на компьютере | Внутри Compose |
| --- | --- | --- |
| Веб-интерфейс | [localhost:5173](http://localhost:5173) | `repairpc.web:80` |
| API | [localhost:5001/api/v1/Setup](http://localhost:5001/api/v1/Setup) | `repairpc.api:8080` |
| Worker | Без HTTP-порта | `repairpc.worker` |
| Qwen | [127.0.0.1:9931/health](http://127.0.0.1:9931/health) | `qwen:8080` |
| PostgreSQL | `localhost:5433` | `postgres-db:5432` |
| MinIO | [Консоль](http://localhost:9001) · S3 API на `localhost:9000` | `minio:9000`, `minio:9001` |

## HTTP API

UI отправляет запросы через Nginx. К API можно обратиться напрямую по адресу `http://localhost:5001/api/v1`.

| Ресурс | Список и создание | Чтение, изменение и удаление |
| --- | --- | --- |
| [Конфигурации ПК](src/RepairPC.Api/RepairPC.Api/Controllers/SetupController.cs) | `GET`, `POST /Setup` | `GET`, `PUT`, `DELETE /Setup/{setupId}` |
| [Заявки](src/RepairPC.Api/RepairPC.Api/Controllers/RequestController.cs) | `GET`, `POST /Request` | `GET`, `PUT`, `DELETE /Request/{requestId}` |

### Создать заявку из PowerShell 7

Сначала создайте конфигурацию ПК через JSON. Затем передайте её ID и вопрос как `multipart/form-data`, даже если фотографий нет.

```powershell
$api = 'http://localhost:5001/api/v1'
$setup = Invoke-RestMethod "$api/Setup" -Method Post -ContentType 'application/json' -Body (@{
    cpuName = 'AMD Ryzen 5 7600'
    gpuName = 'NVIDIA GeForce RTX 4070'
} | ConvertTo-Json)

$form = @{
    setupId = $setup.setupId
    questionBody = 'После замены видеокарты монитор пишет «Нет сигнала». Что проверить?'
}
# Для отправки фотографий раскомментируйте строку и укажите пути к файлам.
# $form.files = Get-Item .\board.jpg, .\screen.png

$ticket = Invoke-RestMethod "$api/Request" -Method Post -Form $form
Invoke-RestMethod "$api/Request/$($ticket.requestId)" |
    Select-Object requestId, status, answerBody, answerDate
```

Повторите последний запрос, чтобы получить результат. Статус меняется с `Pending` на `Processing`, затем на `Completed` или `Failed`. Ответ и время его сохранения в UTC записывает Worker. Ошибки API возвращаются в формате Problem Details с полем `traceId` для поиска события в логах Serilog.

## Разработка

- [Серверное решение](src/RepairPC.Api/RepairPC.Api.slnx) — .NET 11, ASP.NET Core, MediatR, EF Core и PostgreSQL 17.
- [Фоновый сервис](src/RepairPC.Api/RepairPC.RequestProcessingService) — выборка заявок и работа с моделью через `/v1/chat/completions`.
- [Веб-клиент](src/RepairPC.Web/README.md) — React, TypeScript и Vite. Для локальной разработки используйте Node.js 24.

Сборка серверных проектов и проверка клиента из корня репозитория

```sh
dotnet build src/RepairPC.Api/RepairPC.Api.slnx
cd src/RepairPC.Web
npm ci
npm run build
node --test test/api.mjs
```

Для разработки UI выполните `npm run dev` в каталоге клиента. По умолчанию Vite обращается к API на `http://localhost:5214`. Если API запущен через Docker, задайте `API_URL=http://localhost:5001`. Освободите порт `5173`, если его занимает контейнер `repairpc.web`.

## Данные и остановка

| Каталог на хосте | Содержимое |
| --- | --- |
| `src/RepairPC.Api/pgdata/` | PostgreSQL — конфигурации, заявки, статусы и ответы |
| `src/RepairPC.Api/minio_data/` | MinIO — вложения, метаданные и служебные файлы |

Оба каталога подключены через bind mount и исключены из Git. Команда остановки удаляет контейнеры, но оставляет данные в этих каталогах.

```sh
docker compose -f src/RepairPC.Api/compose.yaml down
```

Перед переносом или удалением проекта сохраните резервную копию базы и объектов MinIO. Для работы с вложениями используйте консоль MinIO или S3 API. Ручное изменение внутренних файлов хранилища может повредить данные.

## Решение проблем

| Симптом | Что проверить |
| --- | --- |
| Qwen не запускается | Проверьте путь `QWEN_MODEL_DIR`, имена обоих GGUF-файлов, доступ Docker к GPU и свободен ли порт `9931`. |
| Заявка остаётся в `Pending` | Проверьте `/health` модели и состояние `repairpc.worker`. В режиме без GPU очередь не обрабатывается. |
| Заявка долго остаётся в `Processing` | Проверьте логи Worker. После прерывания генерации автоматического возврата такой заявки в очередь пока нет. |
| В интерфейсе долго нет ответа | Проверьте `status` через API. Worker выбирает только `Pending` и не повторяет `Failed` автоматически. |
| При загрузке фото возвращается 503 | Проверьте состояние MinIO и наличие бакета `repairpc`. |

```sh
docker compose -f src/RepairPC.Api/compose.yaml logs --tail=100 -f repairpc.api repairpc.worker qwen minio
```
