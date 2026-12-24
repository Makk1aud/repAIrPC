# repAIrPC

## Запуск в Docker

Для локального запуска нужны Docker Compose с поддержкой `gpus: all`, Linux-контейнеры и доступ Docker к NVIDIA GPU. В Windows используйте Docker Desktop с WSL 2. Перед запуском остановите отдельный сервер Qwen на порту 9931.

Из корня репозитория выполните

```powershell
docker compose -f src/RepairPC.Api/compose.yaml up -d --build
```

Qwen использует существующий снимок модели из кэша Hugging Face и монтирует каталог только для чтения. Если файлы лежат в другом каталоге, перед запуском укажите его в PowerShell через `$env:QWEN_MODEL_DIR = 'E:\Models\QwenGGUF'`. В каталоге необходимы оба файла:

- `Qwen4-35B-A3B-Uncensored-Q4_K_M.gguf`
- `mmproj-Qwen4-35B-A3B-Uncensored-BF16.gguf`

| Сервис | На компьютере | Внутри Compose |
| --- | --- | --- |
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
