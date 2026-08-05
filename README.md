# OutboxPOC

A proof-of-concept ASP.NET Core Web API that demonstrates the **transactional outbox pattern**: domain changes and integration events are saved in the same database transaction, then a background worker publishes pending outbox messages reliably.

## How it works

1. `POST /api/orders` creates an `Order` and an `OutboxMessage` (`OrderCreated`) in one `SaveChangesAsync` call.
2. `OutboxProcessor` (hosted background service) polls unprocessed outbox rows every 2 seconds.
3. `EventPublisher` publishes each message (logs to the console in this POC) and marks it processed.

If publishing fails, the error is stored on the outbox row and the message can be retried on the next poll.

```
Client → OrdersController → Orders + OutboxMessages (same TX)
                                      ↓
                            OutboxProcessor (poll)
                                      ↓
                            EventPublisher → console / broker
```

## Stack

- .NET 10 / ASP.NET Core
- Entity Framework Core + SQL Server (LocalDB by default)
- Swagger / OpenAPI UI at the app root

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (or update the connection string for another SQL Server instance)

## Configuration

Connection string in `OutboxPOC/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OutboxPOCDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

## Getting started

```bash
# Restore and apply migrations
dotnet restore
dotnet ef database update --project OutboxPOC

# Run
dotnet run --project OutboxPOC
```

- API / Swagger UI: [https://localhost:7042](https://localhost:7042) or [http://localhost:5090](http://localhost:5090)
- Watch the console for `[EVENT PUBLISHED] OrderCreated -> ...` after creating an order

### Create an order

```http
POST /api/orders
Content-Type: application/json

{
  "productName": "Keyboard",
  "price": 79.99
}
```

Example with curl:

```bash
curl -X POST https://localhost:7042/api/orders \
  -H "Content-Type: application/json" \
  -d "{\"productName\":\"Keyboard\",\"price\":79.99}"
```

## Project structure

```
OutboxPOC/
├── Controllers/OrdersController.cs   # Creates order + outbox message
├── Data/AppDbContext.cs              # Orders & OutboxMessages
├── Models/Order.cs
├── Models/OutboxMessage.cs
├── Services/OutboxProcessor.cs       # Background poller
├── Services/EventPublisher.cs        # Stub publisher (console)
└── Migrations/                       # EF Core migrations
```

## Notes

- `EventPublisher` is a stub that writes to the console. Swap it for a real broker (RabbitMQ, Azure Service Bus, Kafka, etc.) without changing the write path.
- Outbox batches process up to 5 messages per poll cycle.
