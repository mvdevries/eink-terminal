import { MgmtError } from '../../domain/common/mgmt-error';

const AUTH_PREFIX = 'auth.';

const CODE_KEYS: Readonly<Record<string, string>> = {
  invalid_credentials: 'auth.errors.currentPasswordIncorrect',
  'password.too_short': 'auth.errors.passwordTooShort',
  'setup.already_completed': 'auth.errors.setupAlreadyCompleted',
  'username.required': 'auth.errors.usernameRequired',
  'api_token.name_required': 'auth.errors.tokenNameRequired',
};

function withoutPrefix(code: string): string {
  return code.startsWith(AUTH_PREFIX) ? code.slice(AUTH_PREFIX.length) : code;
}

export function isInvalidCredentials(error: MgmtError): boolean {
  return withoutPrefix(error.code) === 'invalid_credentials';
}

const KIND_KEYS: Readonly<Record<MgmtError['kind'], string>> = {
  invalid: 'errors.invalid',
  unauthorized: 'errors.unauthorized',
  forbidden: 'errors.forbidden',
  notFound: 'errors.notFound',
  conflict: 'errors.conflict',
  notImplemented: 'errors.notImplemented',
  unavailable: 'errors.unavailable',
  unexpected: 'errors.unexpected',
};

export function authErrorKey(error: MgmtError): string {
  return CODE_KEYS[withoutPrefix(error.code)] ?? KIND_KEYS[error.kind];
}

export function signInErrorKey(error: MgmtError): string {
  const rejected = error.kind === 'unauthorized' || error.kind === 'invalid' || error.kind === 'forbidden';
  return rejected ? 'auth.errors.invalidCredentials' : authErrorKey(error);
}
