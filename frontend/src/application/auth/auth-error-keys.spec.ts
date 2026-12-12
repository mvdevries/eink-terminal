import { authErrorKey, signInErrorKey } from './auth-error-keys';

describe('authErrorKey', () => {
  it('given a known error code when mapped then the code specific key is returned', () => {
    const key = authErrorKey({ kind: 'invalid', code: 'current_password_incorrect' });

    expect(key).toBe('auth.errors.currentPasswordIncorrect');
  });

  it('given an unknown error code when mapped then the key of the error kind is returned', () => {
    const key = authErrorKey({ kind: 'unavailable', code: 'http_503' });

    expect(key).toBe('errors.unavailable');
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
