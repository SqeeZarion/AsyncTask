# 🚀 AsyncTask – Asynchronous HTTP Task Processing Service

**AsyncTask** — This is a service for asynchronous execution of HTTP requests in the background using  
**BackgroundService**, **Clean Architecture**, **EF Core**, **Task Queue (Channel)** та **REST API**.

The project shows:
- clean architecture
- async task processing
- Separation of API, business logic, and infrastructure
- working with queues and background worker
- preserving statuses in SQLite
- returning results via REST API

## Architecture

```
AsyncTask/
├── Api/                  → Controllers, DTO, Swagger
├── Application/
│   ├── Interfaces/       → Contracts
│   ├── Queue/            → ITaskQueue + Channel
│   └── Services/         → TaskService
├── BackgroundWorkers/    → TaskWorker (BackgroundService)
├── Domain/               → Сутності TaskEntity + Enum TaskStatus
└── Infrastructure/
    ├── Repositories/     → EF Core Repo
    └── TaskDbContext.cs  → Context DB
```

## 🔌 REST API

### POST /api/tasks
```json
{
  "url": "https://example.com"
}
```

### GET /api/tasks/{id}
Returns Pending / Running / Completed / Failed.

## How to start

```
dotnet restore
dotnet ef database update --project Infrastructure --startup-project Api
dotnet run --project Api
```

Swagger:
```
http://localhost:5000/swagger
https://localhost:7264/swagger

