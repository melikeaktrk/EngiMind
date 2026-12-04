# EngiMind

EngiMind is a .NET 8 and React + TypeScript foundation for an engineering knowledge assistant. This initial setup provides the frontend shell, layered API solution, SQL Server data model, and the first EF Core migration. Chat, authentication, document processing, embeddings, and RAG are intentionally left for later phases.

## Requirements

- .NET 8 SDK
- Node.js 20.19+ and npm
- SQL Server with an existing `EngiMindDb` database and Windows Authentication

The API reads `ConnectionStrings:DefaultConnection` from configuration. The checked-in development value targets `localhost` with Windows Authentication; do not put passwords, API keys, or other credentials in tracked configuration.

## Run the frontend

```powershell
cd frontend
npm install
npm run dev
```

The Vite development server is available at `http://localhost:5173`. Copy `.env.example` to `.env.local` to override `VITE_API_BASE_URL`.

## Build and run the API

```powershell
dotnet build EngiMind.sln
dotnet run --project backend\EngiMind.API\EngiMind.API.csproj --launch-profile http
```

The API listens at `http://localhost:5101`; Swagger is available at `/swagger` and the health endpoint at `/api/health`.

## Database migrations

The initial migration creates the Users, Roles, UserRoles, EngineeringFields, Categories, Documents, DocumentChunks, Conversations, Messages, MessageSources, and Feedbacks tables. It does not create or drop the database.

```powershell
dotnet ef migrations add InitialCreate --project backend\EngiMind.DataAccess --startup-project backend\EngiMind.API --output-dir Migrations
dotnet ef database update --project backend\EngiMind.DataAccess --startup-project backend\EngiMind.API
```

The existing SQL Server database must be reachable using the current Windows account before applying migrations.
