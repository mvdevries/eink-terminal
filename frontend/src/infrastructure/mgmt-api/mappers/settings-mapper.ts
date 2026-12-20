import { toDisplayLanguage } from '../../../domain/settings/display-language';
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
    displayLanguage: toDisplayLanguage(response.displayLanguage),
  };
}

export function toUpdateSettingsRequest(change: SettingsChange): UpdateSettingsRequest {
  return {
    refreshMinSeconds: change.refreshMinSeconds,
    refreshMaxSeconds: change.refreshMaxSeconds,
    retentionHours: change.retentionHours,
    sleepScreenViewId: change.sleepScreenViewId,
    nothingScheduledScreenViewId: change.nothingScheduledScreenViewId,
    displayLanguage: change.displayLanguage,
  };
}
