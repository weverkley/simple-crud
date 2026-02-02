# Backend - CRUD (Genres, Authors, Books)

## Overview
REST API built with .NET for managing **genres**, **authors**, and **books**. It follows a layered architecture, uses PostgreSQL, and exposes versioned routes with Swagger.

## Architecture
- **CRUD.Api**
  - HTTP entry point (controllers, routing, Swagger).
  - Standardized API responses.
  - Registers DI and FluentValidation.

- **CRUD.Application**
  - Application services and business rules.
  - DTOs, ViewModels, and validators.

- **CRUD.Domain**
  - Core entities and repository interfaces.

- **CRUD.Infra.Data**
  - EF Core DbContext, configurations, repositories, migrations.

- **CRUD.Infra.IoC**
  - Dependency injection setup (services, repositories, EF Core).

## Database
- PostgreSQL
- Connection string:
  - `backend/CRUD.Api/appsettings.json`
  - `backend/CRUD.Api/appsettings.Development.json`

Default example:
```
Host=localhost;Port=5432;Database=crud;Username=crud_user;Password=crud_password
```

## API Routes (v1)
- `GET /api/v1/genres`
- `GET /api/v1/genres/{id}`
- `POST /api/v1/genres`
- `PUT /api/v1/genres/{id}`
- `DELETE /api/v1/genres/{id}`

- `GET /api/v1/authors`
- `GET /api/v1/authors/{id}`
- `POST /api/v1/authors`
- `PUT /api/v1/authors/{id}`
- `DELETE /api/v1/authors/{id}`

- `GET /api/v1/books`
- `GET /api/v1/books/{id}`
- `POST /api/v1/books`
- `PUT /api/v1/books/{id}`
- `DELETE /api/v1/books/{id}`

## Business Rules Implemented
- A genre can have many books.
- An author can have many books.
- Each book belongs to exactly one author and one genre.
- Unique genre name (case-insensitive).
- Unique author name (case-insensitive).
- No duplicate book title for the same author (case-insensitive).
- Cannot delete an author/genre if books exist.
- Book must have at least one of: summary or publication date.

## Running Locally
1. Start PostgreSQL (from repo root):
   ```bash
   docker compose up -d
   ```

2. Run the API:
   ```bash
   dotnet run --project backend/CRUD.Api
   ```

Swagger UI (development only):
```
http://localhost:5056/swagger
```

## Migrations
Migrations are stored in `backend/CRUD.Infra.Data/Migrations`.
The `dotnet-ef` tool is required, and the startup project references
`Microsoft.EntityFrameworkCore.Design`.

### Create a migration
```bash
cd /home/weverkley/Documents/WAFENIX/CRUD

dotnet ef migrations add InitialCreate \
  -p backend/CRUD.Infra.Data \
  -s backend/CRUD.Api \
  -o Migrations
```

### Apply migrations to the database
```bash
cd /home/weverkley/Documents/WAFENIX/CRUD

dotnet ef database update \
  -p backend/CRUD.Infra.Data \
  -s backend/CRUD.Api
```

### Remove the last migration
```bash
cd /home/weverkley/Documents/WAFENIX/CRUD

dotnet ef migrations remove \
  -p backend/CRUD.Infra.Data \
  -s backend/CRUD.Api
```

## Notes
- Validation uses FluentValidation and returns standardized error responses.
- EF Core configuration is centralized in `CRUD.Infra.Data/Configurations`.
- The API uses route-based versioning (`/api/v1`).
