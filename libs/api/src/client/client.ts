import createClient, { type Client } from "openapi-fetch";
import { ZodError, type z } from "zod";
import type { paths } from "../generated/schema";
import type { AnyEndpoint, EndpointInput, EndpointOutput, EndpointRequest, HttpMethod } from "./endpoint";
import { ApiError, ContractError } from "./errors";

export interface ApiClientOptions {
  /** Custom fetch, e.g. for tests. Defaults to globalThis.fetch. */
  fetch?: (request: Request) => Promise<Response>;
}

/** No input argument when the endpoint has no request schemas; a required one otherwise. */
export type InputArgs<E extends AnyEndpoint> = [keyof EndpointInput<E>] extends [never]
  ? []
  : [input: EndpointInput<E>];

export interface ApiClient {
  send<E extends AnyEndpoint>(endpoint: E, ...input: InputArgs<E>): Promise<EndpointOutput<E>>;
}

export function createApiClient(baseUrl: string, options: ApiClientOptions = {}): ApiClient {
  return new HttpApiClient(baseUrl, options);
}

export class HttpApiClient implements ApiClient {
  private readonly http: Client<paths>;

  constructor(baseUrl: string, options: ApiClientOptions = {}) {
    this.http = createClient<paths>({ baseUrl, fetch: options.fetch });
  }

  async send<E extends AnyEndpoint>(endpoint: E, ...[input]: InputArgs<E>): Promise<EndpointOutput<E>> {
    const route = `${endpoint.method} ${endpoint.path}`;
    const { path, query, body }: { [K in keyof EndpointRequest]?: unknown } = input ?? {};

    //@ts-expect-error openapi-fetch wants literal method/route types; endpoints carry plain strings
    const { data, error, response } = await this.http.request(endpoint.method.toLowerCase(), endpoint.path, {
      params: { path, query },
      body,
    });

    if (!response.ok) {
      throw new ApiError(route, response.status, error);
    }
    return parseResponse(route, endpoint.response, data) as EndpointOutput<E>;
  }
}

function parseResponse(route: string, schema: z.ZodType, value: unknown) {
  try {
    return schema.parse(value);
  } catch (error) {
    if (error instanceof ZodError) {
      throw new ContractError(route, error);
    }
    throw error;
  }
}
