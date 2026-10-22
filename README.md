# MyCommerce API

ASP.NET Core backend service for a multi-service e-commerce portfolio project.

## Overview

MyCommerce-API provides product operations and demonstrates modern backend development concepts, including layered responsibilities, authorization, database integration, caching, search infrastructure, and automated API checks.

## Technologies

- ASP.NET Core / C#
- PostgreSQL
- Entity Framework Core
- MediatR and CQRS
- Redis
- Elasticsearch
- SignalR
- Hangfire
- Docker Compose
- xUnit

## Features

- Product CRUD endpoints
- Product listing and retrieval
- JWT-based authentication integration
- Role-based authorization for Admin operations
- Database persistence
- Caching and supporting infrastructure integrations
- API testing

## Architecture

The API is responsible for product management.

Authentication is managed by a separate service, **MyCommerce-AUTH**.

The frontend application, **MyCommerce-UI**, communicates with this API using HTTP requests.

Protected product operations require valid JWT access tokens with appropriate role claims.

## Local Setup

### Requirements

- Compatible .NET SDK
- Docker Desktop / Docker Compose
- Required local configuration and development secrets

### Start Infrastructure

From the repository root:

```bash
docker compose up -d
```

Review the Compose configuration before starting containers.

### Start API

```bash
cd MyCommerce.API
dotnet run --urls http://localhost:5150
```

## Tests

A separate xUnit project named `MyCommerce.ApiSmokeTests` contains HTTP smoke tests.

These tests require the API and its dependencies to be running locally on port 5150.

```bash
cd MyCommerce.ApiSmokeTests
dotnet test
```

## Authentication

This API integrates with MyCommerce-AUTH and validates JWT access tokens.

Admin-only endpoints should enforce role-based authorization on the server.

Secrets and signing keys must never be committed to source control.

## Limitations

The included HTTP smoke tests are not fully isolated integration tests. They require a running application and supporting services.

This repository represents the product backend of a broader portfolio system and does not constitute a complete production e-commerce deployment.

## Related Projects

- MyCommerce-AUTH
- MyCommerce-UI

## Project Status

Educational backend project demonstrating ASP.NET Core, API design, authorization, database integrations, and testing.
