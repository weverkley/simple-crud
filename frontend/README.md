# Frontend - Angular (Material)

## Overview
Single-page application for managing **genres**, **authors**, and **books**. It uses Angular Material components, a simple service layer for API access, and lightweight state with RxJS.

## Tech
- Angular 20
- Angular Material
- RxJS

## Structure
- `src/app/core/models` shared interfaces (Author/Genre/Book, API response).
- `src/app/core/services` HTTP services for CRUD calls.
- `src/app/core/interceptors` API base URL interceptor.
- `src/app/core/state` simple store with `BehaviorSubject`.
- `src/app/pages` feature pages for genres/authors/books.

## Running
```bash
npm install
npm start
```

The app runs on `http://localhost:4200` by default.

## API Base URL
The frontend uses an interceptor to prepend the base URL from environments.
Update these files if your API runs elsewhere:
- `src/environments/environment.ts`
- `src/environments/environment.development.ts`
- `src/environments/environment.production.ts`

## Routes
- `/books`
- `/authors`
- `/genres`

## Notes
- Forms are reactive and use Material dialogs for create/edit.
- Date fields are sent as `yyyy-MM-dd` to match the backend `DateOnly`.
- CORS must allow the frontend origin in the API config.
