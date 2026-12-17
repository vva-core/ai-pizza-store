# Pizza Store

An AI-driven pizza store. Customers order through a chat widget, and an AI assistant takes the order and the delivery address and places it.

## Stack
- **Monorepo:** Nx 24, Bun as the package manager
- **API:** .NET 10 (ASP.NET Core), EF Core + Npgsql
- **DB:** PostgreSQL
- **Web:** Vue 3 + Vite, Vue Router, Pinia, Tailwind CSS v4, Vitest
- **AI:** Google Gemini through `IChatClient` (Microsoft.Extensions.AI)

## Layout
```
apps/
  api/    .NET 10 Web API          (src/PizzaStore.Api, tests/PizzaStore.Api.Tests)
  web/    Vue 3 storefront         (chat widget added later)
libs/
  api/    @pizza-store/api-client  (typed client generated from apps/api/openapi.json)
```

## Getting started
Requires Bun and the .NET 10 SDK (pinned in `global.json`).

```bash
bun install
bunx nx graph       # see the project graph
bun run dev         # API on http://localhost:5080 and web on http://localhost:5173
                    # (web proxies /api/* to the API in dev)
bunx nx test api
bunx nx build api
bunx nx run-many -t build typecheck test -p web
```
