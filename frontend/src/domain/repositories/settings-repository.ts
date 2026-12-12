import { Result } from '../common/result';
import { Settings, SettingsChange } from '../settings/settings';

export abstract class SettingsRepository {
  abstract get(): Promise<Result<Settings>>;
  abstract update(change: SettingsChange): Promise<Result<Settings>>;
}
