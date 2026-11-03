# ДЗ 2 — Веб-сервисы

Сервис для хранения информации о товарах. Данные хранятся в памяти.

## Что есть

- gRPC и HTTP ручки: создать товар, получить товар по id, получить список с фильтрами и пагинацией
- Interceptor для логирования запросов и ответов (`LoggingInterceptor`)
- Middleware для обработки ошибок (`ExceptionMiddleware`)
- Interceptor для обработки ошибок в gRPC (`ExceptionInterceptor`)
- Валидация через FluentValidation
- Swagger, gRPC ручки в Swagger через JSON transcoding
- Консольный клиент (`ProductsClient`)
- Юнит тесты на xUnit (`ProductsApi.Tests`)

## Запуск

```
dotnet run --project ProductsApi
```

- http://localhost:5000/swagger — Swagger
- http://localhost:5000/api/products — HTTP
- http://localhost:5000/grpc/products — gRPC через JSON transcoding
- http://localhost:5001 — gRPC

Клиент (сервис должен быть запущен):

```
dotnet run --project ProductsClient
```

Тесты:

```
dotnet test
```

## Фильтры

`GET /api/products?createdFrom=2026-11-01&createdTo=2026-11-30&type=Food&warehouse=1&page=1&pageSize=10`

Виды товара: `General`, `HouseholdChemicals`, `Electronics`, `Food`
