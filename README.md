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

- **Categories List:** Caches the categories list separately for each language.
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
categories:list:en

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

Category list keys include the selected language (for example, `categories:list:ar` and `categories:list:en`) to prevent Arabic and English responses from sharing the same cache entry.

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

In the **Development** environment the API exposes OpenAPI with the Scalar UI.

| What | URL |
|------|-----|
| Scalar UI | `/scalar/v1` (e.g. `https://localhost:7151/scalar/v1`) |
| OpenAPI JSON | `/openapi/v1.json` |

Swagger UI is not configured in this project; Scalar is used instead.

### 8.1 API Versioning

The API uses **URL Segment Versioning** to manage API versions.

Endpoints include the version in their URL:

```http
/api/v1/campaigns
/api/v1/auth/login
```

OpenAPI documentation is generated for each configured API version. Scalar is used to explore and test the API endpoints.

**Current API version:** `v1`

### 8.2 Testing Protected Endpoints

1. Open Scalar.
2. Call `POST /api/v1/auth/login` with the seeded credentials.
3. Copy the returned access token.
4. Open the Authorization / Bearer section in Scalar and paste the token by itself, without the `Bearer ` prefix.
5. Call the protected endpoints (for example, admin-only endpoints require the Admin account).

### 8.3 Donation Receipt Download

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/v1/donations/{id}/receipt` | Donation Owner, Admin |

The endpoint returns the generated receipt as a PDF file (`application/pdf`).

- Only the donation owner or an Admin can download the receipt.
- Requests from other users return `404 Not Found` to avoid revealing whether another user's donation exists.
- If receipt generation has not completed yet, the API returns a localized `Donation.ReceiptNotReady` error.


---

## 9. Rate Limiting

The application uses ASP.NET Core's built-in **Rate Limiting Middleware** with the **Fixed Window** algorithm to protect API endpoints from excessive requests.

### 9.1 Rate Limiting Policies

The following limits are configured:

| Policy | Limit | Partition Key |
|---|---:|---|
| Global | 100 requests/minute | Client IP |
| Auth | 10 requests/minute | Client IP |
| Donations | 20 requests/minute | User ID |

### 9.2 Policy Application

- **Global:** Applied to all API requests.
- **Auth:** Applied to Login, Register, and Refresh Token endpoints.
- **Donations:** Applied to donation creation endpoints.

### 9.3 Rate Limit Rejection

When a client exceeds the configured limit, the API returns:

- HTTP `429 Too Many Requests`.
- A `Retry-After` response header indicating when the client can retry.
- A localized ProblemDetails response containing the error code `Common.RateLimited`.

Rate limit values are configurable through the `RateLimitOptions` section in `appsettings.json`.


### 9.4 How to Test Rate Limiting

Run the API in the Development environment and use the configured limits from `RateLimitOptions`. The examples below use the local HTTPS URL from the launch profile. The `-k` option is intended for local development certificates only.

#### Global Policy — 100 Requests per Minute per IP

Send more than 100 requests from the same machine/IP address to a public endpoint:

```bash
for i in {1..105}; do
  curl -k -s -o /dev/null -w "Request $i: HTTP %{http_code}\n" \
    https://localhost:7151/api/v1/campaigns
done
```

Requests beyond the global limit should return `429 Too Many Requests`.

#### Authentication Policy — 10 Requests per Minute per IP

Send more than 10 requests to an endpoint configured with the `auth` policy. Use a request body matching the API's login DTO:

```bash
for i in {1..12}; do
  curl -k -s -o /dev/null -w "Request $i: HTTP %{http_code}\n" \
    -X POST https://localhost:7151/api/v1/auth/login \
    -H "Content-Type: application/json" \
    -d '{"email":"admin@example.com","password":"YourPassword"}'
done
```

The endpoint may return an authentication or validation response before the limit is reached. Requests over the configured limit should return `429 Too Many Requests`.

#### Donations Policy — 20 Requests per Minute per User ID

1. Log in and obtain an access token for a test user.
2. Use the same token for more than 20 requests to the donation creation endpoint within the same fixed-window period.
3. Use a valid campaign ID and a request body matching the donation creation DTO.
4. Verify that requests beyond the configured limit return `429 Too Many Requests`.

Run this test against a development database with test data. Successful requests may create donation records or trigger background processing, so do not use production data.

#### What to Verify

For a rejected request, verify:

- The HTTP status is `429 Too Many Requests`.
- The response body contains the localized ProblemDetails rate-limit error (`Common.RateLimited`).
- The `Retry-After` header is present when retry timing metadata is supplied by the limiter.

The Global limiter also applies to requests using the Auth or Donations policies. Wait for the fixed-window period to reset before repeating a test. Keep the number of requests below the Global limit when testing an endpoint-specific policy.

---

## 10. Localization (Arabic & English)

The API supports Arabic and English localization. Clients select the response language by sending the `Accept-Language` HTTP header.

### Supported Languages

- Arabic (`ar`)
- English (`en`)

### Selecting the Language

Send the preferred language with each request:

**Arabic:**

```http
Accept-Language: ar
```

**English:**

```http
Accept-Language: en
```

### Localization Behavior

- FluentValidation error messages are returned in the selected language.
- Application errors returned through the Result Pattern are localized.
- Public campaign and category endpoints return content in the selected language.
- Administrative endpoints return both Arabic and English content where applicable.
- Language-specific cache keys keep Arabic and English cached responses separate.

### Example

```http
GET /api/v1/Campaigns
Accept-Language: ar
```

The response contains campaign content in Arabic. Sending `Accept-Language: en` returns the English content.

---

## 11. Design Decisions

### 11.1 Separating the Domain User from the Identity User

Authentication data (email, password hash, roles) lives in `ApplicationUser` (Infrastructure/Identity, managed by ASP.NET Core Identity), while business data (full name, preferred language, active status, audit fields) lives in the `User` domain entity. Both share the same `Id`.

This keeps the Domain layer free from any dependency on ASP.NET Core Identity, so the domain model can be tested in isolation and the identity provider can be replaced without touching business logic. The cost is that some operations (e.g. creating a user) must create both records inside one transaction.

### 11.2 Data Access: All Operations Go Through Repositories + Unit of Work

Both writes and reads go through the repository interfaces (generic and specific, such as `ICategoryRepository`) and the Unit of Work, instead of using `DbContext` directly for reads as suggested by **SRS §3.3, Rule 5**.

The reasons:

- **Services stay free of persistence code.** Application services depend only on repository interfaces, so they never touch `DbContext` or EF Core, and every query lives in one place (the repositories) where it can be reused and changed.
- **One consistent approach.** The project is small, and using a single data access path for reads and writes is simpler than maintaining two.
- **Writes** are committed through a single `SaveChangesAsync()` in the Unit of Work, and multi-step operations can run inside one transaction.

Read queries inside the repositories still use `AsNoTracking`, and entities are mapped to response DTOs in the service layer. The trade-off is that reads load full entities instead of projecting only the needed columns with `Select()`; this can be optimized later with dedicated repository methods if needed.

### 11.3 Result Pattern: Centralized Error Handling

The project uses the **Result Pattern** to represent expected application and business failures explicitly instead of relying on exceptions for normal failure scenarios.

The main reasons for this decision are:

- **Centralized error definitions:** Error codes, descriptions, and types are organized in one place, making errors easier to maintain and reuse across the application.
- **Consistent responses:** Operations return a consistent `Result` or `Result<T>` structure, whether they succeed or fail.
- **Explicit failure handling:** Callers can inspect `IsSuccess` or `IsFailure` and handle failures without relying on exceptions for expected business scenarios.
- **Separation of concerns:** Business and application logic can report failures without depending on HTTP status codes or API response formats.

Exceptions are still used for unexpected or exceptional situations, while the Result Pattern handles expected failures such as validation errors and business rule violations.

### 11.4 Concurrency Handling: Optimistic Concurrency with RowVersion and Retry

The application uses **Optimistic Concurrency Control** to prevent lost updates when multiple donations are processed concurrently against the same campaign.

The approach is based on the following:

- **RowVersion:** Campaign entities use a `RowVersion` property configured as an EF Core concurrency token. EF Core uses this value to detect whether the campaign has been modified by another transaction before saving changes.
- **Concurrency Exception Handling:** When a concurrency conflict occurs, EF Core throws `DbUpdateConcurrencyException`, which is translated into the application's `ConcurrencyException`.
- **Retry Mechanism:** The `MarkDonationSucceededHandler` retries the operation up to **3 attempts** when a `ConcurrencyException` occurs.
- **Change Tracker Reset:** Before each retry, the Unit of Work clears the EF Core Change Tracker using `ChangeTracker.Clear()`. This allows the next attempt to load fresh entity values from the database.
- **Transactional Updates:** Marking a donation as succeeded and updating the campaign's `RaisedAmount` are performed within the same database transaction to maintain data consistency.
- **Domain Logic Preservation:** Campaign updates go through the domain method `RegisterSuccessfulDonation` instead of performing direct database updates using `ExecuteUpdateAsync`. This ensures that domain invariants and business rules encapsulated within the Domain Entity are executed and preserved.

If all retry attempts fail, the handler returns a `Campaign.ConcurrencyConflict` error.

This approach handles concurrent updates while preserving Domain Encapsulation and ensuring that business rules remain enforced through the Domain Layer.


### 11.5 Rate Limiting: Why Different Partition Keys Are Used

The application uses different partition keys for authentication and donation creation because the caller's identity is not available in the same way for both operations.

- **Authentication endpoints use the client IP address.** Login, registration, and refresh-token requests can be made before a user is authenticated. An authenticated User ID may not be available, so partitioning by IP limits repeated requests from the same network address.
- **Donation creation uses the authenticated User ID.** Donation creation is performed by an authenticated user, so the application can apply a separate limit to each user rather than making all users share one counter.

The Global policy is also partitioned by client IP and applies across API requests. The Auth and Donations policies provide additional endpoint-specific limits.

IP-based limiting has a trade-off: users behind the same NAT or proxy may share a public IP address and therefore share a counter. Behind a reverse proxy, forwarded client IP information must only be trusted when the proxy is explicitly configured as trusted; otherwise, clients may spoof forwarded headers.

### 11.6 CORS Is Not a Server-Side Security Mechanism

CORS (Cross-Origin Resource Sharing) is a browser-enforced mechanism that controls whether JavaScript running on one origin can read responses from another origin.

CORS does not authenticate users, authorize access to resources, or stop direct HTTP requests from tools such as `curl` and Postman or from server-side clients. Those clients do not enforce browser CORS rules.

The application uses CORS to allow configured frontend origins, methods, and headers. Actual access protection is provided separately through JWT authentication, role-based authorization, and resource-based authorization. Server-side validation and other security controls are still required.

### 11.7 When SaveChangesAsync Is Enough and When an Explicit Transaction Is Needed

A single `SaveChangesAsync()` call is generally sufficient when all related changes are tracked by the same EF Core `DbContext` and are saved together. With a relational provider such as SQL Server, EF Core normally wraps the changes in one `SaveChanges` call in a transaction, so those database changes are committed atomically.

An explicit database transaction is useful when one business operation spans multiple database operations or multiple `SaveChangesAsync()` calls that must succeed or fail together. It also gives the application control over the commit and rollback boundary.

For donation processing, marking a donation as succeeded and updating the related campaign's `RaisedAmount` must remain consistent. The application performs these updates inside the same explicit transaction so that one cannot be committed without the other. Domain events that depend on the committed state are dispatched after the transaction commits.

A database transaction does not automatically include external side effects such as sending an email or generating a PDF file. Those operations are handled separately through background jobs.

### 11.8 ReceiptNumber: Preventing Duplicate Receipt Numbers

Donation receipt numbers are generated using a SQL Server sequence named `dbo.ReceiptNumberSequence`.

A SQL Server sequence generates distinct values when multiple requests obtain values concurrently. Each call to `NEXT VALUE FOR` obtains a new sequence value, which the application formats as a receipt number, for example:

```text
DN-2026-000042
```

This avoids an unsafe application-side approach such as reading the latest receipt number, incrementing it in memory, and saving the result. Two concurrent requests could read the same previous value and generate a duplicate.

Sequence values are not guaranteed to be gapless. A value can be consumed even if the surrounding donation transaction later rolls back. The requirement is uniqueness, not an uninterrupted sequence. A unique database constraint or index on the persisted receipt-number column can provide an additional integrity safeguard if configured.

### 11.9 Resource-Based Authorization: Why a Role Check Is Not Enough

A role check answers **what kind of operation a user may attempt**; it does not establish **whether the user owns the specific campaign being modified**.

For example, two users may both have the `CampaignManager` role, but each manager should only be allowed to update or delete campaigns they own. Checking only `[Authorize(Roles = "Admin,CampaignManager")]` confirms that the caller has an allowed role, but it does not compare the caller's ID with the campaign owner's ID.

The application therefore separates the checks:

- **Controller – Role-based authorization:** Restricts campaign management endpoints to allowed roles, such as `Admin` and `CampaignManager`.
- **Application Handler – Resource-based authorization:** Loads the campaign and checks whether the current user is its owner or an Admin before performing the requested operation.

Keeping the ownership check in the handler places the decision next to the use case and the resource. It also protects the operation if it is invoked through another entry point rather than the HTTP controller.

Unauthorized access can return the same `NotFound` result used for a missing campaign, avoiding unnecessary disclosure of resource existence.

---

## 12. Background Jobs (Hangfire)

The application uses **Hangfire** to run background jobs outside the HTTP request-response lifecycle. This keeps long-running or retryable work from blocking API requests.

### 12.1 SQL Server Persistent Storage

Hangfire is configured with SQL Server persistent storage through `UseSqlServerStorage`, using the application's `DefaultConnection` connection string.

Hangfire stores job definitions, states, queues, and scheduling information in SQL Server. This means job information is persisted and is not lost when the API process restarts.

### 12.2 Hangfire Server

`AddHangfireServer()` registers the Hangfire Server and starts its background workers.

- `AddHangfire(...)` configures Hangfire and its storage.
- `AddHangfireServer()` starts the workers that fetch and execute queued jobs.

### 12.3 Automatic Retries

A global `AutomaticRetryAttribute` is configured with `Attempts = 3`. When a job throws an exception, Hangfire schedules it for automatic retry.

The configured value means **three retries after the initial execution**, not three executions in total. If the initial execution and all retries fail, the job reaches the `Failed` state.

### 12.4 Failure Logging

A global `HangfireJobFailureLoggingFilter` observes failed job executions and writes them through `ILogger` at **Error** level.

The log includes the Hangfire job identifier and exception details, making failed background work easier to trace and troubleshoot. The filter is registered in Dependency Injection and added to Hangfire's global job filters.

### 12.5 Protected Hangfire Dashboard

The Hangfire Dashboard is exposed at:

```text
https://localhost:7151/hangfire
```

It is protected using **HTTP Basic Authentication**. The credentials are bound to `HangfireDashboardOptions` and validated at application startup with `ValidateOnStart()`.

For local development, configure the credentials using User Secrets:

```bash
dotnet user-secrets set "HangfireDashboard:Username" "your-dashboard-username" --project DonationHub.Api
dotnet user-secrets set "HangfireDashboard:Password" "your-strong-dashboard-password" --project DonationHub.Api
```

For deployed environments, provide these values through environment variables or a secure secret store. Do not commit the credentials to source control.

#### Why Basic Authentication instead of Identity?

The API uses JWT Bearer Authentication. A browser that navigates directly to the Hangfire Dashboard does not automatically send the API's JWT access token.

Protecting the Dashboard with Identity-based authorization would require a browser-compatible authentication flow, such as Cookie Authentication, or another mechanism to provide and validate a token.

Basic Authentication was chosen as a simple, independent way to protect this operational dashboard without introducing a separate cookie-login flow solely for dashboard access.

**Important:** These Basic Authentication credentials are separate from ASP.NET Core Identity users and roles. The Dashboard does not check whether the account belongs to the `Admin` role; anyone who knows the configured Dashboard credentials can access it.

Security considerations:

- Use HTTPS because Basic Authentication encodes credentials with Base64; it does not encrypt them.
- Keep the credentials out of source control.
- Use strong credentials and rotate them when necessary.
- Restrict network access to trusted operators where possible.

### 12.6 Donation Receipt Generation

The application generates a PDF receipt for each succeeded donation using **QuestPDF**. Receipt generation runs as a Hangfire background job, so PDF creation does not block the donation success request.

#### Generation Flow

1. `MarkDonationSucceededHandler` completes the donation and campaign updates inside the database transaction.
2. After the transaction succeeds, the application enqueues a receipt-generation job through `IReceiptJobScheduler`.
3. The Hangfire job dispatches `GenerateDonationReceiptCommand` through MediatR.
4. The Application handler retrieves the receipt data and generates the PDF through the `IReceiptPdfGenerator` abstraction.
5. The generated PDF is saved through `IFileStorage`.
6. The relative file key is stored in `Donation.ReceiptFileName` so the receipt can be downloaded later.

```text
Donation Succeeded
       |
       v
Transaction Committed
       |
       v
Enqueue Hangfire Job
       |
       v
Generate PDF using QuestPDF
       |
       v
Save PDF using IFileStorage
       |
       v
Update Donation.ReceiptFileName
       |
       v
Download via API Endpoint
```

#### Design and Localization

- **QuestPDF:** The Infrastructure implementation generates the PDF, while `IReceiptPdfGenerator` keeps the Application layer independent of the PDF library.
- **Background processing:** Hangfire runs the generation job outside the HTTP request-response lifecycle. A failed job is reported as failed so Hangfire's automatic retry policy can retry it.
- **File storage:** `IFileStorage` abstracts saving, opening, and deleting receipt files. The database stores a relative file key rather than a machine-specific absolute path.
- **Download:** `GET /api/v1/donations/{id}/receipt` opens the stored file through `IFileStorage` and returns it as `application/pdf`.
- **Access control:** Only the donation owner or an Admin can download a receipt. Other users receive `404 Not Found`.
- **Language:** Receipt content follows the donor's `PreferredLanguage`, supporting Arabic (RTL) and English (LTR).
- **Receipt content:** The PDF includes the receipt number, transaction date, campaign title, category, donor name, formatted amount and currency, and organization verification details.
- **License:** QuestPDF is configured with the Community license during API startup.



### 12.7 Transactional Email Notifications

The application implements transactional email notifications using **MailKit**, **MimeKit**, and **Hangfire**. Emails are sent by background jobs rather than directly during HTTP requests.

#### Email Service and SMTP Configuration

- `IEmailService` is defined in the Application layer, while its MailKit/MimeKit implementation resides in Infrastructure.
- Supports HTML-formatted emails and optional attachments.
- SMTP settings are configured through `EmailOptions`, including the host, port, sender email, and sender name.
- SMTP credentials are supplied through User Secrets or environment variables. Do not commit credentials to source control.

#### Supported Transactional Emails

| Email | Hangfire Job | Description |
|---|---|---|
| Donation receipt | `SendDonationReceiptEmailJob` | Sends the donor a confirmation email with the generated PDF receipt attached. |
| Campaign goal reached | `SendCampaignGoalReachedEmailJob` | Notifies the campaign owner when the campaign reaches its fundraising goal. |

#### Campaign Goal Reached Email Flow

1. A successful donation updates the campaign's raised amount through the domain method `RegisterSuccessfulDonation`.
2. When the campaign transitions from `Active` to `Completed`, it raises `CampaignCompletedEvent`.
3. The Unit of Work dispatches pending domain events after the database transaction commits.
4. `DomainEventDispatcher` publishes `CampaignCompletedNotification` through MediatR.
5. `CampaignCompletedHandler` schedules `SendCampaignGoalReachedEmailJob` through the campaign goal email job scheduler.
6. The Hangfire job retrieves the campaign owner's email, preferred language, and campaign details, builds the appropriate email template, and sends the email through `IEmailService`.

#### Email Localization

- Email content and subject are generated according to the recipient's `PreferredLanguage` (`ar` or `en`).
- Arabic emails use right-to-left HTML (`dir="rtl"` and `lang="ar"`).
- English emails use left-to-right HTML (`dir="ltr"` and `lang="en"`).

#### Background Processing and Failure Handling

- Transactional emails are sent exclusively by Hangfire jobs, never directly inside HTTP requests.
- Failed jobs use the application's configured automatic retry policy and failure logging. See Sections 12.3 and 12.4 for the retry and logging configuration.

#### Local Development with Mailpit

During development, Mailpit acts as the local SMTP server so outgoing emails can be inspected without sending real emails. Configure `EmailOptions` to use `localhost:1025` for the SMTP host and port, then inspect captured messages in the Mailpit web interface.

---

## 13. Security Considerations

- JWT Bearer authentication protects secured API endpoints.
- Passwords are managed by ASP.NET Core Identity.
- Refresh tokens are stored as hashes, not plain text.
- Role-based authorization (`[Authorize(Roles = ...)]`) restricts administrative API endpoints.
- Hangfire Dashboard access is protected separately with Basic Authentication; it does not use Identity accounts or the `Admin` role.
- Secrets (JWT key, seed passwords, connection credentials, and Hangfire Dashboard credentials) live in User Secrets during development and secure configuration in deployed environments.
- User-specific data is not stored under shared cache keys.

---

## 14. Notes

- Do not commit User Secrets or production credentials.
- Apply migrations before running the application.
- Make sure SQL Server and the Redis container are running before starting the application.
- Use the Development environment for local testing.
- Keep the .NET SDK and EF Core tools compatible with `net10.0`.
