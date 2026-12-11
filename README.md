# TaskFlow

TaskFlow is a portfolio project for managing tasks, categories, priorities, and progress. This repository currently contains only the initial architecture; application features are intentionally not implemented yet.

See [PROJECT_CONTEXT.md](./PROJECT_CONTEXT.md) for the agreed scope and acceptance criteria.
See [docs/development-patterns.md](./docs/development-patterns.md) for illustrative layer-by-layer examples and the frontend test-file convention.

## Architecture

```text
src/
  TaskFlow.Api/             ASP.NET Core HTTP boundary and API configuration
  TaskFlow.Application/     Application services, DTOs, and contracts
  TaskFlow.Domain/          Domain entities and enums
  TaskFlow.Infrastructure/  SQL Server / EF Core and repository implementations
tests/
  TaskFlow.Tests/           .NET unit tests
frontend/
  taskflow-web/             Angular application
    src/app/core/           App-wide services and guards
    src/app/shared/         Reusable components and models
    src/app/features/tasks/ Task feature modules, pages, and services
      */examples/           Inert samples nested in their corresponding layer folders
    src/app/layout/         Shared layout components
    tests/app/              Angular specs mirroring src/app/
```

The dependency direction is inward: API and Infrastructure depend on Application; Application depends on Domain. The test project references the layers it will exercise. The Angular app is organized around shared/core concerns and feature-specific code.

## Technology

- .NET 10 / ASP.NET Core Web API
- Angular 21, Angular Material, and Tailwind CSS
- SQL Server with Entity Framework Core
- xUnit

## Current status

The projects and references are scaffolded. Sample code under `Examples` demonstrates patterns but is not part of the TaskFlow product: the sample API controller is excluded from discovery, its EF Core context is not registered, and the Angular sample is not routed. There are no production task endpoints, domain entities, database context, or feature screens yet. Connection strings and database startup are intentionally deferred.

## Build and test

```sh
dotnet restore
dotnet build
dotnet test

cd frontend/taskflow-web
npm install
npm run build
npm test
```
