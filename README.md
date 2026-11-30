# MovieAPI

An ASP.NET Core-based API for managing movies, cinema sessions, seats, and reservations. The API uses MySQL, Entity Framework Core, JWT authentication, and RESTful endpoints. https://roadmap.sh/projects/movie-reservation-system
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1?logo=mysql&logoColor=white)](https://www.mysql.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4)](https://learn.microsoft.com/aspnet/core/)

## Features

- User registration, login, and JWT-based authentication
- User profiles and authorized reservation operations
- Movie, category, cinema hall, and seat management
- Listing movies and retrieving movie and session details
- Querying occupied seats for a session
- Creating reservations with multiple seat selections and cancelling reservations
- Reservation and cancellation rules based on session start times
- EF Core migrations and MySQL integration
- OpenAPI support in the development environment

## Technologies

- **Backend:** ASP.NET Core Web API
- **Framework:** .NET 10
- **Database:** MySQL 8
- **ORM:** Entity Framework Core and Pomelo
- **Authentication:** JWT Bearer

## Architecture

```text
MovieAPI/
├── Controllers/       HTTP endpoints
├── Data/              DbContext and EF Core migrations
├── DTOs/              API request and response models
├── Models/            Database entities
├── Services/          Business rules and integration services
└── Properties/        Runtime profiles
```

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- MySQL 8.0 or a compatible MySQL server
- Git

## Installation

1. Clone the repository:

```bash
git clone https://github.com/EfeOrhanG/Movie-Reservation-System.git
cd movie-api
```

2. Create a database in MySQL:

```sql
CREATE DATABASE movie_app CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

3. Update the development configuration:

Configure `MovieDatabase` in `MovieAPI/appsettings.Development.json` using your local MySQL account. Do not commit usernames, passwords, or JWT secrets to source control.

Example connection string and JWT configuration:

```json
{
  "ConnectionStrings": {
    "MovieDatabase": "Server=localhost;Port=3306;Database=movie_app;User=<mysql-user>;Password=<mysql-password>;"
  },
  "Jwt": {
    "Secret": "<random-secret-with-at-least-32-characters>",
    "Issuer": "MovieAPI",
    "Audience": "MovieClient",
    "ExpirationMinutes": 60
  }
}
```

4. Apply the database migrations:

```bash
cd MovieAPI
dotnet ef database update
```

> If the Entity Framework CLI is not installed, run `dotnet tool install --global dotnet-ef`.

5. Start the API:

```bash
dotnet run
```

Default development addresses:

- HTTP: `http://localhost:5125`
- HTTPS: `https://localhost:7103`

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register a new user |
| `POST` | `/api/auth/login` | Authenticate a user and return a JWT |
| `GET` | `/api/auth/profile` | Return the signed-in user's profile |

### Movies and Categories

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/movies` | List movies with search and filter support |
| `GET` | `/api/movies/{id}` | Return movie details |
| `GET` | `/api/categories` | List categories |
| `GET` | `/api/categories/{id}/movies` | List movies in a category |

### Halls and Sessions

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/halls` | List cinema halls |
| `GET` | `/api/halls/{id}/seats` | List seats in a hall |
| `GET` | `/api/sessions` | List sessions with movie and date filters |
| `GET` | `/api/sessions/{id}` | Return session details |
| `GET` | `/api/sessions/{sessionId}/occupied-seats` | Return occupied seat IDs |

### Reservations

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/reservations` | Create a reservation with multiple seats |
| `GET` | `/api/reservations/my` | Return the signed-in user's reservations |
| `GET` | `/api/reservations/{id}` | Return reservation details |
| `PUT` | `/api/reservations/{id}/cancel` | Cancel a reservation |

Use the `Authorization: Bearer <token>` header for endpoints that require authorization.

### Admin Endpoints

The following operations require a valid JWT with the `Admin` role:

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/movies` | Create a movie using `multipart/form-data` |
| `PUT` | `/api/movies/{id}` | Update a movie using `multipart/form-data` |
| `DELETE` | `/api/movies/{id}` | Delete a movie |
| `POST` | `/api/sessions` | Create a movie session |
| `PUT` | `/api/sessions/{id}` | Update a movie session |
| `DELETE` | `/api/sessions/{id}` | Delete a movie session |

Example admin authorization header:

```http
Authorization: Bearer <admin-jwt-token>
```

## Reservation Rules

- Reservations cannot be created when less than 15 minutes remain before the session starts.
- The same seat cannot be reserved by multiple users for the same session.
- Reservations can be cancelled until at least 1 hour before the session starts.
- Cancelled reservations are not considered active occupied seats.

## Environment Variables

Example environment variables for API configuration:

```bash
ConnectionStrings__MovieDatabase="Server=localhost;Port=3306;Database=movie_app;User=<mysql-user>;Password=<mysql-password>;"
Jwt__Secret="<random-secret-with-at-least-32-characters>"
Jwt__Issuer="MovieAPI"
Jwt__Audience="MovieClient"
Jwt__ExpirationMinutes="60"
```

## Development

```bash
dotnet build MovieAPI/movieapi.csproj
dotnet run --project MovieAPI/movieapi.csproj
```

