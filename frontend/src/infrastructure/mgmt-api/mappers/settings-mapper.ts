import { Settings, SettingsChange } from '../../../domain/settings/settings';
import { SettingsResponse } from '../generated/models/settings-response';
import { UpdateSettingsRequest } from '../generated/models/update-settings-request';

export function toSettings(response: SettingsResponse): Settings {
  return {
    refreshMinSeconds: response.refreshMinSeconds,
    refreshMaxSeconds: response.refreshMaxSeconds,
    retentionDays: response.retentionDays,
    idleMessage: response.idleMessage,
    timeZone: response.timeZone,
    baseUrl: response.baseUrl,
  };
}

export function toUpdateSettingsRequest(change: SettingsChange): UpdateSettingsRequest {
  return {
    refreshMinSeconds: change.refreshMinSeconds,
    refreshMaxSeconds: change.refreshMaxSeconds,
    retentionDays: change.retentionDays,
    idleMessage: change.idleMessage,
    timeZone: change.timeZone,
  };
}
