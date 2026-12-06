# DonationHub

DonationHub is a donation management platform built with **ASP.NET Core Web API, .NET 10, Entity Framework Core, and SQL Server**.

The project follows Clean Architecture principles to separate business logic, application use cases, infrastructure concerns, and API presentation.

---

## 1. Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (2022 or compatible)
- SQL Server Management Studio (SSMS) – optional
- Docker Desktop (required for running Redis locally)
- Visual Studio 2026 or Visual Studio Code
- EF Core CLI tools

Install (or update) the EF Core CLI:

```bash
dotnet tool install --global dotnet-ef
dotnet tool update --global dotnet-ef
```

---

## 2. Project Structure

The solution is organized into six projects, following Clean Architecture principles and separating application code from automated tests.

```text
DonationHub/
│
├── DonationHub.Domain/
│
├── DonationHub.Application/
│
├── DonationHub.Infrastructure/
│
├── DonationHub.Api/
│
├── DonationHub.Domain.UnitTests/
│
├── DonationHub.Application.UnitTests/
│
└── DonationHub.slnx
```

### Architecture Responsibilities

- **Domain:** Contains core business entities, value objects, enums, domain events, and business rules. It has no dependency on external infrastructure or application frameworks.
- **Application:** Contains application use cases, CQRS features, DTOs, validators, interfaces, and application-level abstractions.
- **Infrastructure:** Implements persistence, EF Core, repositories, Unit of Work, Identity, JWT, external services, caching providers, and other infrastructure concerns.
- **API:** Exposes HTTP endpoints through controllers and handles API configuration, authentication, authorization, OpenAPI/Scalar, and global exception handling.
- **Domain.UnitTests:** Contains unit tests for domain entities, value objects, and business rules.
- **Application.UnitTests:** Contains unit tests for application use cases, handlers, and application logic.

---

## 3. Database Configuration

The connection string is read from the `DefaultConnection` key in `DonationHub.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=DonationHubDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Change `Server=.` to your SQL Server instance if needed.

> **Security note:** Never commit production credentials. Use User Secrets or environment variables for sensitive values.

---

## 4. Database Migrations

The project uses EF Core Code First migrations (stored in `DonationHub.Infrastructure/Migrations`).

Apply existing migrations (run from the solution root):

```bash
dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

Create a new migration:

```bash
dotnet ef migrations add MigrationName --project DonationHub.Infrastructure --startup-project DonationHub.Api

dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

---

## 5. Secrets: JWT Key, Seeded Admin and Dev Test Users

Secrets are **not** stored in `appsettings.json`. Set them with User Secrets (never commit the real values).

Initialize User Secrets:

```bash
dotnet user-secrets init --project DonationHub.Api
```

### JWT signing key (required)

The app will not start without it. It must be at least 32 characters.

```bash
dotnet user-secrets set "Jwt:SecretKey" "replace-with-a-long-random-secret-32+chars" --project DonationHub.Api
```

### Seeded Admin

```bash
dotnet user-secrets set "SeedAdmin:Password" "YourAdminPassword123" --project DonationHub.Api
```

### Dev test users (Development environment only)

```bash
dotnet user-secrets set "SeedDevUsers:CampaignManager:Password" "YourManagerPassword123" --project DonationHub.Api

dotnet user-secrets set "SeedDevUsers:Donor:Password" "YourDonorPassword123" --project DonationHub.Api
```

Emails and full names have defaults in `appsettings.json` (`SeedAdmin`, `SeedDevUsers` sections). To override them, set `SeedAdmin:Email`, `SeedDevUsers:CampaignManager:Email`, etc. the same way.

Notes:

- Passwords must satisfy the Identity policy: at least 8 characters, with a digit, an uppercase and a lowercase letter.
- Seeding runs automatically on application startup (roles, admin, categories; dev users only in Development), so apply migrations first.
- A seed user with a missing email/password is skipped with a warning.

---

## 6. Running the Application

Make sure SQL Server is running and migrations have been applied.

Start the application:

```bash
dotnet run --project DonationHub.Api
```

Or run `DonationHub.Api` from Visual Studio. The `https` launch profile serves on `https://localhost:7151` and opens Scalar.

---

## 7. Caching Strategy (CMP-09)

The application implements the **Cache-Aside Pattern** through a custom caching abstraction defined in the Application layer.

### 7.1 Caching Abstraction and Implementations

The caching abstraction is defined through `ICacheService`, allowing the Application layer to remain independent of the underlying caching provider.

Two caching implementations are available:

- **MemoryCacheService:** Uses `IMemoryCache` to store cached objects in the application's process memory. This implementation was used during the initial in-memory caching stage.
- **RedisCacheService:** Uses `IDistributedCache` backed by a local Redis container. This is the currently registered caching implementation.

The application currently uses Redis as its active cache provider. `MemoryCacheService` is retained as an alternative implementation but is not registered in Dependency Injection.

### 7.2 Redis Setup with Docker

Redis runs locally in a Docker container.

Create and run the Redis container:

```bash
docker run -d --name donationhub-redis -p 6379:6379 redis:7-alpine
```

If the container already exists, start it with:

```bash
docker start donationhub-redis
```

To verify that Redis is running:

```bash
docker ps
```

Test the Redis connection:

```bash
docker exec -it donationhub-redis redis-cli ping
```

Expected response:

```text
PONG
```

### 7.3 Redis Configuration

The application reads the Redis connection string from the `ConnectionStrings:Redis` configuration key.

For local development, configure it using User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379,abortConnect=false" --project DonationHub.Api
```

Redis is registered through `AddStackExchangeRedisCache`, and the `IConnectionMultiplexer` is registered as a singleton.

### 7.4 Cache-Aside Pattern

The application follows the Cache-Aside pattern:

1. Check whether the requested data exists in the cache.
2. If the data exists, return the cached value.
3. If the data does not exist, retrieve it from the database.
4. Store the retrieved data in the cache with the configured expiration options.
5. Return the data to the caller.

This reduces repeated database queries for frequently requested public data.

### 7.5 Cached Public Read Operations

The following public read operations use caching:

- **Categories List:** Stores the categories list under a shared cache key.
- **Public Campaign Lists:** Caches campaign list pages, including pagination, filtering, sorting, and language.
- **Campaign Success Stories:** Caches paginated success story results.
- **Campaign Details:** Caches campaign details through `GET /campaigns/{id}`.

Campaign details support both:

- **Absolute Expiration:** The cache entry expires after a fixed duration from when it was created.
- **Sliding Expiration:** The expiration is extended when the cached entry is accessed.

Cache durations are configured through `CacheOptions`.

### 7.6 Cache Key Naming

Cache keys include the relevant request parameters to prevent different requests from receiving the same cached response.

Examples:

```text
categories:list

campaigns:list:en:page:1:size:20:cat:...:status:...:search:...:sort:...

campaigns:details:{id}:en

campaigns:success-stories:en:page:1:size:20:...
```

Campaign list and success story keys include relevant query parameters such as:

- Language
- Page number
- Page size
- Category
- Status
- Search term
- Sorting field
- Sorting direction

Categories use a single key (`categories:list`) because the categories response is not language-dependent.

### 7.7 Cache Groups

Related cache entries are organized into logical groups using `CacheGroups`.

Examples include:

- `categories`
- `campaign-lists`
- `success-stories`
- `campaign-details:{campaignId}`

The Redis implementation maintains group membership using:

- **Redis Sets:** Store the cache keys belonging to each group.
- **Redis Hash:** Maps each cache key to its associated group.

This allows the application to invalidate related cache entries without having to know every individual cache key.

### 7.8 Cache Invalidation Strategy

Cache invalidation is handled through `ICacheInvalidationService`.

Related cache groups are invalidated immediately after successful write operations to prevent stale data from being served.

| Operation | Cache Groups Invalidated |
|---|---|
| Campaign created | Campaign Lists |
| Campaign updated | Campaign Lists, Campaign Details |
| Campaign deleted | Campaign Lists, Campaign Details, Success Stories |
| Campaign status changed | Campaign Lists, Campaign Details, Success Stories |
| Category created, updated, or deleted | Categories, Campaign Lists |
| Donation succeeded | Campaign Lists, Campaign Details, Success Stories |

For successful donations, invalidation happens only after the transaction succeeds because the campaign's raised amount or completion status may have changed.

### 7.9 User-Specific Data

User-specific responses, such as `GET /donations/mine`, are not stored under shared cache keys.

This prevents cached data belonging to one authenticated user from being returned to another user.

---

## 8. API Documentation and Testing

In the **Development** environment the API exposes OpenAPI with the Scalar UI:

| What | URL |
|------|-----|
| Scalar UI | `/scalar/v1` (e.g. `https://localhost:7151/scalar/v1`) |
| OpenAPI JSON | `/openapi/v1.json` |

Swagger UI is not configured in this project; Scalar is used instead.

### Testing protected endpoints

1. Open Scalar.
2. Call `POST /api
