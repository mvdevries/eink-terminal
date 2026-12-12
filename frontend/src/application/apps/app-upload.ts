import { AppPackage } from '../../domain/apps/app';
import { MgmtError } from '../../domain/common/mgmt-error';
import { INVALID_PACKAGE_ERROR, isZipFileName } from './app-errors';

export function validatePackage(appPackage: AppPackage): MgmtError | undefined {
  if (!isZipFileName(appPackage.fileName) || appPackage.content.size === 0) {
    return INVALID_PACKAGE_ERROR;
  }
  return undefined;
}
