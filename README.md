# Разработка корпоративных приложений — лабораторная работа №3

## Вариант 45

Предметная область: гостиница.
База данных: MS SQL Server.
Средство связи для лабораторной №4: NATS.

## Реализовано

- объектно-ориентированная доменная модель гостиницы;
- REST API и аналитические endpoints;
- хранилище MS SQL Server через EF Core;
- миграции и первичное заполнение базы;
- Aspire 13.5 для запуска API и MS SQL Server;
- unit-тесты LINQ-запросов на xUnit v3;
- GitHub Actions для сборки и тестов.

## Проекты

- `Hotel.Domain` — доменные сущности и общий репозиторий.
- `Hotel.Infrastructure.EFCore` — `DbContext`, EF Core репозиторий и миграции.
- `Hotel.Application.Contracts` — DTO-контракты.
- `Hotel.application` — прикладные сервисы и аналитические запросы.
- `Hotel.Api` — ASP.NET Core REST API с OpenAPI.
- `Hotel.AppHost` — Aspire AppHost с MS SQL Server и API.
- `Hotel.ServiceDefaults` — общие health checks и telemetry-настройки Aspire.
- `Hotel.Tests` — unit-тесты доменной логики.

## Запуск через Aspire

Требуется установленный Docker Desktop или совместимый Docker runtime.

```powershell
dotnet run --project Hotel.AppHost/Hotel.AppHost.csproj
```

AppHost запускает контейнер MS SQL Server и серверное приложение. Миграции применяются автоматически при старте API.

## Основные endpoints

- `api/clients` — CRUD клиентов.
- `api/roomtypes` — CRUD типов номеров.
- `api/rooms` — CRUD номеров.
- `api/bookings` — CRUD бронирований.
- `api/analytics/clients-by-room-type/{roomTypeId}`.
- `api/analytics/booked-rooms?date=2024-07-05`.
- `api/analytics/top-booked-rooms?count=5`.
- `api/analytics/booking-counts`.
- `api/analytics/top-clients?count=5`.

OpenAPI-документ API доступен по маршруту `/openapi/v1.json`.

## Миграции EF Core

```powershell
dotnet ef migrations add MigrationName --project Hotel.Infrastructure.EFCore/Hotel.Infrastructure.EFCore.csproj --startup-project Hotel.Api/Hotel.Api.csproj --context HotelDbContext
dotnet ef database update --project Hotel.Infrastructure.EFCore/Hotel.Infrastructure.EFCore.csproj --startup-project Hotel.Api/Hotel.Api.csproj --context HotelDbContext
```

## Проверка

```powershell
dotnet build Hotel.slnx
dotnet test Hotel.Tests/Hotel.Domain.Tests.csproj
```
