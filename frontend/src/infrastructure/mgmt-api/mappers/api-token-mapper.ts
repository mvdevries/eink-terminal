import { ApiToken, CreatedApiToken } from '../../../domain/auth/api-token';
import { ApiTokenResponse } from '../generated/models/api-token-response';
import { CreatedApiTokenResponse } from '../generated/models/created-api-token-response';

export function toApiToken(response: ApiTokenResponse): ApiToken {
  return {
    id: response.id,
    name: response.name,
    keyId: response.keyId,
    createdAt: response.createdAt,
    lastUsedAt: response.lastUsedAt,
  };
}

export function toCreatedApiToken(response: CreatedApiTokenResponse): CreatedApiToken {
  return {
    id: response.id,
    name: response.name,
    keyId: response.keyId,
    secret: response.secret,
  };
}
