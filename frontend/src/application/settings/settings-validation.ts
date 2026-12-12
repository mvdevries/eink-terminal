export interface SettingsDraft {
  readonly refreshMinSeconds: string;
  readonly refreshMaxSeconds: string;
  readonly retentionDays: string;
  readonly idleMessage: string;
  readonly timeZone: string;
}

export type SettingsField = keyof SettingsDraft;

export type SettingsErrorCode =
  | 'refreshMinRange'
  | 'refreshMaxRange'
  | 'refreshOrder'
  | 'retentionRange'
  | 'idleMessageRequired'
  | 'idleMessageLength'
  | 'timeZoneRequired';

export type SettingsErrors = Readonly<Partial<Record<SettingsField, SettingsErrorCode>>>;

export const SETTINGS_LIMITS = {
  refreshMinSeconds: 10,
  refreshMaxSeconds: 3600,
  retentionMinDays: 1,
  retentionMaxDays: 365,
  idleMessageMaxLength: 200,
} as const;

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

export function validateSettingsDraft(draft: SettingsDraft): SettingsErrors {
  const minimum = parseWholeNumber(draft.refreshMinSeconds);
  const maximum = parseWholeNumber(draft.refreshMaxSeconds);
  const errors: { -readonly [Field in SettingsField]?: SettingsErrorCode } = {};
  const { refreshMinSeconds, refreshMaxSeconds, retentionMinDays, retentionMaxDays, idleMessageMaxLength } =
    SETTINGS_LIMITS;

  if (!isWithin(minimum, refreshMinSeconds, refreshMaxSeconds)) {
    errors.refreshMinSeconds = 'refreshMinRange';
  }
  if (!isWithin(maximum, refreshMinSeconds, refreshMaxSeconds)) {
    errors.refreshMaxSeconds = 'refreshMaxRange';
  } else if (minimum !== undefined && minimum > maximum) {
    errors.refreshMaxSeconds = 'refreshOrder';
  }
  if (!isWithin(parseWholeNumber(draft.retentionDays), retentionMinDays, retentionMaxDays)) {
    errors.retentionDays = 'retentionRange';
  }
  if (draft.idleMessage.trim().length === 0) {
    errors.idleMessage = 'idleMessageRequired';
  } else if (draft.idleMessage.length > idleMessageMaxLength) {
    errors.idleMessage = 'idleMessageLength';
  }
  if (draft.timeZone.trim().length === 0) {
    errors.timeZone = 'timeZoneRequired';
  }
  return errors;
}

export function hasErrors(errors: SettingsErrors): boolean {
  return Object.keys(errors).length > 0;
}

export function toDraft(settings: {
  readonly refreshMinSeconds: number;
  readonly refreshMaxSeconds: number;
  readonly retentionDays: number;
  readonly idleMessage: string;
  readonly timeZone: string;
}): SettingsDraft {
  return {
    refreshMinSeconds: String(settings.refreshMinSeconds),
    refreshMaxSeconds: String(settings.refreshMaxSeconds),
    retentionDays: String(settings.retentionDays),
    idleMessage: settings.idleMessage,
    timeZone: settings.timeZone,
  };
}
