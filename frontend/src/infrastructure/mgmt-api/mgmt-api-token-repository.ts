import { Injectable, inject } from '@angular/core';
import { ApiToken, CreatedApiToken } from '../../domain/auth/api-token';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { ApiTokenRepository } from '../../domain/repositories/api-token-repository';
import { Api } from './generated/api';
import { createApiToken } from './generated/fn/api-tokens/create-api-token';
import { getApiTokens } from './generated/fn/api-tokens/get-api-tokens';
import { revokeApiToken } from './generated/fn/api-tokens/revoke-api-token';
import { toApiToken, toCreatedApiToken } from './mappers/api-token-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtApiTokenRepository extends ApiTokenRepository {
  private readonly api = inject(Api);

  list(): Promise<Result<readonly ApiToken[]>> {
    return toResult(async () => (await this.api.invoke(getApiTokens)).map(toApiToken));
  }

  create(name: string): Promise<Result<CreatedApiToken>> {
    return toResult(async () => toCreatedApiToken(await this.api.invoke(createApiToken, { body: { name } })));
  }

  revoke(id: EntityId): Promise<Result<void>> {
    return toResult(() => this.api.invoke(revokeApiToken, { id }));
  }
}
