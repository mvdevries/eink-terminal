import { TestBed } from '@angular/core/testing';
import { FakeAuthRepository } from '../../../application/auth/fake-auth-repository';
import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { AuthRepository } from '../../../domain/repositories/auth-repository';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { LocalizedText } from '../../i18n/localized-text.service';
import { PasswordSectionComponent } from './password-section.component';

function inputEvent(value: string): Event {
  const input = document.createElement('input');
  input.value = value;
  const event = new Event('input');
  Object.defineProperty(event, 'target', { value: input });
  return event;
}

describe('PasswordSectionComponent', () => {
  let repository: FakeAuthRepository;
  let toasts: ToastsFeature;
  let component: PasswordSectionComponent;

  function fill(current: string, next: string, repeat: string): void {
    component['updateCurrent'](inputEvent(current));
    component['updateNew'](inputEvent(next));
    component['updateRepeat'](inputEvent(repeat));
  }

  beforeEach(() => {
    repository = new FakeAuthRepository();
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        { provide: AuthRepository, useValue: repository },
        { provide: LocalizedText, useValue: { translate: (key: string) => key, locale: () => 'en' } },
      ],
    });
    toasts = TestBed.inject(ToastsFeature);
    component = TestBed.runInInjectionContext(() => new PasswordSectionComponent());
  });

  it('given an empty form when shown then nothing is filled in', () => {
    expect(component['filled']()).toBe(false);
  });

  it('given a typed value when shown then the form counts as filled in', () => {
    component['updateNew'](inputEvent('a'));

    expect(component['filled']()).toBe(true);
  });

  it('given an empty form when submitted then the required and length errors show and nothing is sent', async () => {
    await component['submit'](new Event('submit'));

    expect(component['currentError']()).toBe('auth.errors.currentPasswordRequired');
    expect(component['newError']()).toBe('auth.errors.passwordTooShort');
    expect(repository.passwordChanges).toEqual([]);
  });

  it('given different new passwords when submitted then the mismatch error shows and nothing is sent', async () => {
    fill('generic-current', 'generic-password-1', 'generic-password-2');

    await component['submit'](new Event('submit'));

    expect(component['repeatError']()).toBe('auth.errors.passwordMismatch');
    expect(repository.passwordChanges).toEqual([]);
  });

  it('given valid input when submitted then the change is sent and a success toast shows', async () => {
    fill('generic-current', 'generic-password', 'generic-password');

    await component['submit'](new Event('submit'));

    expect(repository.passwordChanges).toEqual([
      { currentPassword: 'generic-current', newPassword: 'generic-password' },
    ]);
    expect(toasts.toasts().map((toast) => toast.messageKey)).toEqual(['auth.toasts.passwordChanged']);
    expect(component['currentPassword']()).toBe('');
    expect(component['filled']()).toBe(false);
  });

  it('given a wrong current password when submitted then the error shows on that field', async () => {
    repository.failure = { kind: 'invalid', code: 'auth.invalid_credentials' };
    fill('wrong-current', 'generic-password', 'generic-password');

    await component['submit'](new Event('submit'));

    expect(component['currentError']()).toBe('auth.errors.currentPasswordIncorrect');
    expect(toasts.toasts()).toEqual([]);
  });

  it('given an unreachable server when submitted then the general error toast shows', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_0' };
    fill('generic-current', 'generic-password', 'generic-password');

    await component['submit'](new Event('submit'));

    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });
});
