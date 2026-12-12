import { Injectable, inject } from '@angular/core';
import { App, AppPackage, AppSecrets, AppSummary } from '../../domain/apps/app';
import { Result } from '../../domain/common/result';
import { EntityId, JsonValue } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { AppRepository } from '../../domain/repositories/app-repository';
import { Api } from './generated/api';

@Injectable()
export class MgmtAppRepository extends AppRepository {
  private readonly api = inject(Api);

  list(): Promise<Result<readonly AppSummary[]>> {
    return notImplemented('MgmtAppRepository.list', this.api);
  }

  get(id: EntityId): Promise<Result<App>> {
    return notImplemented('MgmtAppRepository.get', this.api, id);
  }

  upload(appPackage: AppPackage): Promise<Result<App>> {
    return notImplemented('MgmtAppRepository.upload', this.api, appPackage);
  }

  remove(id: EntityId): Promise<Result<void>> {
    return notImplemented('MgmtAppRepository.remove', this.api, id);
  }

  updateSettings(id: EntityId, settings: JsonValue): Promise<Result<App>> {
    return notImplemented('MgmtAppRepository.updateSettings', this.api, id, settings);
  }

  updateSecrets(id: EntityId, secrets: AppSecrets): Promise<Result<void>> {
    return notImplemented('MgmtAppRepository.updateSecrets', this.api, id, secrets);
  }
}
