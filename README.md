# repAIrPC

## Запуск в Docker

Для локального запуска нужны Docker Compose с поддержкой `gpus: all`, Linux-контейнеры и доступ Docker к NVIDIA GPU. В Windows используйте Docker Desktop с WSL 2. Перед запуском остановите отдельный сервер Qwen на порту 9931.

Из корня репозитория выполните

```powershell
docker compose -f src/RepairPC.Api/compose.yaml up -d --build
```

Откройте [веб-интерфейс](http://localhost:5173). Контейнер `repairpc.web` раздаёт сборку React через Nginx и передаёт запросы `/api/v1/` в API. Отдельно запускать Vite не нужно.

Qwen использует существующий снимок модели из кэша Hugging Face и монтирует каталог только для чтения. Если файлы лежат в другом каталоге, перед запуском укажите его в PowerShell через `$env:QWEN_MODEL_DIR = 'E:\Models\QwenGGUF'`. В каталоге необходимы оба файла:

- `Qwen4-35B-A3B-Uncensored-Q4_K_M.gguf`
- `mmproj-Qwen4-35B-A3B-Uncensored-BF16.gguf`

| Сервис | На компьютере | Внутри Compose |
| --- | --- | --- |
| UI | http://localhost:5173 | http://repairpc.web |
| API | http://localhost:5001 | http://repairpc.api:8080 |
| Qwen | http://127.0.0.1:9931/health | http://qwen:8080 |
| PostgreSQL | localhost:5433 | postgres-db:5432 |
| MinIO | http://localhost:9000 | http://minio:9000 |
| MinIO Console | http://localhost:9001 | http://minio:9001 |

API применяет миграции при старте. Worker ждёт готовности PostgreSQL, MinIO и Qwen. Загрузка модели может занять несколько минут. Для подписанных ссылок MinIO серверу Qwen разрешён доступ к внутренним адресам. Используйте только доверенные источники изображений и не публикуйте порт Qwen во внешнюю сеть.

```powershell
docker compose -f src/RepairPC.Api/compose.yaml ps
docker compose -f src/RepairPC.Api/compose.yaml logs -f qwen repairpc.worker
docker compose -f src/RepairPC.Api/compose.yaml down
```

### Хранение данных PostgreSQL

PostgreSQL 17 хранит базу в каталоге `src/RepairPC.Api/pgdata` на компьютере. Compose подключает его к `PGDATA` контейнера. Данные сохраняются при перезапуске, пересборке и после `docker compose down` с последующим `up` из того же каталога проекта.

Каталог исключён из Git. В новой копии репозитория без `pgdata` PostgreSQL создаст пустую базу. Перед переносом проекта или удалением каталога сделайте резервную копию базы.

### Хранение данных MinIO

Compose подключает `src/RepairPC.Api/minio_data` к `/bitnami/minio/data`. При пересоздании контейнера бакеты и объекты сохраняются. Каталог исключён из Git и контекста Docker-сборки.

Работайте с объектами через MinIO Console или S3 API. В каталоге находятся внутренние файлы MinIO, включая метаданные и учётные данные. Не изменяйте их вручную и не публикуйте каталог. Для переноса используйте S3 API либо копируйте весь каталог при остановленном MinIO с сохранением владельцев и прав.
