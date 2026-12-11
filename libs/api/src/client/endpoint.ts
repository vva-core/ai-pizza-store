import type { z } from "zod";

export type HttpMethod = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

/**
 * Zod schemas for the parts of a request; each one present becomes a required input.
 * Used for typing only: request values are not parsed at runtime.
 */
export interface EndpointRequest {
  path?: z.ZodType;
  query?: z.ZodType;
  body?: z.ZodType;
}

/** Plain-data description of one API endpoint. The ApiClient takes it and does the call. */
export interface Endpoint<
  M extends HttpMethod,
  Req extends EndpointRequest,
  Res extends z.ZodType = z.ZodType,
> {
  method: M;
  /** Route template as in the API, e.g. "/orders/{id}". */
  path: string;
  request?: Req;
  /** Schema of the success body; every successful response is parsed with it. */
  response: Res;
}

export type AnyEndpoint = Endpoint<HttpMethod, EndpointRequest, z.ZodType>;

/** Identity helper: lets TypeScript infer input/output types from the schemas. */
export function defineEndpoint<M extends HttpMethod, Res extends z.ZodType, Req extends EndpointRequest = {}>(
  endpoint: Endpoint<M, Req, Res>,
): Endpoint<M, Req, Res> {
  return endpoint;
}

/** What send() needs for an endpoint: { path?, query?, body? }, one key per request schema. */
export type EndpointInput<E extends AnyEndpoint> =
  E extends Endpoint<infer _M, infer Req, infer _Res>
    ? { [K in keyof Req as Req[K] extends z.ZodType ? K : never]: z.input<Extract<Req[K], z.ZodType>> }
    : never;

/** What send() returns: the parsed success body. */
export type EndpointOutput<E extends AnyEndpoint> = z.output<E["response"]>;
