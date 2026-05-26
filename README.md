# Student Registration App

Student registration web application — Angular 18 + .NET 8 + MySQL 8.

## Requirements

- Docker Desktop

## Run

```bash
docker-compose up --build
```

Services:
- Frontend: http://localhost
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

## Architecture

- **Frontend:** Angular 18 + PrimeNG 18 (Aura/Blue theme)
- **Backend:** .NET 8 Clean Architecture (Domain → Application → Infrastructure → API)
- **Database:** MySQL 8.0 with Entity Framework Core 8 + Pomelo
