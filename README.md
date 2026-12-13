# BookStore E-Commerce API

Clean Architecture .NET 10 Web API for a full-featured online bookstore.

## Architecture

- **BookStore.Domain** — Entities (`User`, `Category`, `Book`, `Order`, `OrderItem`, `Review`), enums, repository & UoW interfaces
- **BookStore.Application** — DTOs, FluentValidation validators, AutoMapper profile, business services, `ResponseResult` envelope
- **BookStore.Infrastructure** — PBKDF2 password hashing and JWT token generation
- **BookStore.Presistance** — EF Core SQL Server `BookStoreDbContext`, entity configurations, generic repository, migrations, and automatic database seeder
- **BookStore.API** — Controllers (`Auth`, `Categories`, `Books`, `Reviews`, `Orders`, `Admin`, `Uploads`), JWT authentication, global exception middleware, Swagger UI

## Getting Started

1. Ensure SQL Server (`SQLEXPRESS` or update `ConnectionStrings:DefaultConnection` in `BookStore.API/appsettings.json`) is running.
2. Restore and build:
   ```bash
   dotnet build
   ```
3. Run the API (pending EF migrations and seed data are applied automatically on startup):
   ```bash
   dotnet run --project BookStore.API
   ```
   - HTTPS: `https://localhost:7161`
   - HTTP: `http://localhost:5261`
   - Swagger UI: `https://localhost:7161/swagger`

## Seeded Demo Accounts

| Role | Email | Password |
|---|---|---|
| Admin | `admin@bookstore.com` | `Admin@123` |
| Customer | `customer@bookstore.com` | `Customer@123` |
