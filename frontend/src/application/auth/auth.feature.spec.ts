import { TestBed } from '@angular/core/testing';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { AuthRepository } from '../../domain/repositories/auth-repository';
import { ToastsFeature } from '../toasts/toasts.feature';
import { AuthFeature } from './auth.feature';
import { FakeAuthRepository } from './fake-auth-repository';

describe('AuthFeature', () => {
  let repository: FakeAuthRepository;
  let feature: AuthFeature;

  beforeEach(() => {
    repository = new FakeAuthRepository();
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthRepository, useValue: repository },
        ...provideTestDoubles(createTestDoubles()),
      ],
    });
    feature = TestBed.inject(AuthFeature);
  });

  it('given a fresh feature when the status is loaded then it exposes the server status', async () => {
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };

    await feature.loadStatus();

    expect(feature.status()).toEqual({ status: 'loaded', value: repository.status });
  });

  it('given the server is unreachable when the status is loaded then it fails with the error', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_0' };

    await feature.loadStatus();

    expect(feature.status()).toEqual({ status: 'failed', error: repository.failure });
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });

  it('given valid credentials when setting up then the owner is authenticated', async () => {
    const created = await feature.setUp({
      username: 'owner',
      password: 'generic-password',
      name: 'Sample Owner',
    });

    expect(created).toBe(true);
    expect(feature.status()).toEqual({
      status: 'loaded',
      value: { setupRequired: false, authenticated: true, username: 'owner', name: 'Sample Owner' },
    });
    expect(feature.busy()).toBe(false);
  });

  it('given a rejected setup when setting up then an error toast shows and nobody is authenticated', async () => {
    repository.failure = { kind: 'conflict', code: 'auth.setup.already_completed' };

    const created = await feature.setUp({
      username: 'owner',
      password: 'generic-password',
      name: 'Sample Owner',
    });

    expect(created).toBe(false);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'auth.errors.setupAlreadyCompleted',
    });
    expect(feature.status().status).toBe('idle');
  });

  it('given wrong credentials when signing in then the neutral error toast shows', async () => {
    repository.failure = { kind: 'unauthorized', code: 'auth.invalid_credentials' };

    const signedIn = await feature.signIn({ username: 'owner', password: 'wrong' });

    expect(signedIn).toBe(false);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'auth.errors.invalidCredentials',
    });
  });

  it('given a previous wrong current password when changing again then the field error is cleared first', async () => {
    repository.failure = { kind: 'invalid', code: 'auth.invalid_credentials' };
    await feature.changePassword({ currentPassword: 'old', newPassword: 'new-generic-password' });
    repository.failure = undefined;

    const changed = await feature.changePassword({
      currentPassword: 'old',
      newPassword: 'new-generic-password',
    });

    expect(changed).toBe(true);
    expect(feature.error()).toBeUndefined();
  });

  it('given an authenticated owner when signing out then the status is unauthenticated', async () => {
    await feature.signIn({ username: 'owner', password: 'generic-password' });

    await feature.signOut();

    expect(feature.status()).toEqual({
      status: 'loaded',
      value: { setupRequired: false, authenticated: false, username: null, name: null },
    });
  });

  it('given a wrong current password when changing then the error is kept for the field', async () => {
    repository.failure = { kind: 'invalid', code: 'auth.invalid_credentials' };

    const changed = await feature.changePassword({
      currentPassword: 'old',
      newPassword: 'new-generic-password',
    });

    expect(changed).toBe(false);
    expect(feature.error()).toEqual(repository.failure);
    expect(TestBed.inject(ToastsFeature).toasts()).toEqual([]);
  });

  it('given an unreachable server when changing the password then an error toast shows', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_0' };

    const changed = await feature.changePassword({
      currentPassword: 'old',
      newPassword: 'new-generic-password',
    });

    expect(changed).toBe(false);
    expect(feature.error()).toBeUndefined();
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });

  it('given a password change when it succeeds then the change is sent as given', async () => {
    const changed = await feature.changePassword({
      currentPassword: 'old',
      newPassword: 'new-generic-password',
    });

    expect(changed).toBe(true);
    expect(repository.passwordChanges).toEqual([
      { currentPassword: 'old', newPassword: 'new-generic-password' },
    ]);
  });

  it('given a signed-in owner when renaming then the status carries the new name', async () => {
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };

    const renamed = await feature.rename('Sample Owner');

    expect(renamed).toBe(true);
    expect(feature.status()).toEqual({
      status: 'loaded',
      value: { setupRequired: false, authenticated: true, username: 'owner', name: 'Sample Owner' },
    });
  });
});
