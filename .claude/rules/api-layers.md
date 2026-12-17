---
paths:
  - "apps/api/**/*.{cs,csproj,slnx}"
---

# API layers

- Endpoints only translate between HTTP and services. Business rules go in `PizzaStore.Core`.
- The planned MCP server (`PizzaStore.Mcp`) calls the API over HTTP and references only Contracts. Its tools hold no business rules.
- Endpoints never use the DbContext. `PizzaStore.Api` references `PizzaStore.Data` only to register it in DI.
- Core services use the EF Core DbContext directly. Do not wrap it in repository interfaces.
- `ArchitectureTests` pins each project's references. If it fails, fix the reference; do not change the test's allowed list without asking.
