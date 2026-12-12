import { AppPackage } from '../../domain/apps/app';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EMPTY_PACKAGE_ERROR, NOT_ZIP_ERROR, isZipFileName } from './app-errors';

export function validatePackage(appPackage: AppPackage): MgmtError | undefined {
  if (!isZipFileName(appPackage.fileName)) {
    return NOT_ZIP_ERROR;
  }
  if (appPackage.content.size === 0) {
    return EMPTY_PACKAGE_ERROR;
  }
  return undefined;
}
