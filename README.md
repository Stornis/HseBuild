# HseBuild

Сделал по типу 11 семинара с гитфлик

## Запуск

```bash
docker compose up --build
```

Gatweay: http://localhost:8080  
Swagger gateway: http://localhost:8080/swagger

## Разрез ответственностей

| Сервис | Своё | Чужое |
|--------|------|-------|
| FileStoring | метаданные в Postgres | - |
| FileAnalysis | отчёты в своём Postgres + эвристика | файлы только к FileStoring |
| Gateway | осуществление Submit → Store → Analyze | своей БД нет |

У каждого бизнес-сервиса свой postgres.

## Структура

```
FileStoring/
  FileStoringService.Entities      — StoredFile
  FileStoringService.UseCases      — handlers + порты репозиториев + Mapperly ToDto
  FileStoringService.Infrastructure — EF DTO, DataMapper, Refit (у analysis), MigrationRunner
  FileStoringService.Presentation  — API endpoints
  FileStoringService.Host          — Program, OpenAPI
```

Межсервисные вызовы — **Refit** (IFileStoringApi, IFileAnalysisApi).

## Сценарий сдачи

1. Клиент `POST /api/submissions` → Gateway  
2. Gateway Refit → FileStoring `POST /files`  
3. Gateway Refit → FileAnalysis `POST /analyze`  
4. Analysis Refit → FileStoring `GET /files/{id}`
5. Gateway → `SubmissionResponse`

Сводка: `GET /api/assignments/{id}/reports`.

## Если Store или Analyze недоступен

- storing недоступен → `503 { "error": "File storing service unavailable" }`  
- analysis недоступен → `503 { "error": "File analysis service unavailable" }`  
- таймаут → `504`

## Эвристика

Пустой файл / zip только из README / нет `.csproj|.sln|Program.cs|Dockerfile` → Failed. 

Иначе Success.

## ИИ

Просил доработать/создать по идее(postman, docker, некоторые .cs) файлы и помочь разобраться с архитектурой. index.html просил сгенерировать полностью. 
