# Todo CRUD API (CQRS + Clean Architecture)

A Todo management REST API built with **.NET 11**, **ASP.NET Core**, **CQRS (MediatR)**, **FluentValidation**, and **Entity Framework Core (SQLite)**.

## Solution Structure

- **Domain** (`Domain/`): Core domain entity (`Todo`).
- **Application** (`Application/`): Commands, queries, handlers (MediatR), FluentValidation validators, `ValidationBehavior`, and `IAppDbContext`.
- **Infrastructure** (`Infrastructure/`): `AppDbContext`, EF Core entity configurations, SQLite provider, and database migrations.
- **Api** (`Api/`): ASP.NET Core Web API controllers (`TodosController`), request models, and `GlobalExceptionHandler` using `ProblemDetails` / `ValidationProblemDetails`.

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- EF Core CLI tools (`dotnet-ef`), if running migrations manually:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Getting Started

1. **Restore and build the solution**
   ```bash
   dotnet restore TodoCQRS.slnx
   dotnet build TodoCQRS.slnx
   ```

2. **Create the local SQLite database**
   ```bash
   dotnet ef database update --startup-project Api --project Infrastructure
   ```

3. **Run the API**
   ```bash
   dotnet run --project Api
   ```
   By default, the `https` launch profile listens on `https://localhost:7227`.

## API Endpoints

Base route: `/api/todos`

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/todos` | Get all todos |
| `GET` | `/api/todos/{todoId}` | Get a todo by ID |
| `POST` | `/api/todos` | Create a new todo |
| `PUT` | `/api/todos/{todoId}` | Update an existing todo |
| `DELETE` | `/api/todos/{todoId}` | Delete a todo by ID |

You can test these endpoints directly using [Requests.http](Requests.http).
