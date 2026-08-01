# Library Management System

A full-stack library application built with ASP.NET Core 10, Entity Framework Core,
PostgreSQL, React, and Vite.

The project supports:

- JWT login with `Admin` and `Librarian` roles
- Branch, book, and member management
- Borrowing and returning books
- Reservation queues and reservation status changes
- Dashboard totals and date-based reports
- Validation, centralized error responses, request logging, and a health endpoint

Unit tests are intentionally not included yet so they can be added as a separate
learning exercise.

## Project structure

```text
LibraryManagementSystem/
├── backend/
│   └── src/
│       ├── LibraryManagement.Domain/         # Entities and enums
│       ├── LibraryManagement.Application/    # DTOs, interfaces, validation, rules
│       ├── LibraryManagement.Infrastructure/ # EF Core, PostgreSQL, repositories, JWT
│       └── LibraryManagement.Api/            # Controllers and HTTP configuration
└── frontend/
    └── src/
        ├── api/        # Reusable HTTP client
        ├── auth/       # Login state and protected routes
        ├── components/ # Shared page layout
        └── pages/      # Application screens
```

This follows a simple Clean Architecture dependency direction:

```text
API -> Application <- Infrastructure
          |
        Domain
```

The Domain contains the core data. The Application layer describes what the
system can do. Infrastructure implements database and security details. The API
exposes those operations through HTTP. React calls the API but never connects
directly to PostgreSQL.

## Prerequisites

- .NET SDK 10
- PostgreSQL 17 or another supported PostgreSQL version
- Node.js and npm
- A PostgreSQL database named `library_management`

## One-time backend configuration

Open a terminal in the backend directory:

```bash
cd backend
dotnet user-secrets init --project src/LibraryManagement.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=library_management;Username=library_app;Password=YOUR_DATABASE_PASSWORD" --project src/LibraryManagement.Api
dotnet user-secrets set "Jwt:Secret" "REPLACE_WITH_A_LONG_RANDOM_SECRET_OF_AT_LEAST_32_CHARACTERS" --project src/LibraryManagement.Api
dotnet user-secrets set "AdminUser:Password" "Admin@12345" --project src/LibraryManagement.Api
```

Secrets stay outside source control. Do not place database passwords or JWT
secrets in `appsettings.json`.

The API applies pending EF Core migrations and creates the first administrator
when it starts. The administrator is only created when the `Users` table is
empty.

## Run the application

Use two terminals.

Terminal 1 — backend:

```bash
cd backend
dotnet run --project src/LibraryManagement.Api --launch-profile http
```

Terminal 2 — frontend:

```bash
cd frontend
npm install
npm run dev
```

Open these addresses:

- Web application: http://localhost:5173
- Swagger API page: http://localhost:5242/swagger
- API health check: http://localhost:5242/health

Local development login:

```text
Email:    admin@library.local
Password: Admin@12345
```

Change the development password before publishing or submitting a public copy.

## Optional frontend configuration

The frontend uses `http://localhost:5242/api` by default. To use another API
address, copy `frontend/.env.example` to `frontend/.env` and change
`VITE_API_URL`. Restart Vite after changing an environment file.

## Recommended first-use order

Some records depend on earlier records, so use this order:

1. Log in as the administrator.
2. Create a branch.
3. Add books to that branch.
4. Register members.
5. Borrow or reserve a book for a member.
6. Return borrowed books and update reservation statuses.
7. Review the dashboard and reports.

## Useful development commands

```bash
# Build the complete backend solution
cd backend
dotnet build LibraryManagementSystem.sln

# Create a migration after changing an entity or DbContext configuration
dotnet tool run dotnet-ef migrations add MigrationName \
  --project src/LibraryManagement.Infrastructure \
  --startup-project src/LibraryManagement.Api

# Apply migrations manually (startup also does this)
dotnet tool run dotnet-ef database update \
  --project src/LibraryManagement.Infrastructure \
  --startup-project src/LibraryManagement.Api

# Check and build the frontend
cd ../frontend
npm run lint
npm run build
```

## Main API routes

All routes except login require a JWT bearer token.

| Area | Route | Purpose |
|---|---|---|
| Authentication | `POST /api/auth/login` | Sign in and receive a token |
| Dashboard | `GET /api/dashboard` | Load summary totals |
| Branches | `/api/branches` | Manage library branches |
| Books | `/api/books` | Manage books and copy counts |
| Members | `/api/members` | Manage library members |
| Borrowing | `/api/borrow-records` | Borrow and return books |
| Reservations | `/api/reservations` | Manage the reservation queue |
| Reports | `GET /api/reports` | Load date-based activity reports |

Admin users can perform destructive management actions. Admin and Librarian
users can perform normal library operations.
