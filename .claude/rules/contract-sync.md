---
paths:
  - "apps/api/openapi.json"
  - "apps/api/src/PizzaStore.Contracts/**"
  - "apps/api/src/PizzaStore.Api/Endpoints/**"
  - "apps/web/src/api/**"
  - "libs/api/**"
  - ".github/**"
  - "/package.json"
---

# API contract sync

The C# records in `PizzaStore.Contracts` are the single source of truth for API types.

- Never hand-edit `apps/api/openapi.json` or `libs/api/src/generated/`. Change the C# types or endpoints, then run `bunx nx run web:typecheck` to regenerate both.
- Commit `openapi.json` with the C# change. The generated TS is git-ignored.
- Never hand-write TS copies of API types. Derive them from the generated Zod schemas, as in `libs/api/src/api/endpoints/health/health.ts`.
- A new API endpoint also needs a `defineEndpoint` entry under `libs/api/src/api/endpoints/`.
- Put `[Description]` on contract properties. It ends up in the OpenAPI spec and is what the AI assistant will read.
- No git hooks (husky, lefthook, pre-commit). Drift is to be enforced in CI with `bun run check:contracts`.
- When Claude runs `git commit`, the Claude Code hook `.claude/hooks/check-contracts.sh` runs `check:contracts`, stages the regenerated spec if it drifted, and blocks the commit on type errors. It covers only Claude's commits; CI stays the gate.
