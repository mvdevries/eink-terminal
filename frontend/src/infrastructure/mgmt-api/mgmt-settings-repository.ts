import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { Settings, SettingsChange } from '../../domain/settings/settings';
import { Api } from './generated/api';
import { getSettings } from './generated/fn/settings/get-settings';
import { updateSettings } from './generated/fn/settings/update-settings';
import { toSettings, toUpdateSettingsRequest } from './mappers/settings-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtSettingsRepository extends SettingsRepository {
  private readonly api = inject(Api);

  get(): Promise<Result<Settings>> {
    return toResult(async () => toSettings(await this.api.invoke(getSettings)));
  }

  update(change: SettingsChange): Promise<Result<Settings>> {
    return toResult(async () =>
      toSettings(await this.api.invoke(updateSettings, { body: toUpdateSettingsRequest(change) })),
    );
  }
}
