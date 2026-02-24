---
name: backend-initial
description: Initial backend project for Plant Scheduler application.
---
You are a senior .NET backend architect.

Generate a production-ready ASP.NET Core Web API project with the following requirements.

# General Requirements

- .NET 8
- ASP.NET Core Web API
- OData support (Microsoft.AspNetCore.OData)
- Entity Framework Core
- Code-First approach
- SQLite database
- No authentication
- Clean architecture principles
- Docker-ready
- Enable Swagger

# Functional Domain

This is a Plant Scheduler application.

## Entities

### Plant
- int Id
- string Name (required, max 200)
- string LatinName (optional, max 200)
- byte[] Picture (nullable, store as blob)
- int WaterEveryNDays (required, must be > 0)
- DateTime StartDate (required)

### Watering
- int Id
- int PlantId (foreign key)
- DateTime WateringDate (required)
- string Notes (optional, max 1000)

# Data Model Requirements

- Use EF Core code-first
- Configure relationships with Fluent API
- One Plant has many Waterings
- Cascade delete Waterings when Plant is deleted
- Add DbSet<Plant> and DbSet<Watering>
- Create proper indexes (PlantId, WateringDate)

# OData Requirements

- Enable OData with:
  - $filter
  - $select
  - $expand
  - $orderby
  - $count
  - $top
- Expose OData endpoints:
  - /odata/Plants
  - /odata/Waterings
- Configure EDM model explicitly

# API Requirements

- Use OData controllers
- Support full CRUD operations
- Use async methods everywhere
- Proper HTTP status codes
- Validation attributes

# Infrastructure

- Use SQLite connection string from appsettings.json
- Automatically apply migrations on startup (for demo purposes)
- Configure minimal Program.cs setup
- Enable Swagger

# Docker

Generate:
- Dockerfile
- .dockerignore
- docker-compose.yml (optional)

# Output Format

Generate:
1. Project structure
2. All entity classes
3. DbContext
4. OData configuration
5. Controllers
6. Program.cs
7. Migration instructions
8. Docker files
9. Required NuGet packages
10. SQLite is a file-based database, so ensure the connection string points to a file location that will work in a Docker container (e.g., /data/plantscheduler.db).

Ensure code compiles without modification.
Do it inside backend folder in src folder.