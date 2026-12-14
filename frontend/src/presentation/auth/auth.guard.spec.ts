import { TestBed } from '@angular/core/testing';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { Router, UrlTree } from '@angular/router';
import { AuthRepository } from '../../domain/repositories/auth-repository';
import { AuthStatus } from '../../domain/auth/auth-status';
import { Result, success } from '../../domain/common/result';
import { authGuard } from './auth.guard';
import { FakeAuthRepository } from '../../application/auth/fake-auth-repository';

describe('authGuard', () => {
  let repository: FakeAuthRepository;
  let router: Router;

  beforeEach(() => {
    repository = new FakeAuthRepository();
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthRepository, useValue: repository },
        ...provideTestDoubles(createTestDoubles()),
      ],
    });
    router = TestBed.inject(Router);
  });

  function runGuard(): Promise<boolean | UrlTree> {
    return TestBed.runInInjectionContext(() => (authGuard as () => Promise<boolean | UrlTree>)());
  }

  it('given setup is required when activating a protected route then it redirects to setup', async () => {
    repository.status = { setupRequired: true, authenticated: false, username: null, name: null };

    const outcome = await runGuard();

    expect(router.serializeUrl(outcome as UrlTree)).toBe('/setup');
  });

  it('given nobody is signed in when activating a protected route then it redirects to sign-in', async () => {
    repository.status = { setupRequired: false, authenticated: false, username: null, name: null };

    const outcome = await runGuard();

    expect(router.serializeUrl(outcome as UrlTree)).toBe('/sign-in');
  });

  it('given an authenticated owner when activating a protected route then it allows the route', async () => {
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };

    const outcome = await runGuard();

    expect(outcome).toBe(true);
  });

  it('given the status is still loading when activating then it waits for the status before deciding', async () => {
    let release: (result: Result<AuthStatus>) => void = () => undefined;
    repository.getStatus = () => new Promise((resolve) => (release = resolve));

    let settled = false;
    const pending = runGuard().then((outcome) => {
      settled = true;
      return outcome;
    });
    await Promise.resolve();

    expect(settled).toBe(false);

    release(success({ setupRequired: true, authenticated: false, username: null, name: null }));
    const outcome = await pending;

    expect(router.serializeUrl(outcome as UrlTree)).toBe('/setup');
  });

  it('given the owner is already known as authenticated when activating then it does not reload the status', async () => {
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };
    await runGuard();
    repository.status = { setupRequired: true, authenticated: false, username: null, name: null };

    const outcome = await runGuard();

    expect(outcome).toBe(true);
  });

  it('given the status cannot be loaded when activating then it lets the route render its own error', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_0' };

    const outcome = await runGuard();

    expect(outcome).toBe(true);
  });
});
