import { Injectable, inject } from '@angular/core';
import { ApiToken, CreatedApiToken } from '../../domain/auth/api-token';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { ApiTokenRepository } from '../../domain/repositories/api-token-repository';
import { Api } from './generated/api';

@Injectable()
export class MgmtApiTokenRepository extends ApiTokenRepository {
  private readonly api = inject(Api);

  list(): Promise<Result<readonly ApiToken[]>> {
    return notImplemented('MgmtApiTokenRepository.list', this.api);
  }

  create(name: string): Promise<Result<CreatedApiToken>> {
    return notImplemented('MgmtApiTokenRepository.create', this.api, name);
  }

  revoke(id: EntityId): Promise<Result<void>> {
    return notImplemented('MgmtApiTokenRepository.revoke', this.api, id);
  }
}
