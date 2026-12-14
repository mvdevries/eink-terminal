import { Settings, SettingsChange } from '../../../domain/settings/settings';
import { SettingsResponse } from '../generated/models/settings-response';
import { UpdateSettingsRequest } from '../generated/models/update-settings-request';

export function toSettings(response: SettingsResponse): Settings {
  return {
    refreshMinSeconds: response.refreshMinSeconds,
    refreshMaxSeconds: response.refreshMaxSeconds,
    retentionHours: response.retentionHours,
    timeZone: response.timeZone,
    sleepScreenViewId: response.sleepScreenViewId,
    nothingScheduledScreenViewId: response.nothingScheduledScreenViewId,
    baseUrl: response.baseUrl,
  };
}

export function toUpdateSettingsRequest(change: SettingsChange): UpdateSettingsRequest {
  return {
    refreshMinSeconds: change.refreshMinSeconds,
    refreshMaxSeconds: change.refreshMaxSeconds,
    retentionHours: change.retentionHours,
    timeZone: change.timeZone,
    sleepScreenViewId: change.sleepScreenViewId,
    nothingScheduledScreenViewId: change.nothingScheduledScreenViewId,
  };
}
