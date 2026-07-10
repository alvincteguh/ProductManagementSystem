Features:
- JWT-based authentication (Login / Registration)
- Authorization-protected endpoints
- Product CRUD (Create, Read, Update, Delete)
- Product search by name and/or price range (with paging)
- Data Annotation validation on all input models
- Custom Exception handling + Serilog logging
- Repository Pattern over EF Core, fully async
- xUnit test suite (repositories, services, controllers) targeting 80% coverage
- React UI for Login, Register, Add/Edit/Delete Product, Change Password

1. Prerequisites

| Tool | Version | Notes |
|---|---|---|
| .NET SDK | 6.0 (LTS) | https://dotnet.microsoft.com/download/dotnet/6.0 |
| Node.js | 18+ | https://nodejs.org |
| A REST client | optional | Swagger UI is included, or use Postman |

2. Database Setup (SQL Server)
Run Script CREATE DB AND TABLE in database folder

3. Backend Setup (ASP.NET Core Web API)

3.1 Run the API

By default the API listens on `https://localhost:5001` and `http://localhost:5000` (check the console output for the exact URLs — Kestrel picks ports from `Properties/launchSettings.json` or auto-assigns them).

Swagger UI (development only): `https://localhost:5001/swagger`

3.2 Using Token for Authorization

- `POST /api/auth/register` with `{ "userId": "demo", "password": "Password1!" }` → returns a JWT.
- Click Authorize in Swagger and paste `Bearer <token>`.
- Call the `/api/products` endpoints.

4. Frontend Setup (React)

Run `npm install` in frontend/pms-client

, and then `npm start`.
