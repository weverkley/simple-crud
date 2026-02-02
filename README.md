# CRUD - Genres, Authors, Books

Full stack CRUD application with a .NET API and Angular SPA.

## Structure
- `backend/` .NET API (Clean-ish layering)
- `frontend/` Angular app (Material UI)
- `docker-compose.yml` PostgreSQL container

## Requirements
- .NET SDK 10.x
- Node.js 20+
- Docker (for PostgreSQL)

## Quick Start
1. Start PostgreSQL:
   ```bash
   docker compose up -d
   ```

2. Apply migrations:
   ```bash
   dotnet ef database update \
     -p backend/CRUD.Infra.Data \
     -s backend/CRUD.Api
   ```

3. Run the API:
   ```bash
   dotnet run --project backend/CRUD.Api
   ```

4. Run the frontend:
   ```bash
   cd frontend
   npm install
   npm start
   ```

## API Base URL
The frontend uses an interceptor + environment to set the API base URL.
Update it in:
- `frontend/src/environments/environment.ts`
- `frontend/src/environments/environment.development.ts`

## Backend Docs
See `backend/README.md` for architecture, routes, and migration details.
