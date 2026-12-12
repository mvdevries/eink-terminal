import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { notImplemented } from '../../domain/not-implemented';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { Settings, SettingsChange } from '../../domain/settings/settings';
import { Api } from './generated/api';

@Injectable()
export class MgmtSettingsRepository extends SettingsRepository {
  private readonly api = inject(Api);

  get(): Promise<Result<Settings>> {
    return notImplemented('MgmtSettingsRepository.get', this.api);
  }

  update(change: SettingsChange): Promise<Result<Settings>> {
    return notImplemented('MgmtSettingsRepository.update', this.api, change);
  }
}
