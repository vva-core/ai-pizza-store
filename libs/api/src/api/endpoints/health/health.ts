import type { z } from "zod";
import { defineEndpoint } from "../../../client/endpoint";
import { HealthResponse as HealthResponseSchema } from "../../../generated/zod";

export { HealthResponseSchema };
export type HealthResponse = z.output<typeof HealthResponseSchema>;

export const getHealth = defineEndpoint({
  method: "GET",
  path: "/health",
  response: HealthResponseSchema,
});
