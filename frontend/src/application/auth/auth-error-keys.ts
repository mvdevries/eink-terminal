import { MgmtError } from '../../domain/common/mgmt-error';
import { errorMessageKey } from '../errors/error-message-key';

const AUTH_PREFIX = 'auth.';
const INVALID_CREDENTIALS_CODE = 'invalid_credentials';

function withoutPrefix(code: string): string {
  return code.startsWith(AUTH_PREFIX) ? code.slice(AUTH_PREFIX.length) : code;
}

export function isInvalidCredentials(error: MgmtError): boolean {
  return withoutPrefix(error.code) === INVALID_CREDENTIALS_CODE;
}

export function signInErrorKey(error: MgmtError): string {
  const rejected = error.kind === 'unauthorized' || error.kind === 'invalid' || error.kind === 'forbidden';
  return rejected ? 'auth.errors.invalidCredentials' : errorMessageKey(error);
}
