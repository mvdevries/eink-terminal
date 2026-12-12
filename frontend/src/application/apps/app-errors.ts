import { MgmtError } from '../../domain/common/mgmt-error';

const APP_ERROR_CODES: readonly string[] = [
  'appInUse',
  'invalidPackage',
  'manifestInvalid',
  'fileMissing',
  'invalidSettings',
];

export const INVALID_PACKAGE_ERROR: MgmtError = { kind: 'invalid', code: 'invalidPackage' };

export function appErrorKey(error: MgmtError): string {
  return APP_ERROR_CODES.includes(error.code) ? `apps.errors.${error.code}` : `errors.${error.kind}`;
}

export function isZipFileName(fileName: string): boolean {
  return fileName.toLowerCase().endsWith('.zip');
}
