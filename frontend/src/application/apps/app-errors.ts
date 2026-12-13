import { MgmtError } from '../../domain/common/mgmt-error';

export const NOT_ZIP_ERROR: MgmtError = { kind: 'invalid', code: 'app.package.not_zip' };

export const EMPTY_PACKAGE_ERROR: MgmtError = { kind: 'invalid', code: 'app.package.empty' };

export function isZipFileName(fileName: string): boolean {
  return fileName.toLowerCase().endsWith('.zip');
}
