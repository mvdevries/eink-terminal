import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { TestBed } from '@angular/core/testing';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { Router } from '@angular/router';
import { FakeAuthRepository } from '../../../application/auth/fake-auth-repository';
import { AuthRepository } from '../../../domain/repositories/auth-repository';
import { LocalizedText } from '../../i18n/localized-text.service';
import { SignInComponent } from './sign-in.component';

function inputEvent(value: string): Event {
  const input = document.createElement('input');
  input.value = value;
  const event = new Event('input');
  Object.defineProperty(event, 'target', { value: input });
  return event;
}

describe('SignInComponent', () => {
  let repository: FakeAuthRepository;
  let navigations: string[];
  let component: SignInComponent;

  async function create(): Promise<void> {
    component = TestBed.runInInjectionContext(() => new SignInComponent());
    await Promise.resolve();
    await Promise.resolve();
  }

  beforeEach(() => {
    repository = new FakeAuthRepository();
    repository.status = { setupRequired: false, authenticated: false, username: null, name: null };
    navigations = [];
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthRepository, useValue: repository },
        ...provideTestDoubles(createTestDoubles()),
        { provide: LocalizedText, useValue: { translate: (key: string) => key, locale: () => 'en' } },
        {
          provide: Router,
          useValue: {
            navigateByUrl: (url: string) => {
              navigations.push(url);
              return Promise.resolve(true);
            },
          },
        },
      ],
    });
  });

  it('given correct credentials when submitted then the overview opens', async () => {
    await create();
    component['updateUsername'](inputEvent(' owner '));
    component['updatePassword'](inputEvent('generic-password'));

    await component['submit'](new Event('submit'));

    expect(repository.signInCalls).toEqual([{ username: 'owner', password: 'generic-password' }]);
    expect(navigations).toEqual(['/overview']);
  });

  it('given an unknown user when submitted then the neutral error toast shows', async () => {
    await create();
    repository.failure = { kind: 'unauthorized', code: 'unknown_user' };

    await component['submit'](new Event('submit'));

    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'auth.errors.invalidCredentials',
    });
    expect(navigations).toEqual([]);
  });

  it('given a wrong password when submitted then the same neutral error toast shows', async () => {
    await create();
    repository.failure = { kind: 'unauthorized', code: 'wrong_password' };

    await component['submit'](new Event('submit'));

    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'auth.errors.invalidCredentials',
    });
  });

  it('given an unreachable server when submitted then the unavailable error toast shows', async () => {
    await create();
    repository.failure = { kind: 'unavailable', code: 'http_0' };

    await component['submit'](new Event('submit'));

    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });

  it('given a session already exists when opened then the visitor is sent to the overview', async () => {
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };

    await create();

    expect(navigations).toEqual(['/overview']);
  });

  it('given setup is still required when opened then the visitor is sent to setup', async () => {
    repository.status = { setupRequired: true, authenticated: false, username: null, name: null };

    await create();

    expect(navigations).toEqual(['/setup']);
  });
});
