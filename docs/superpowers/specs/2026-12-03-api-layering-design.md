# API layering, shared contracts, MCP server: design

Date: 2026-12-03 · Status: approved in conversation

## Intent

Customers order pizza by chatting with an AI assistant. The assistant uses an **MCP server**. The MCP server asks the user follow-up questions through its tool definitions and calls the **.NET REST API**. The Vue storefront calls the same API. Request and response types must have **one source of truth**, used by the backend, the frontend and the AI side.

## Goals

- Clear layers: endpoints, then services, then data, enforced by the compiler and not only by convention.
- The REST API is the only way into business logic, for both the storefront and the MCP server.
- Contract types are written once in C#. The API and MCP server use them directly, and TypeScript consumers get generated types, Zod schemas and a typed client.
- Drift between the C# contracts and the TS code fails a build or CI and is never discovered at runtime.

## Non-goals (for this "base" step)

- Domain features (menu, orders), EF Core entities, Postgres. These are separate later steps.
- The Vue app itself. `libs/api-client` is built now, and the web app consumes it later.
- Hosting the AI conversation (the chat backend). That is a later step.

## Anti-goals

- Business rules in endpoints or in MCP tools.
- Hand-written TS copies of API types.
- Repository interfaces wrapped around EF Core (rejected as ceremony for this app size).

## Approaches considered

- **A. One project per layer (chosen).** Contracts / Core / Data / Api / Mcp. The compiler enforces the boundaries, which matches the controller/service/data split the user asked for.
- B. One API project with feature folders. Fewer files, but the layers are only a convention.
- C. Full clean architecture (Domain/Application/Infrastructure + repositories). Too much ceremony for this app size.
- Zod-first shared package, rejected: the backend is C#, so the C# classes would have to be generated from Zod, losing validation and making entity mapping awkward. Zod is generated _from_ OpenAPI for the frontend instead.

## Design

### .NET projects (`apps/api/src`)

| Project                | Holds                                                                 | References                                   |
| ---------------------- | --------------------------------------------------------------------- | -------------------------------------------- |
| `PizzaStore.Contracts` | DTO records with `[Description]` text (read by OpenAPI and by the AI assistant) | none                                         |
| `PizzaStore.Core`      | services, domain rules                                                | Contracts, Data                              |
| `PizzaStore.Data`      | EF Core DbContext, entities, migrations (empty for now)               | none                                         |
| `PizzaStore.Api`       | minimal-API endpoints only (HTTP ↔ services), composition root        | Contracts, Core, Data (DI registration only) |
| `PizzaStore.Mcp`       | MCP server: tools call the API over HTTP                              | Contracts                                    |

Rule: endpoints never use the DbContext, and MCP tools never contain rules. The MCP server is a separate process that calls the API over HTTP.

### Contract → TS pipeline

```
Contracts ─▶ Api build writes apps/api/openapi.json (committed)
          ─▶ libs/api (@pizza-store/api-client): generated schema.d.ts (types), zod.ts (Zod) (git-ignored); client.ts (openapi-fetch)
          ─▶ apps/web imports @pizza-store/api-client
```

- **Nx chain:** `api:build` → `api-client:generate` → `web:serve` / `build` / `typecheck` / `test`. Generation runs on demand;

- **What is committed (changed 2026-12-17):** only `openapi.json`, so a PR shows API changes. The generated TS is git-ignored and always regenerated.
- **CI check (`bun run check:contracts`):** `web:typecheck` regenerates everything and fails if the Vue code no longer compiles against the current API; then `git diff --exit-code apps/api/openapi.json` fails if the committed spec is stale. CI must block the PR on either.

### MCP server

- It uses the official MCP C# SDK with HTTP transport, so a backend-hosted AI conversation can reach it. It runs on its own port.
- Its tools take and return Contracts types. Required inputs plus their `[Description]` text are what make the assistant ask follow-up questions.
- In this base step it offers a single tool that calls `GET /health`, to prove the MCP → API path works.

## Left to the builder

Exact package versions, ports (API 5080 is set; MCP on the next free port), Nx target names, and which generator produces Zod. Mark each choice in the plan.
