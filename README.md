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
  api/    .NET 10 Web API          (added in step 2)
  web/    Vue 3 storefront + chat  (added later)
```

## Getting started
```bash
bun install
bunx nx graph     # see the project graph
```
