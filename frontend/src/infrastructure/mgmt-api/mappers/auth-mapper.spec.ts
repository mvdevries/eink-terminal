import { toAuthStatus } from './auth-mapper';

describe('auth-mapper', () => {
  it('given an auth status response when mapped then it matches the domain status', () => {
    const status = toAuthStatus({
      setupRequired: false,
      authenticated: true,
      username: 'admin',
      name: 'admin',
    });

    expect(status).toEqual({ setupRequired: false, authenticated: true, username: 'admin', name: 'admin' });
  });

  it('given a fresh installation when mapped then no username is present', () => {
    const status = toAuthStatus({ setupRequired: true, authenticated: false, username: null, name: null });

    expect(status).toEqual({ setupRequired: true, authenticated: false, username: null, name: null });
  });
});
