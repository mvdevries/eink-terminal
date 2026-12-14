import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { App, AppPackage, AppSecrets, AppSummary } from '../../domain/apps/app';
import { Result } from '../../domain/common/result';
import { EntityId, JsonValue } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { Api } from './generated/api';
import { deleteApp } from './generated/fn/apps/delete-app';
import { getApp } from './generated/fn/apps/get-app';
import { getApps } from './generated/fn/apps/get-apps';
import { getAppSecrets } from './generated/fn/apps/get-app-secrets';
import { updateAppSecrets } from './generated/fn/apps/update-app-secrets';
import { updateAppSettings } from './generated/fn/apps/update-app-settings';
import { uploadApp } from './generated/fn/apps/upload-app';
import { toApp, toAppSummary } from './mappers/app-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtAppRepository extends AppRepository {
  private readonly api = inject(Api);
  private readonly http = inject(HttpClient);

  list(): Promise<Result<readonly AppSummary[]>> {
    return toResult(async () => (await this.api.invoke(getApps)).map(toAppSummary));
  }

  get(id: EntityId): Promise<Result<App>> {
    return toResult(async () => toApp(await this.api.invoke(getApp, { id })));
  }

  getViewPreview(appId: EntityId, viewId: EntityId): Promise<Result<Blob>> {
    const path = `/mgmt/apps/${encodeURIComponent(appId)}/views/${encodeURIComponent(viewId)}/preview`;
    return toResult(() =>
      firstValueFrom(this.http.get(`${this.api.rootUrl}${path}`, { responseType: 'blob' })),
    );
  }

  upload(appPackage: AppPackage): Promise<Result<App>> {
    const file = new File([appPackage.content], appPackage.fileName);
    return toResult(async () => toApp(await this.api.invoke(uploadApp, { body: { file } })));
  }

  remove(id: EntityId): Promise<Result<void>> {
    return toResult(() => this.api.invoke(deleteApp, { id }));
  }

  updateSettings(id: EntityId, settings: JsonValue): Promise<Result<App>> {
    return toResult(async () => toApp(await this.api.invoke(updateAppSettings, { id, body: { settings } })));
  }

  getSecrets(id: EntityId): Promise<Result<AppSecrets>> {
    return toResult(async () => ({ ...(await this.api.invoke(getAppSecrets, { id })).secrets }));
  }

  updateSecrets(id: EntityId, secrets: AppSecrets): Promise<Result<void>> {
    return toResult(() => this.api.invoke(updateAppSecrets, { id, body: { secrets: { ...secrets } } }));
  }
}
