# SunSeeker Holidays — .NET 10 Best Practice Reference Application

A holiday booking API and frontend built with .NET 10, demonstrating Clean Architecture,
SOLID principles, unit testing with xUnit/Moq, and integration testing — all designed
as a learning tool for the C# Developer Bootcamp.

## Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (10.0 or later)
- Visual Studio 2022 (17.12+) **or** VS Code with C# Dev Kit **or** Rider

### Run the Application

```bash
# Clone/copy the project, then from the solution root:
cd src/SunSeeker.Api
dotnet run
```

The app will start at `https://localhost:5001` (or `http://localhost:5000`).

- **Frontend:** Open your browser to `http://localhost:5000`
- **Swagger API Docs:** `http://localhost:5000/swagger`
- **Database:** SQLite file `sunseeker.db` (auto-created on first run with seed data)

### Run the Tests

```bash
# From the solution root:
dotnet test
```

## Architecture Overview

This solution follows **Clean Architecture** (also known as Onion Architecture):

```
SunSeekerHolidays/
|
+-- src/
|   +-- SunSeeker.Domain/          # Innermost layer: entities, interfaces, enums
|   |   +-- Entities/              # Destination, Customer, Booking
|   |   +-- Interfaces/            # IDestinationRepository, IBookingRepository, etc.
|   |   +-- Enums/                 # BookingStatus, AccommodationType, LoyaltyTier
|   |   +-- Exceptions/            # Custom domain exceptions
|   |
|   +-- SunSeeker.Application/     # Use cases: services, DTOs, validation
|   |   +-- Services/              # DestinationService, BookingService, CustomerService
|   |   +-- DTOs/                  # Request/Response records
|   |   +-- Interfaces/            # Service interfaces
|   |
|   +-- SunSeeker.Infrastructure/  # External concerns: EF Core, database
|   |   +-- Data/                  # DbContext, seed data
|   |   +-- Repositories/          # EF Core repository implementations
|   |
|   +-- SunSeeker.Api/             # Outermost layer: HTTP endpoints, DI, middleware
|       +-- Endpoints/             # Minimal API endpoint groups
|       +-- Middleware/             # Global exception handling
|       +-- Extensions/            # DI registration
|       +-- wwwroot/               # HTML frontend
|
+-- tests/
    +-- SunSeeker.Tests/
        +-- Unit/Services/         # Unit tests with Moq
        +-- Unit/Validators/       # Domain entity tests
        +-- Integration/           # Full API pipeline tests
```

### Dependency Flow (Clean Architecture)

```
API --> Application --> Domain <-- Infrastructure
        (uses)         (defines       (implements
                       interfaces)    interfaces)
```

The Domain layer has **zero** external dependencies.
Infrastructure references Domain but NOT Application.
The API layer wires everything together.

## Best Practices Demonstrated

### SOLID Principles
- **S** — Single Responsibility: Each class has one job (BookingService, PricingService, etc.)
- **O** — Open/Closed: New accommodation types or discount rules don't modify existing code
- **L** — Liskov Substitution: All repository implementations are interchangeable via interfaces
- **I** — Interface Segregation: Small, focused interfaces (IBookingRepository, ICustomerRepository)
- **D** — Dependency Inversion: Services depend on interfaces, not EF Core classes

### Testing
- **Unit Tests:** Moq-based tests for services, isolated from database
- **Domain Tests:** Pure logic tests for entities (boundary value, state transitions)
- **Integration Tests:** WebApplicationFactory tests for full API pipeline
- **Naming:** MethodName_Scenario_ExpectedResult convention

### .NET 10 Features
- Top-level statements in Program.cs
- Minimal APIs with MapGroup()
- Built-in DataAnnotations validation on request DTOs
- Records for immutable DTOs
- Pattern matching throughout
- Nullable reference types enabled
- Global exception handling middleware

### Data Access
- EF Core with SQLite (lightweight, no server needed)
- Repository pattern for testability
- Fluent API configuration (not attribute-cluttered entities)
- Seed data for immediate usability

## Key Learning Points for Bootcamp Students

1. **The Domain layer is king** — it has no dependencies and contains all business rules
2. **Interfaces enable testing** — mock anything, test everything
3. **DTOs protect your boundaries** — never expose entities directly to the API
4. **Exception middleware centralises error handling** — consistent API responses
5. **Seed data makes demos work** — 10 destinations and 3 customers on first run
6. **The frontend is deliberately simple** — vanilla HTML/CSS/JS, no framework overhead

## Companion Resources

- [Microsoft Learn: .NET for Beginners](https://dotnet.microsoft.com/en-us/learn/videos)
- [Microsoft Learn: Build .NET applications with C#](https://learn.microsoft.com/en-us/training/paths/build-dotnet-applications-csharp/)
- [ASP.NET Core Minimal APIs Tutorial](https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api)
