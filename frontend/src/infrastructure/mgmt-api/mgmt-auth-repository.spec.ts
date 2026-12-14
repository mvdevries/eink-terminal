import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtAuthRepository } from './mgmt-auth-repository';

describe('MgmtAuthRepository', () => {
  let repository: MgmtAuthRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtAuthRepository,
      ],
    });
    repository = TestBed.inject(MgmtAuthRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given a status response when fetched then it is mapped', async () => {
    const pending = repository.getStatus();
    http
      .expectOne('/mgmt/auth/status')
      .flush({ setupRequired: false, authenticated: true, username: 'admin', name: 'admin' });

    const result = await pending;

    expect(result).toEqual({
      ok: true,
      value: { setupRequired: false, authenticated: true, username: 'admin', name: 'admin' },
    });
  });

  it('given credentials when signing in then they are posted to login', async () => {
    const pending = repository.signIn({ username: 'admin', password: 'sample-password' });
    const request = http.expectOne('/mgmt/auth/login');
    request.flush(null);

    const result = await pending;

    expect(request.request.body).toEqual({ username: 'admin', password: 'sample-password' });
    expect(result.ok).toBe(true);
  });

  it('given wrong credentials when signing in then an unauthorized failure is returned', async () => {
    const pending = repository.signIn({ username: 'admin', password: 'wrong' });
    http
      .expectOne('/mgmt/auth/login')
      .flush({ title: 'auth.invalid_credentials' }, { status: 401, statusText: 'Unauthorized' });

    const result = await pending;

    expect(result).toEqual({ ok: false, error: { kind: 'unauthorized', code: 'auth.invalid_credentials' } });
  });

  it('given credentials when setting up then they are posted to setup', async () => {
    const pending = repository.setUp({
      username: 'admin',
      password: 'sample-password',
      name: 'Sample Owner',
    });
    const request = http.expectOne('/mgmt/auth/setup');
    request.flush(null);

    await pending;

    expect(request.request.body).toEqual({
      username: 'admin',
      password: 'sample-password',
      name: 'Sample Owner',
    });
  });

  it('given a session when signing out then logout is posted', async () => {
    const pending = repository.signOut();
    const request = http.expectOne('/mgmt/auth/logout');
    request.flush(null);

    const result = await pending;

    expect(request.request.method).toBe('POST');
    expect(result.ok).toBe(true);
  });

  it('given a password change when requested then both passwords are posted', async () => {
    const pending = repository.changePassword({ currentPassword: 'old-sample', newPassword: 'new-sample' });
    const request = http.expectOne('/mgmt/auth/password');
    request.flush(null);

    await pending;

    expect(request.request.body).toEqual({ currentPassword: 'old-sample', newPassword: 'new-sample' });
  });
});
