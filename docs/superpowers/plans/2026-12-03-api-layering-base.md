# API layering base: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the layered .NET solution (Contracts / Core / Data / Api / Mcp), the build-time OpenAPI spec, and the generated `@pizza-store/api-client` TS package. A single `/health` slice runs through every layer to prove it all works.

**Architecture:** One project per layer, with boundaries enforced by project references and checked by an architecture test. The API generates `apps/api/openapi.json` at build time. `libs/api-client` generates TS types, Zod schemas and an openapi-fetch client from that spec. The MCP server is a separate ASP.NET Core process (HTTP transport) whose tools call the API over HTTP using Contracts types.

**Tech Stack:** .NET 10 (SDK 10.0.404 via `~/.dotnet`), xUnit, ModelContextProtocol.AspNetCore 2.4.0, Microsoft.Extensions.ApiDescription.Server 10.0.15, Nx 24, Bun, openapi-typescript 7.13.0, openapi-fetch 0.17.0, orval 8.51.0 (Zod output only), zod 4.6.7, TypeScript.

**Spec:** `docs/superpowers/specs/2026-12-03-api-layering-design.md`

## Global Constraints
- All .NET projects target `net10.0` and inherit `apps/api/Directory.Build.props` (Nullable, ImplicitUsings, TreatWarningsAsErrors).
- Microsoft.* package versions are pinned to the `10.0.*` line, never 11.x.
- Allowed references: Contracts → none. Data → none. Core → Contracts, Data. Api → Contracts, Core, Data. Mcp → Contracts only.
- Endpoints never use the DbContext, and MCP tools contain no business rules.
- API on `http://localhost:5080`, MCP on `http://localhost:5081` (MCP endpoint at `/mcp`).
- Generated files are committed: `apps/api/openapi.json` and `libs/api-client/src/generated/**`.
- Shell for every dotnet command: `export DOTNET_ROOT="$HOME/.dotnet" PATH="$HOME/.dotnet:$PATH"`.

## Review Focus
1. **A forbidden project reference added later** (for example Mcp → Core). The architecture test must fail. Owned by Task 1.
2. **A contract changed without regenerating.** `bun run check:contracts` must exit non-zero. Owned by Task 3.
3. **The API is down while the AI assistant calls an MCP tool.** The tool returns a readable error result instead of the server crashing. Owned by Task 4.
4. **The spec is non-deterministic** (machine paths or timestamps in `openapi.json`), so `check:contracts` fails on a clean tree. Build twice and diff. Owned by Task 2.
5. **A missing `[Description]` on a contract property.** The text must appear in `openapi.json` as `description`. Owned by Task 2.

---

### Task 0: Branch
- [ ] `git checkout -b feat/layered-architecture` (and commit the spec + this plan as the first commit: `docs: api layering design and plan`).

### Task 1: Layer projects + health slice through Core

**Files:**
- Create: `apps/api/src/PizzaStore.Contracts/PizzaStore.Contracts.csproj`, `Health/HealthResponse.cs`
- Create: `apps/api/src/PizzaStore.Core/PizzaStore.Core.csproj`, `Health/IHealthService.cs`, `Health/HealthService.cs`, `DependencyInjection.cs`
- Create: `apps/api/src/PizzaStore.Data/PizzaStore.Data.csproj`, `DependencyInjection.cs` (empty registration for now)
- Modify: `apps/api/src/PizzaStore.Api/Program.cs`, `PizzaStore.Api.csproj`, add `Endpoints/HealthEndpoints.cs`
- Modify: `apps/api/PizzaStore.slnx` (add the three projects)
- Test: `apps/api/tests/PizzaStore.Api.Tests/ArchitectureTests.cs`, existing `HealthEndpointTests.cs`

**Interfaces (Produces):**
- `namespace PizzaStore.Contracts.Health; public sealed record HealthResponse([property: Description("Overall API status, \"ok\" when healthy")] string Status);`
- `namespace PizzaStore.Core.Health; public interface IHealthService { HealthResponse GetHealth(); }`
- `PizzaStore.Core.DependencyInjection.AddCore(this IServiceCollection)` and `PizzaStore.Data.DependencyInjection.AddData(this IServiceCollection, IConfiguration)`
- `PizzaStore.Api.Endpoints.HealthEndpoints.MapHealthEndpoints(this IEndpointRouteBuilder)` maps `GET /health` → `Results.Ok(IHealthService.GetHealth())`, `.WithName("Health")`, `.Produces<HealthResponse>()`

- [ ] **Step 1: Write the failing architecture test** `ArchitectureTests.Layer_references_follow_the_rules` (`[Theory]`, one row per project). Parse each `src/<Project>/<Project>.csproj` and read the file names of its `ProjectReference` items. Use project files, not compiled assemblies, because the compiler drops references that aren't used. Assert that they equal exactly:
  Contracts → {} · Data → {} · Core → {Contracts, Data} · Api → {Contracts, Core, Data}.
  Change `HealthEndpointTests` to deserialize into `PizzaStore.Contracts.Health.HealthResponse` (drop the private record).
- [ ] **Step 2:** `dotnet test apps/api/PizzaStore.slnx` → FAIL (projects don't exist).
- [ ] **Step 3:** Create the projects with `dotnet new classlib`, delete `Class1.cs`, add the references above and `dotnet sln add`. Implement the interfaces listed. In Program.cs: `builder.Services.AddCore().AddData(builder.Configuration);` and `app.MapHealthEndpoints();`.- [ ] **Step 4:** `dotnet test apps/api/PizzaStore.slnx` → PASS (2 tests). `bunx nx build api` shows 0 warnings.
- [ ] **Step 5:** Commit `feat(api): split into Contracts/Core/Data/Api layers`.

### Task 2: Build-time OpenAPI spec

**Files:** Modify `apps/api/src/PizzaStore.Api/PizzaStore.Api.csproj`, `apps/api/project.json` (build `outputs`); Create `apps/api/openapi.json` (generated); Test `apps/api/tests/PizzaStore.Api.Tests/OpenApiDocumentTests.cs`

**Interfaces (Produces):** `apps/api/openapi.json`, written on every `dotnet build` of the Api project. It contains path `/health` and schema `HealthResponse` with `status.description`.

- [ ] **Step 1: Failing test** `OpenApiDocumentTests.Spec_file_describes_health`. Read `apps/api/openapi.json` (path resolved from `AppContext.BaseDirectory` up to the `apps/api` folder) and assert that `paths["/health"].get.operationId == "Health"`, that `components.schemas.HealthResponse.properties.status.description == "Overall API status, \"ok\" when healthy"`, and that `required` contains `"status"`.
- [ ] **Step 2:** Run → FAIL (file missing).
- [ ] **Step 3:** Add `Microsoft.Extensions.ApiDescription.Server` 10.0.15 (PrivateAssets all) with `<OpenApiDocumentsDirectory>$(MSBuildProjectDirectory)/../..</OpenApiDocumentsDirectory>` and `<OpenApiGenerateDocumentsOptions>--file-name openapi</OpenApiGenerateDocumentsOptions>`. Add `"outputs": ["{projectRoot}/openapi.json"]` to the Nx `build` target so the cached build restores the file.
- [ ] **Step 4:** Run → PASS. **Determinism check (Review Focus 4):** build twice and run `git diff --stat apps/api/openapi.json`; the second build must show no change and no absolute paths.
- [ ] **Step 5:** Commit `feat(api): generate openapi.json at build time`.

### Task 3: `@pizza-store/api-client` package

**Files:** Create `libs/api-client/{package.json,project.json,tsconfig.json,orval.config.ts,src/index.ts,src/client.test.ts}`, generated `src/generated/schema.d.ts` and `src/generated/zod.ts`. Modify root `package.json` (`"workspaces": ["apps/*", "libs/*"]`, scripts `check:contracts`, devDeps `typescript`, `openapi-typescript`, `orval`), `.gitattributes` (`libs/api-client/src/generated/** linguist-generated`).

**Interfaces (Produces):**
- `export function createApiClient(baseUrl: string)`, which returns `openapi-fetch` `Client<paths>`
- `export type HealthResponse = components["schemas"]["HealthResponse"]`
- `export * as schemas from "./generated/zod"` (includes the Zod schema for the `Health` response; use the name orval generates and re-export it as `healthResponseSchema`)
- Nx project `api-client`: target `generate` (`dependsOn: ["api:build"]`, inputs `{workspaceRoot}/apps/api/openapi.json`, outputs `{projectRoot}/src/generated`), plus `typecheck` (`tsc --noEmit`, dependsOn `generate`) and `test` (`bun test`, dependsOn `generate`).
- Root script `"check:contracts": "nx run-many -t build generate && git diff --exit-code apps/api/openapi.json libs/api-client/src/generated"`

- [ ] **Step 1: Failing test** `client.test.ts`:
  - `healthResponseSchema.parse({ status: "ok" })` returns `{ status: "ok" }`
  - `healthResponseSchema.safeParse({}).success === false`
  - type-level: `const r: HealthResponse = { status: "ok" }` compiles. Assert `createApiClient("http://x").GET` is a function.
- [ ] **Step 2:** `bunx nx test api-client` → FAIL.
- [ ] **Step 3:** Implement. Generate types with `openapi-typescript ../../apps/api/openapi.json -o src/generated/schema.d.ts`; Zod with orval (`client: "zod"`, input the same spec, output `src/generated/zod.ts`). Runtime deps are `openapi-fetch`, `zod`.
- [ ] **Step 4:** `bunx nx run-many -t test typecheck -p api-client` → PASS. **Drift check (Review Focus 2):** temporarily add a property to `HealthResponse`, then run `bun run check:contracts` → exits 1. Revert, run it again → exits 0.
- [ ] **Step 5:** Commit `feat(api-client): generated TS types, zod schemas and typed client`.

### Task 4: MCP server

**Files:** Create `apps/api/src/PizzaStore.Mcp/{PizzaStore.Mcp.csproj,Program.cs,Tools/HealthTools.cs,appsettings.json,Properties/launchSettings.json}`, `apps/api/tests/PizzaStore.Mcp.Tests/{PizzaStore.Mcp.Tests.csproj,HealthToolsTests.cs}`. Modify `PizzaStore.slnx`, `apps/api/project.json` (target `serve-mcp`), root `package.json` (`"dev": "nx run-many -t serve serve-mcp -p api"`), `ArchitectureTests` (add the Mcp row: Mcp → {Contracts}), README.

**Interfaces (Consumes):** `HealthResponse`, `GET /health`. **(Produces):**
- Config `Api:BaseUrl` (default `http://localhost:5080`), with a typed `HttpClient` named `"api"` pointed at it.
- `[McpServerToolType] public sealed class HealthTools` has a tool `check_api_health`. Description: "Checks whether the pizza store API is reachable and healthy. Call this if other tools fail." Returns `HealthResponse`.
- `Program.cs`: `AddMcpServer().WithHttpTransport().WithTools<HealthTools>()`, `app.MapMcp("/mcp")`, port 5081.

- [ ] **Step 1: Failing tests** in `HealthToolsTests`, using `WebApplicationFactory<Program>` of the Mcp app. Replace the `"api"` HttpClient's primary handler with a stub, and connect an `McpClient` over `HttpClientTransport` using the factory's HttpClient at `/mcp`:
  - `Lists_check_api_health_tool`: `ListToolsAsync()` contains `check_api_health` with a non-empty description.
  - `Check_api_health_returns_api_status`: the stub returns `{"status":"ok"}`, the call result's text JSON has `status == "ok"`, and `IsError` is false.
  - `Check_api_health_reports_unreachable_api` (Review Focus 3): the stub throws `HttpRequestException`, the call result has `IsError == true`, its text contains `"API unreachable"`, and the client does not throw.
- [ ] **Step 2:** `dotnet test apps/api/PizzaStore.slnx` → FAIL.
- [ ] **Step 3:** Implement. Catch `HttpRequestException` in the tool and throw `McpException("API unreachable: …")` so the SDK returns an error result.
- [ ] **Step 4:** Tests PASS. Manual check: `bun run dev`, then `bunx @modelcontextprotocol/inspector` against `http://localhost:5081/mcp`. Calling `check_api_health` gives `{"status":"ok"}`. Stop the API and call again, which gives an error result.
- [ ] **Step 5:** Update the README (layout table, ports, `bun run check:contracts`). Commit `feat(mcp): MCP server with health tool calling the API`.

### Task 5: Final verification
- [ ] `bunx nx run-many -t build test typecheck` passes with 0 warnings. `bun run check:contracts` exits 0 on a clean tree. `git status` is clean (no bin/obj/node_modules).
