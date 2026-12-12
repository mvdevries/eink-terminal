import { ApiToken, CreatedApiToken } from '../../domain/auth/api-token';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result, failure, success } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { ApiTokenRepository } from '../../domain/repositories/api-token-repository';

export class FakeApiTokenRepository extends ApiTokenRepository {
  tokens: readonly ApiToken[] = [];
  failure: MgmtError | undefined = undefined;
  readonly created: string[] = [];
  readonly revoked: EntityId[] = [];

  list(): Promise<Result<readonly ApiToken[]>> {
    return Promise.resolve(this.failure ? failure(this.failure) : success(this.tokens));
  }

  create(name: string): Promise<Result<CreatedApiToken>> {
    this.created.push(name);
    if (this.failure) {
      return Promise.resolve(failure(this.failure));
    }
    const token: CreatedApiToken = { id: 'token-new', name, keyId: 'key-new', secret: 'secret-value' };
    this.tokens = [
      ...this.tokens,
      { id: token.id, name, keyId: token.keyId, createdAt: '2030-01-01T00:00:00Z', lastUsedAt: null },
    ];
    return Promise.resolve(success(token));
  }

  revoke(id: EntityId): Promise<Result<void>> {
    this.revoked.push(id);
    if (this.failure) {
      return Promise.resolve(failure(this.failure));
    }
    this.tokens = this.tokens.filter((token) => token.id !== id);
    return Promise.resolve(success(undefined));
  }
}
