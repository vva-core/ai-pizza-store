import { type ZodError, z } from "zod";

/** A response received from the API does not match its contract. */
export class ContractError extends Error {
  constructor(
    /** e.g. "GET /health" */
    readonly route: string,
    readonly zodError: ZodError,
  ) {
    super(`${route}: response does not match the contract\n${z.prettifyError(zodError)}`, { cause: zodError });
    this.name = "ContractError";
  }
}

/** The API answered with an error status (4xx/5xx). */
export class ApiError extends Error {
  constructor(
    readonly route: string,
    readonly status: number,
    /** Parsed error body, e.g. ProblemDetails. */
    readonly body: unknown,
  ) {
    super(`${route}: request failed with status ${status}`);
    this.name = "ApiError";
  }
}
