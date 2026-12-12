import { MgmtError } from '../../domain/common/mgmt-error';

const CODE_KEYS: Readonly<Record<string, string>> = {
  invalid_credentials: 'auth.errors.invalidCredentials',
  current_password_incorrect: 'auth.errors.currentPasswordIncorrect',
  password_too_short: 'auth.errors.passwordTooShort',
  setup_already_completed: 'auth.errors.setupAlreadyCompleted',
  token_name_required: 'auth.errors.tokenNameRequired',
};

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
  return CODE_KEYS[error.code] ?? KIND_KEYS[error.kind];
}

export function signInErrorKey(error: MgmtError): string {
  const rejected = error.kind === 'unauthorized' || error.kind === 'invalid' || error.kind === 'forbidden';
  return rejected ? 'auth.errors.invalidCredentials' : authErrorKey(error);
}
