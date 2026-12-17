# Pizza Store

Customers order pizza by chatting with an AI assistant. Nx + Bun monorepo: .NET 10 API (`apps/api`), Vue 3 storefront (`apps/web`), typed TS client (`libs/api`, Nx project name `api-client`).

## Commands

Run from the repo root.

- Dev servers: `bun run dev` (API on :5080, web on :5173; web proxies `/api/*` to the API)
- API tests: `bunx nx test api`
- One API test class: `dotnet test apps/api/PizzaStore.slnx --filter "FullyQualifiedName~HealthEndpointTests"`
- Web tests: `bunx nx test web`
- One web test file: `cd apps/web && bunx vitest run src/views/__tests__/HomeView.spec.ts`
- Typecheck web against the current API: `bunx nx run web:typecheck` (rebuilds the API and regenerates the TS client first)

## Development workflow

Before editing any file for a new feature or fix, be on its own branch:

1. Branch name: `<type>/<short-name>`, e.g. `feat/menu-endpoint`. Types: `feat`, `fix`, `chore`, `docs`, `refactor`, `test`, `build`.
2. If the type or name is missing or unclear, ask before creating the branch.
3. If there are uncommitted changes, ask what to do with them before switching.
4. Create the branch from up-to-date `main`. If already on the right branch, stay there.

## Rules

Area-specific rules live in `.claude/rules/` and load automatically when you work on matching files. When planning, check that folder for relevant rules first.

- The chat model must always be free tier only.
