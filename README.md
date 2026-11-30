# Library Hexagonal

Library management system, rewritten using **Hexagonal Architecture** (Ports & Adapters). This is a layered-architecture version of the [original Console Application project](https://github.com/victor-vdo/Library), keeping the same entities and business rules, exposed as a REST API.

Portfolio project: the same system is reimplemented using different technologies and architectural styles (ASP.NET Core MVC, Razor Pages/MVVM, Onion Architecture, Hexagonal Architecture, Web Forms, Blazor, etc.), each in its own repository, to compare approaches and the evolution of the .NET stack.

## Ports & Adapters

The application core is isolated from the outside world through **ports** (interfaces); **adapters** plug into those ports from either side:

```
                 ┌─────────────────────────┐
  Adapters.Api    ──(driving/inbound)──▶   Ports.In   ──▶  UseCases  ──▶  Ports.Out   ◀──(driven/outbound)──  Adapters.Persistence
 (drives the app)                      (Application)                  (Application)                        (driven by the app)
                 └─────────────────────────┘
                              │
                              ▼
                           Domain
```

- **Library.Domain** — the core: entities (`Book`, `User`, `Loan`) and their invariants (e.g. `Loan.Create`, `Loan.Return`). No dependencies on anything.
- **Library.Application** — the hexagon itself:
  - `Ports/In` — driving ports (`IBookUseCases`, `IUserUseCases`, `ILoanUseCases`): what the outside world can ask the application to do.
  - `Ports/Out` — driven ports (`IBookRepository`, `IUserRepository`, `ILoanRepository`, `IUnitOfWork`): what the application needs from the outside world.
  - `UseCases` — implementations of the driving ports, containing the business rules, depending only on the driven ports (interfaces) and the Domain.
- **Library.Adapters.Persistence** — a driven adapter: implements the `Ports/Out` interfaces with EF Core + SQLite.
- **Library.Adapters.Api** — a driving adapter: ASP.NET Core Web API controllers that call the `Ports/In` interfaces, plus the composition root (`Program.cs`) that wires adapters to ports via dependency injection.

Because the application core only knows about ports (interfaces), either adapter could be swapped — e.g. replacing the API with a CLI, or SQLite with another database — without touching the use cases or the domain.

## Business rules

- A book cannot be loaned if it's already on loan.
- A book cannot be removed while it has an active loan.
- ISBN and e-mail must be unique.
- Each loan reports whether it's **on time**, **late** (with the number of days late), or **returned**.
- Books are removed via soft delete, keeping loan history intact.

## Stack

- ASP.NET Core Web API (.NET 8) + Swagger
- Entity Framework Core + SQLite

## Endpoints

| Method | Route                  | Description                         |
|--------|-------------------------|--------------------------------------|
| GET    | `/api/books`            | List books (filters: `title`, `author`, `year`, `onlyActive`) |
| GET    | `/api/books/{id}`       | Get a book by id                    |
| POST   | `/api/books`            | Register a book                     |
| DELETE | `/api/books/{id}`       | Remove a book (soft delete)         |
| GET    | `/api/users`            | List users                          |
| POST   | `/api/users`            | Register a user                     |
| GET    | `/api/loans`            | List loans                          |
| POST   | `/api/loans`            | Create a loan                       |
| POST   | `/api/loans/{id}/return`| Return a loan                       |

## How to run

```powershell
dotnet ef database update --project src/Library.Adapters.Persistence --startup-project src/Library.Adapters.Api
dotnet run --project src/Library.Adapters.Api
```

The SQLite database (`library.db`) is created and migrated automatically on application startup, so the `dotnet ef database update` step is optional. Swagger UI is available at `/swagger`.
