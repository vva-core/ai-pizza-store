// Public API of @pizza-store/api-client. Only what is exported here is meant to be used by apps.
export {
  type ApiClient,
  type ApiClientOptions,
  createApiClient,
  HttpApiClient,
  type InputArgs,
} from "./client/client";
export {
  defineEndpoint,
  type Endpoint,
  type EndpointInput,
  type EndpointOutput,
} from "./client/endpoint";
export { ApiError, ContractError } from "./client/errors";
export * from "./api/endpoints";
export type { paths } from "./generated/schema";
