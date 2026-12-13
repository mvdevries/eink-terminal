import { MgmtError } from '../../domain/common/mgmt-error';

const CODE_KEYS: Readonly<Record<string, string>> = {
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
  'app.secret.unknown': 'apps.errors.invalidSettings',
  'app.data_script.failed': 'apps.errors.dataScriptFailed',
  'app.data_script.timed_out': 'apps.errors.dataScriptFailed',
  'app.data_script.output_too_large': 'apps.errors.dataScriptFailed',
  'app.data_script.no_entry': 'apps.errors.dataScriptFailed',
  'app.data_script.host_not_allowed': 'apps.errors.dataScriptFailed',
};

export const NOT_ZIP_ERROR: MgmtError = { kind: 'invalid', code: 'app.package.not_zip' };

export const EMPTY_PACKAGE_ERROR: MgmtError = { kind: 'invalid', code: 'app.package.empty' };

export function appErrorKey(error: MgmtError): string {
  const mapped = CODE_KEYS[error.code];

  if (mapped !== undefined) {
    return mapped;
  }

  return error.code.startsWith('app.') ? 'apps.errors.unknown' : `errors.${error.kind}`;
}

export function isZipFileName(fileName: string): boolean {
  return fileName.toLowerCase().endsWith('.zip');
}
