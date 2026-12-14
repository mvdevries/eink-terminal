import { EntityId } from '../../domain/common/values';
import { Settings, SettingsChange } from '../../domain/settings/settings';
import { RETENTION_MAX_HOURS, RETENTION_MIN_HOURS } from '../../domain/settings/settings-rules';

export type ScreenMode = 'default' | 'app';

export interface ScreenDraft {
  readonly mode: ScreenMode;
  readonly appId: string;
  readonly viewId: string;
}

export interface SettingsDraft {
  readonly refreshMinSeconds: string;
  readonly refreshMaxSeconds: string;
  readonly retentionHours: string;
  readonly timeZone: string;
  readonly sleepScreen: ScreenDraft;
  readonly nothingScheduledScreen: ScreenDraft;
}

export type SettingsField = keyof SettingsDraft;

export type SettingsTextField = Exclude<SettingsField, 'sleepScreen' | 'nothingScheduledScreen'>;

export type ScreenField = Extract<SettingsField, 'sleepScreen' | 'nothingScheduledScreen'>;

export type SettingsErrorCode =
  | 'refreshMinRange'
  | 'refreshMaxRange'
  | 'refreshOrder'
  | 'retentionRange'
  | 'timeZoneRequired'
  | 'screenViewRequired';

export type SettingsErrors = Readonly<Partial<Record<SettingsField, SettingsErrorCode>>>;

export const SETTINGS_LIMITS = {
  refreshMinSeconds: 10,
  refreshMaxSeconds: 3600,
  retentionMinHours: RETENTION_MIN_HOURS,
  retentionMaxHours: RETENTION_MAX_HOURS,
} as const;

export const DEFAULT_SCREEN: ScreenDraft = { mode: 'default', appId: '', viewId: '' };

export function parseWholeNumber(text: string): number | undefined {
  const trimmed = text.trim();
  if (!/^\d+$/.test(trimmed)) {
    return undefined;
  }
  return Number(trimmed);
}

function isWithin(value: number | undefined, minimum: number, maximum: number): value is number {
  return value !== undefined && value >= minimum && value <= maximum;
}

function isIncompleteScreen(screen: ScreenDraft): boolean {
  return screen.mode === 'app' && screen.viewId === '';
}

export function validateSettingsDraft(draft: SettingsDraft): SettingsErrors {
  const minimum = parseWholeNumber(draft.refreshMinSeconds);
  const maximum = parseWholeNumber(draft.refreshMaxSeconds);
  const errors: Partial<Record<SettingsField, SettingsErrorCode>> = {};
  const { refreshMinSeconds, refreshMaxSeconds, retentionMinHours, retentionMaxHours } = SETTINGS_LIMITS;

  if (!isWithin(minimum, refreshMinSeconds, refreshMaxSeconds)) {
    errors.refreshMinSeconds = 'refreshMinRange';
  }
  if (!isWithin(maximum, refreshMinSeconds, refreshMaxSeconds)) {
    errors.refreshMaxSeconds = 'refreshMaxRange';
  } else if (minimum !== undefined && minimum > maximum) {
    errors.refreshMaxSeconds = 'refreshOrder';
  }
  if (!isWithin(parseWholeNumber(draft.retentionHours), retentionMinHours, retentionMaxHours)) {
    errors.retentionHours = 'retentionRange';
  }
  if (draft.timeZone.trim().length === 0) {
    errors.timeZone = 'timeZoneRequired';
  }
  if (isIncompleteScreen(draft.sleepScreen)) {
    errors.sleepScreen = 'screenViewRequired';
  }
  if (isIncompleteScreen(draft.nothingScheduledScreen)) {
    errors.nothingScheduledScreen = 'screenViewRequired';
  }
  return errors;
}

export function hasErrors(errors: SettingsErrors): boolean {
  return Object.keys(errors).length > 0;
}

function toScreenDraft(viewId: EntityId | null): ScreenDraft {
  return viewId === null ? DEFAULT_SCREEN : { mode: 'app', appId: '', viewId };
}

function toViewId(screen: ScreenDraft): EntityId | null {
  return screen.mode === 'app' && screen.viewId !== '' ? screen.viewId : null;
}

export function toDraft(settings: Omit<Settings, 'baseUrl'>): SettingsDraft {
  return {
    refreshMinSeconds: String(settings.refreshMinSeconds),
    refreshMaxSeconds: String(settings.refreshMaxSeconds),
    retentionHours: String(settings.retentionHours),
    timeZone: settings.timeZone,
    sleepScreen: toScreenDraft(settings.sleepScreenViewId),
    nothingScheduledScreen: toScreenDraft(settings.nothingScheduledScreenViewId),
  };
}

export function toChange(draft: SettingsDraft): SettingsChange {
  return {
    refreshMinSeconds: parseWholeNumber(draft.refreshMinSeconds) ?? 0,
    refreshMaxSeconds: parseWholeNumber(draft.refreshMaxSeconds) ?? 0,
    retentionHours: parseWholeNumber(draft.retentionHours) ?? 0,
    timeZone: draft.timeZone,
    sleepScreenViewId: toViewId(draft.sleepScreen),
    nothingScheduledScreenViewId: toViewId(draft.nothingScheduledScreen),
  };
}

export function hasChanges(draft: SettingsDraft, settings: Omit<Settings, 'baseUrl'>): boolean {
  const stored = toDraft(settings);
  const current = toChange(stored);
  const proposed = toChange(draft);
  return (
    current.refreshMinSeconds !== proposed.refreshMinSeconds ||
    current.refreshMaxSeconds !== proposed.refreshMaxSeconds ||
    current.retentionHours !== proposed.retentionHours ||
    current.timeZone !== proposed.timeZone ||
    current.sleepScreenViewId !== proposed.sleepScreenViewId ||
    current.nothingScheduledScreenViewId !== proposed.nothingScheduledScreenViewId ||
    stored.sleepScreen.mode !== draft.sleepScreen.mode ||
    stored.nothingScheduledScreen.mode !== draft.nothingScheduledScreen.mode
  );
}
