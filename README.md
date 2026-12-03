# Pizza Store

An AI-driven pizza store. Customers order through a chat widget, and Claude takes the order and the delivery address and places it.

## Stack
- **Monorepo:** Nx 24, Bun as the package manager
- **API:** .NET 10 (ASP.NET Core), EF Core + Npgsql
- **DB:** PostgreSQL
- **Web:** Vue 3 + Vite
- **AI:** Claude (Anthropic Messages API, tool use)

## Layout
```
apps/
  api/    .NET 10 Web API          (src/PizzaStore.Api, tests/PizzaStore.Api.Tests)
  web/    Vue 3 storefront + chat  (added later)
```

## Getting started
Requires Bun and the .NET 10 SDK (pinned in `global.json`).

```bash
bun install
bunx nx graph       # see the project graph
bun run dev         # API on http://localhost:5080 (GET /health), same as `bunx nx serve api`
bunx nx test api
bunx nx build api
```
