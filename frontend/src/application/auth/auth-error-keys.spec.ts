import { isInvalidCredentials, signInErrorKey } from './auth-error-keys';

describe('isInvalidCredentials', () => {
  it('given the invalid credentials code when checked then it matches', () => {
    const matches = isInvalidCredentials({ kind: 'invalid', code: 'auth.invalid_credentials' });

    expect(matches).toBe(true);
  });

  it('given another code when checked then it does not match', () => {
    const matches = isInvalidCredentials({ kind: 'invalid', code: 'auth.password.too_short' });

    expect(matches).toBe(false);
  });
});

describe('signInErrorKey', () => {
  it('given an unauthorized error when mapped then the neutral credentials key is returned', () => {
    const key = signInErrorKey({ kind: 'unauthorized', code: 'unknown_user' });

    expect(key).toBe('auth.errors.invalidCredentials');
  });

  it('given a wrong password and an unknown user when mapped then both give the same key', () => {
    const wrongPassword = signInErrorKey({ kind: 'unauthorized', code: 'wrong_password' });
    const unknownUser = signInErrorKey({ kind: 'invalid', code: 'unknown_user' });

    expect(wrongPassword).toBe(unknownUser);
  });

  it('given the server is unreachable when mapped then the unavailable key is returned', () => {
    const key = signInErrorKey({ kind: 'unavailable', code: 'http_0' });

    expect(key).toBe('errors.unavailable');
  });
});
