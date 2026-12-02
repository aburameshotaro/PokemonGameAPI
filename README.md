# Pokemon Game API

![.NET](https://img.shields.io/badge/.NET-9.0-purple)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-blue)
![CQRS](https://img.shields.io/badge/Pattern-CQRS-green)
![Tests](https://img.shields.io/badge/Tests-xUnit-orange)

A REST API inspired by classic Pokémon games, built using **Clean Architecture**, **CQRS**, **MediatR**, **Entity Framework Core**, and **ASP.NET Core**.

## Project Highlights

- Clean Architecture with strict dependency boundaries
- CQRS using MediatR
- Domain-Driven Design inspired entities
- Repository and Unit of Work patterns
- FluentValidation pipeline validation
- Global error handling middleware
- Structured logging with Serilog
- Unit and Integration Testing
- SQLite In-Memory integration tests

## Features

### Trainers

- Create trainer with starter Pokémon
- Retrieve trainer information
- Manage trainer team
- Add Pokémon to team
- Remove Pokémon from team
- Change Pokémon team position

### Pokémon

- Retrieve detailed Pokémon information
- Track level and experience
- HP management
- Fainting and revival mechanics
- Status effects

### Pokédex

- Browse Pokémon species
- Evolution chains
- Pokémon types
- Learnable attacks
- Spawn locations

### Battle Foundations

- Damage calculation domain model
- Type effectiveness
- Status effects
- Level-up attacks

## Architecture

The project follows **Clean Architecture** principles.

```text
PokemonGame.Api
│
├── Controllers
├── Contracts
└── Middleware

PokemonGame.Application
│
├── Features
│   ├── Trainers
│   ├── Pokemons
│   ├── PokemonSpecies
│   └── Attacks
│
├── Behaviors
└── Abstractions

PokemonGame.Domain
│
├── Entities
├── Interfaces
└── Domain Rules

PokemonGame.Infrastructure
│
├── Persistence
│  ├── Repositories
│  ├── Seeders
└── Dependency Injection

Tests
│
├── PokemonGame.UnitTests
├── PokemonGame.IntegrationTests
└── PokemonGame.Tests.Common
```

### Dependency Flow

```text
Api
 ↓
Application
 ↓
Domain

Infrastructure
 ↓
Domain
```

The Domain layer remains independent from infrastructure concerns and contains all business rules.

## Technologies

- ASP.NET Core 9
- Entity Framework Core
- SQL Server
- MediatR
- CQRS
- AutoMapper
- FluentValidation
- Serilog
- xUnit
- Moq
- SQLite In-Memory (Integration Testing)

## CQRS Example

```text
HTTP Request
      ↓
Controller
      ↓
MediatR
      ↓
Command / Query
      ↓
Handler
      ↓
Domain
      ↓
Repository
      ↓
Database
```

### Command

```csharp
public sealed record AddPokemonToTeamCommand(
    int TrainerId,
    int PokemonId)
    : ICommand;
```

### Command Handler

```csharp
public sealed class AddPokemonToTeamCommandHandler
    : ICommandHandler<AddPokemonToTeamCommand>
{
    ...
}
```

### Controller

```csharp
[HttpPost("{trainerId:int}/team/{pokemonId:int}")]
public async Task<IActionResult> AddPokemonToTeam(
    int trainerId,
    int pokemonId)
{
    await _mediator.Send(
        new AddPokemonToTeamCommand(
            trainerId,
            pokemonId));

    return NoContent();
}
```

## Domain-Driven Design

Business logic lives inside entities.

```csharp
pokemon.Heal(20);

pokemon.TakeDamage(50);

trainer.AddPokemonToTeam(pokemonId);

trainer.RemovePokemonFromTeam(pokemonId);

trainer.ChangePokemonTeamPosition(
    pokemonId,
    targetPosition);
```

This ensures business rules remain protected regardless of how the application is accessed.

## Testing

### Unit Tests

Focus on:

- Domain entities
- Command handlers
- Query handlers
- Business rules

Examples:

```text
Heal_WhenPokemonIsFainted_ThrowsException

AddPokemonToTeam_WhenTeamHasFreeSlot_AddsPokemon

RemovePokemonFromTeam_WhenRemovingLastPokemon_ThrowsException
```

### Integration Tests

Integration tests use:

```text
SQLite In-Memory
```

to validate:

- Repository implementations
- EF Core mappings
- Persistence behavior

## Validation

Validation is implemented using:

```text
FluentValidation
```

and MediatR pipeline behaviors.

## Logging

Application logging is implemented using:

```text
Serilog
```

and:

```text
ILogger<T>
```

Important operations are logged:

- Trainer creation
- Team management
- Pokémon catching
- Unhandled exceptions

## Development Setup

### Prerequisites

- .NET 9 SDK
- SQL Server
- Visual Studio 2022 / Rider / VS Code

### Apply database migrations

```powershell
Update-Database
```

or:

```powershell
dotnet ef database update \
    --project PokemonGame.Infrastructure \
    --startup-project PokemonGame.Api
```

### Run the application

```powershell
dotnet run --project PokemonGame.Api
```

Swagger UI:

```text
https://localhost:<port>/swagger
```

## Project Roadmap

### Completed

- Clean Architecture
- CQRS with MediatR
- Repositories
- Entity Framework Core
- Database Seeders
- Unit Tests
- Integration Tests
- Error Handling Middleware
- FluentValidation

### Planned

- JWT Authentication
- Refresh Tokens
- Battle Engine
- Type Damage Calculator
- Wild Pokemon Encounters
- Inventory System
- NPC Trainers
- Gym Leaders
- Trading System
- Multiplayer Battles

## Future Improvements

- GitHub Actions CI/CD
- Code Coverage Reporting
- Docker Support
- API Versioning
- Redis Caching
- OpenTelemetry Tracing
- Health Checks
- Rate Limiting

## Project Goals

This project is primarily focused on learning and demonstrating modern .NET backend development practices:

- Clean Architecture
- CQRS
- MediatR
- Domain-Driven Design
- Test-Driven Development
- Repository Pattern
- Dependency Injection
- Enterprise Application Design

---

**Built with ASP.NET Core and a passion for Pokémon. ⚡**
