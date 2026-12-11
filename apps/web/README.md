# web

Vue 3 + Vite storefront. Talks to the API only through `@pizza-store/api-client` (`libs/api`).

Run from the repo root:

```bash
bunx nx serve web       # dev server on http://localhost:5173
bunx nx build web       # production build to apps/web/dist
bunx nx typecheck web   # vue-tsc
bunx nx test web        # vitest
```
