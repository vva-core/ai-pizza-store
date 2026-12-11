import { defineConfig } from "orval";

// Generates Zod schemas (runtime validation) from the API spec.
// TS types come from openapi-typescript; orval is used for Zod only.
export default defineConfig({
  api: {
    input: { target: "../../apps/api/openapi.json" },
    output: { client: "zod", target: "./src/generated/zod.ts", mode: "single" },
  },
});
