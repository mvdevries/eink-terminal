import { MgmtError, MgmtErrorKind } from '../../domain/common/mgmt-error';

const APP_CODE_PREFIX = 'app.';
const UNKNOWN_APP_ERROR_KEY = 'apps.errors.unknown';

const APP_CODE_KEYS: Readonly<Record<string, string>> = {
  'app.not_found': 'apps.errors.notFound',
  'app.in_use': 'apps.errors.appInUse',
  'app.package.empty': 'apps.errors.invalidPackage',
  'app.package.not_zip': 'apps.errors.invalidPackage',
  'app.package.too_large': 'apps.errors.packageTooLarge',
  'app.package.too_many_entries': 'apps.errors.tooManyEntries',
  'app.manifest.missing': 'apps.errors.manifestMissing',
  'app.manifest.unreadable': 'apps.errors.manifestInvalid',
  'app.manifest.field_missing': 'apps.errors.manifestInvalid',
  'app.manifest.field_invalid': 'apps.errors.manifestInvalid',
  'app.file.missing': 'apps.errors.fileMissing',
  'app.file.path_unsafe': 'apps.errors.fileInvalid',
  'app.file.type_not_allowed': 'apps.errors.fileInvalid',
  'app.setting.required': 'apps.errors.invalidSettings',
  'app.setting.out_of_range': 'apps.errors.invalidSettings',
  'app.setting.unknown': 'apps.errors.invalidSettings',
  'app.setting.dictionary_invalid': 'apps.errors.dictionaryInvalid',
  'app.secret.dictionary_invalid': 'apps.errors.dictionaryInvalid',
  'app.secret.unknown': 'apps.errors.invalidSettings',
  'app.data_script.failed': 'apps.errors.dataScriptFailed',
  'app.data_script.timed_out': 'apps.errors.dataScriptFailed',
  'app.data_script.output_too_large': 'apps.errors.dataScriptFailed',
  'app.data_script.no_entry': 'apps.errors.dataScriptFailed',
  'app.data_script.host_not_allowed': 'apps.errors.dataScriptFailed',
  'app.data_script.header_invalid': 'apps.errors.dataScriptFailed',
};

const SCHEDULING_CODE_KEYS: Readonly<Record<string, string>> = {
  'schedule.not_found': 'scheduling.errors.schedule_not_found',
  'schedule.not_loaded': 'scheduling.errors.schedule_not_loaded',
  'schedule.duplicate_assignment': 'scheduling.errors.duplicate_assignment',
  'schedule.overlapping_day_plans': 'scheduling.errors.overlapping_day_plans',
  'block.overlaps_other_day_plan': 'scheduling.errors.block_overlaps_other_day_plan',
  'schedule.unknown_day_plan': 'scheduling.errors.unknown_day_plan',
  'day_plan.not_found': 'scheduling.errors.day_plan_not_found',
  'day_plan.in_use': 'scheduling.errors.day_plan_in_use',
  'day_plan.empty_name': 'scheduling.errors.name_required',
  'block.not_found': 'scheduling.errors.block_not_found',
  'block.overlaps': 'scheduling.errors.block_overlap',
  'block.invalid_time_range': 'scheduling.errors.invalid_time_range',
  'block.invalid_interval': 'scheduling.errors.invalid_interval',
  'slide.not_found': 'scheduling.errors.slide_not_found',
  'slide.invalid_full_layout': 'scheduling.errors.invalid_full_layout',
  'slide.invalid_split_layout': 'scheduling.errors.invalid_split_layout',
  'slide.incomplete_order': 'scheduling.errors.incomplete_order',
  no_device: 'scheduling.errors.no_device',
  view_required: 'scheduling.errors.view_required',
};

const DEVICE_CODE_KEYS: Readonly<Record<string, string>> = {
  'device.not_found': 'devices.errors.notFound',
  'device.already_claimed': 'devices.errors.alreadyClaimed',
  'device.too_many_pending': 'devices.errors.tooManyPending',
  'device.name_required': 'devices.errors.nameRequired',
  'device.name_too_long': 'devices.errors.nameTooLong',
};

const QUICK_CYCLE_CODE_KEYS: Readonly<Record<string, string>> = {
  'quick_cycle.too_many_views': 'devices.quickCycle.errors.tooManyViews',
  'quick_cycle.duplicate_views': 'devices.quickCycle.errors.duplicateViews',
  'quick_cycle.timeout_out_of_range': 'devices.quickCycle.errors.timeoutOutOfRange',
  'quick_cycle.view_not_found': 'devices.quickCycle.errors.viewNotFound',
};

const RENDERING_CODE_KEYS: Readonly<Record<string, string>> = {
  'render.not_found': 'rendering.errors.notFound',
  'render.image_not_found': 'rendering.errors.imageNotFound',
  'render.slide_required': 'rendering.errors.slideRequired',
  'render.system_view_unavailable': 'rendering.errors.systemViewUnavailable',
  'render.invalid_status': 'rendering.errors.invalidStatus',
};

const SETTINGS_CODE_KEYS: Readonly<Record<string, string>> = {
  'system_settings.refresh_min_invalid': 'settings.errors.refreshInvalid',
  'system_settings.refresh_range_invalid': 'settings.errors.refreshInvalid',
  'system_settings.retention_invalid': 'settings.errors.retentionInvalid',
  'system_settings.idle_message_invalid': 'settings.errors.idleMessageInvalid',
  'system_settings.time_zone_invalid': 'settings.errors.timeZoneInvalid',
};

const AUTH_CODE_PREFIX = 'auth.';

const AUTH_CODE_KEYS: Readonly<Record<string, string>> = {
  invalid_credentials: 'auth.errors.currentPasswordIncorrect',
  'password.too_short': 'auth.errors.passwordTooShort',
  'setup.already_completed': 'auth.errors.setupAlreadyCompleted',
  'username.required': 'auth.errors.usernameRequired',
  'api_token.name_required': 'auth.errors.tokenNameRequired',
  'api_token.not_found': 'auth.errors.tokenNotFound',
};

const CODE_KEYS: Readonly<Record<string, string>> = {
  ...APP_CODE_KEYS,
  ...SCHEDULING_CODE_KEYS,
  ...DEVICE_CODE_KEYS,
  ...QUICK_CYCLE_CODE_KEYS,
  ...RENDERING_CODE_KEYS,
  ...SETTINGS_CODE_KEYS,
};

const KIND_KEYS: Readonly<Record<MgmtErrorKind, string>> = {
  invalid: 'errors.invalid',
  unauthorized: 'errors.unauthorized',
  forbidden: 'errors.forbidden',
  notFound: 'errors.notFound',
  conflict: 'errors.conflict',
  notImplemented: 'errors.notImplemented',
  unavailable: 'errors.unavailable',
  unexpected: 'errors.unexpected',
};

export function errorKindMessageKey(kind: MgmtErrorKind): string {
  return KIND_KEYS[kind];
}

function authCodeKey(code: string): string | undefined {
  const withoutPrefix = code.startsWith(AUTH_CODE_PREFIX) ? code.slice(AUTH_CODE_PREFIX.length) : code;
  return AUTH_CODE_KEYS[withoutPrefix];
}

export function errorMessageKey(error: MgmtError): string {
  const mapped = CODE_KEYS[error.code] ?? authCodeKey(error.code);
  if (mapped !== undefined) {
    return mapped;
  }
  return error.code.startsWith(APP_CODE_PREFIX) ? UNKNOWN_APP_ERROR_KEY : errorKindMessageKey(error.kind);
}

export function hasErrorCode(error: MgmtError | undefined, ...codes: readonly string[]): boolean {
  return error !== undefined && codes.includes(error.code);
}
