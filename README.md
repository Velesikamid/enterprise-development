# Разработка корпоративных приложений — лабораторная работа №2

## Предметная область

Система бронирования гостиничных номеров. Модель содержит типы номеров, номера, клиентов и бронирования.

## Проекты

- `Hotel.Domain` — доменная модель и интерфейс репозитория.
- `Hotel.Infrastructure.InMemory` — хранилище в памяти с тестовым заполнением.
- `Hotel.Application.Contracts` — DTO-контракты.
- `Hotel.application` — прикладные сервисы и аналитические запросы.
- `Hotel.Api` — ASP.NET Core REST API с OpenAPI.
- `Hotel.Tests` — unit-тесты LINQ-запросов на xUnit v3.

## Запуск

```powershell
dotnet run --project Hotel.Api/Hotel.Api.csproj
```

API доступен на порту, указанном в `Hotel.Api/Properties/launchSettings.json`. OpenAPI-документ: `http://localhost:5110/openapi/v1.json`.

## Основные endpoints

- `api/clients` — CRUD клиентов.
- `api/roomtypes` — CRUD типов номеров.
- `api/rooms` — CRUD номеров.
- `api/bookings` — CRUD бронирований.
- `api/analytics/clients-by-room-type/{roomTypeId}` — клиенты по типу номера.
- `api/analytics/booked-rooms?date=2024-07-05` — занятые номера на дату.
- `api/analytics/top-booked-rooms?count=5` — топ бронируемых номеров.
- `api/analytics/booking-counts` — число бронирований по номерам.
- `api/analytics/top-clients?count=5` — топ клиентов по суммарной стоимости проживания.

## Проверка

```powershell
dotnet build Hotel.slnx
dotnet test Hotel.Tests/Hotel.Domain.Tests.csproj
```
