import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { TestBed } from '@angular/core/testing';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { Router } from '@angular/router';
import { FakeAuthRepository } from '../../../application/auth/fake-auth-repository';
import { AuthRepository } from '../../../domain/repositories/auth-repository';
import { LocalizedText } from '../../i18n/localized-text.service';
import { SetupComponent } from './setup.component';

function inputEvent(value: string): Event {
  const input = document.createElement('input');
  input.value = value;
  const event = new Event('input');
  Object.defineProperty(event, 'target', { value: input });
  return event;
}

describe('SetupComponent', () => {
  let repository: FakeAuthRepository;
  let navigations: string[];
  let component: SetupComponent;

  async function create(): Promise<void> {
    component = TestBed.runInInjectionContext(() => new SetupComponent());
    await Promise.resolve();
    await Promise.resolve();
  }

  function fill(username: string, password: string, repeat: string): void {
    component['updateName'](inputEvent('  Sample Owner  '));
    component['updateUsername'](inputEvent(username));
    component['updatePassword'](inputEvent(password));
    component['updateRepeatPassword'](inputEvent(repeat));
  }

  beforeEach(() => {
    repository = new FakeAuthRepository();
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

  it('given an untouched form when it is shown then no validation errors are displayed', async () => {
    await create();

    expect(component['usernameError']()).toBeUndefined();
    expect(component['passwordError']()).toBeUndefined();
    expect(component['repeatError']()).toBeUndefined();
  });

  it('given an empty form when submitted then the username and password errors show and nothing is sent', async () => {
    await create();

    await component['submit'](new Event('submit'));

    expect(component['usernameError']()).toBe('auth.errors.usernameRequired');
    expect(component['passwordError']()).toBe('auth.errors.passwordTooShort');
    expect(repository.setUpCalls).toEqual([]);
  });

  it('given different passwords when submitted then the mismatch error shows and nothing is sent', async () => {
    await create();
    fill('owner', 'generic-password-1', 'generic-password-2');

    await component['submit'](new Event('submit'));

    expect(component['repeatError']()).toBe('auth.errors.passwordMismatch');
    expect(repository.setUpCalls).toEqual([]);
  });

  it('given no name when submitted then a name error shows and nothing is sent', async () => {
    await create();
    fill('owner', 'generic-password', 'generic-password');
    component['updateName'](inputEvent('   '));

    await component['submit'](new Event('submit'));

    expect(component['nameError']()).toBe('auth.errors.nameRequired');
    expect(repository.setUpCalls).toEqual([]);
  });

  it('given valid input when submitted then the trimmed credentials are sent and the overview opens', async () => {
    await create();
    fill('  owner  ', 'generic-password', 'generic-password');

    await component['submit'](new Event('submit'));

    expect(repository.setUpCalls).toEqual([
      { username: 'owner', password: 'generic-password', name: 'Sample Owner' },
    ]);
    expect(navigations).toEqual(['/overview']);
  });

  it('given a rejected setup when submitted then the server error toast shows and nothing opens', async () => {
    await create();
    repository.failure = { kind: 'conflict', code: 'auth.setup.already_completed' };
    fill('owner', 'generic-password', 'generic-password');

    await component['submit'](new Event('submit'));

    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'auth.errors.setupAlreadyCompleted',
    });
    expect(navigations).toEqual([]);
  });

  it('given an account already exists when opened then the visitor is sent to sign in', async () => {
    repository.status = { setupRequired: false, authenticated: false, username: null, name: null };

    await create();

    expect(navigations).toEqual(['/sign-in']);
  });

  it('given an account already exists and a session when opened then the visitor is sent to the overview', async () => {
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };

    await create();

    expect(navigations).toEqual(['/overview']);
  });

  it('given setup is still required when opened then the visitor stays on the setup screen', async () => {
    await create();

    expect(navigations).toEqual([]);
  });
});
