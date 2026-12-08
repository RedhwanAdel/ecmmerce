# E-Commerce Platform

A full-stack e-commerce application with an ASP.NET Core Web API backend and an Angular frontend.

## Technology stack

- **Backend:** C#, ASP.NET Core 8 Web API
- **Architecture:** API, Core and Infrastructure projects
- **Data access:** Entity Framework Core
- **Frontend:** Angular 18, TypeScript, Angular Material
- **Real-time client library:** Microsoft SignalR client
- **Payments:** Stripe.js integration
- **Additional services:** Redis (provided through Docker Compose)

## Repository structure

```text
.
├── API/                 # HTTP API, controllers and middleware
├── Core/                # Core application and domain components
├── Infrastructure/      # Infrastructure implementations and persistence
├── client/              # Angular application
├── docker-compose.yml   # Redis service
└── ecmmerce.sln
```

## API areas

The API includes controllers for accounts, administration, shopping carts, orders, payments and products.

## Prerequisites

- .NET 8 SDK
- Node.js and npm
- SQL Server (configure the connection string for your environment)
- Docker Desktop (optional, for Redis)

## Getting started

### 1. Start Redis

```bash
docker compose up -d
```

### 2. Configure and run the API

Set the required database connection string in the API configuration. Do not commit real credentials.

```bash
dotnet restore ecmmerce.sln
dotnet build ecmmerce.sln
dotnet run --project API/API.csproj
```

### 3. Run the Angular client

```bash
cd client
npm install
npm start
```

## Configuration

Use local or environment-specific configuration for database credentials, payment provider keys, and any external service settings. Never publish secrets in the repository.

## Project status

This repository contains the application source code. Review the API and client configuration for the exact local development URLs and required environment variables.
