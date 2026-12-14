import { TestBed } from '@angular/core/testing';
import { FakeApiTokenRepository } from '../../../application/api-tokens/fake-api-token-repository';
import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { ApiTokenRepository } from '../../../domain/repositories/api-token-repository';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { LocalizedText } from '../../i18n/localized-text.service';
import { ApiTokensSectionComponent } from './api-tokens-section.component';

function inputEvent(value: string): Event {
  const input = document.createElement('input');
  input.value = value;
  const event = new Event('input');
  Object.defineProperty(event, 'target', { value: input });
  return event;
}

describe('ApiTokensSectionComponent', () => {
  let repository: FakeApiTokenRepository;
  let toasts: ToastsFeature;
  let component: ApiTokensSectionComponent;

  beforeEach(async () => {
    repository = new FakeApiTokenRepository();
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        { provide: ApiTokenRepository, useValue: repository },
        { provide: LocalizedText, useValue: { translate: (key: string) => key, locale: () => 'en' } },
      ],
    });
    toasts = TestBed.inject(ToastsFeature);
    component = TestBed.runInInjectionContext(() => new ApiTokensSectionComponent());
    await Promise.resolve();
    await Promise.resolve();
  });

  it('given the section is opened when loaded then the token list is shown', () => {
    expect(component['loadedTokens']()).toEqual([]);
  });

  it('given an empty name when created then the name error shows and nothing is sent', async () => {
    await component['create'](new Event('submit'));

    expect(component['nameError']()).toBe('auth.errors.tokenNameRequired');
    expect(repository.created).toEqual([]);
  });

  it('given a name when created then the secret shows once and a toast confirms it', async () => {
    component['updateName'](inputEvent(' Client '));

    await component['create'](new Event('submit'));

    expect(repository.created).toEqual(['Client']);
    expect(component['createdToken']()?.secret).toBe('secret-value');
    expect(toasts.toasts().map((toast) => toast.messageKey)).toEqual(['auth.toasts.tokenCreated']);
    expect(component['name']()).toBe('');
  });

  it('given a shown secret when acknowledged then the secret is gone', async () => {
    component['updateName'](inputEvent('Client'));
    await component['create'](new Event('submit'));

    component['acknowledgeSecret']();

    expect(component['createdToken']()).toBeUndefined();
  });

  it('given a token that was never used when formatted then the never-used text is returned', () => {
    expect(component['formatLastUsed'](null)).toBe('auth.apiTokens.neverUsed');
  });

  it('given a token when revoked then it leaves the list and a toast confirms it', async () => {
    component['updateName'](inputEvent('Client'));
    await component['create'](new Event('submit'));

    await component['revoke']('token-new');

    expect(component['loadedTokens']()).toEqual([]);
    expect(toasts.toasts().map((toast) => toast.messageKey)).toContain('auth.toasts.tokenRevoked');
  });

  it('given a failing create when created then the server error toast shows', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_0' };
    component['updateName'](inputEvent('Client'));

    await component['create'](new Event('submit'));

    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });
});
