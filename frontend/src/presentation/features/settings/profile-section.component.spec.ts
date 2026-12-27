import { TestBed } from '@angular/core/testing';
import { AuthFeature } from '../../../application/auth/auth.feature';
import { FakeAuthRepository } from '../../../application/auth/fake-auth-repository';
import { AuthRepository } from '../../../domain/repositories/auth-repository';
import { TestDoubles, createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { LocalizedText } from '../../i18n/localized-text.service';
import { ProfileSectionComponent } from './profile-section.component';

function selectEvent(value: string): Event {
  const select = document.createElement('select');
  const option = document.createElement('option');
  option.value = value;
  select.append(option);
  select.value = value;
  const event = new Event('change');
  Object.defineProperty(event, 'target', { value: select });
  return event;
}

function inputEvent(value: string): Event {
  const input = document.createElement('input');
  input.value = value;
  const event = new Event('input');
  Object.defineProperty(event, 'target', { value: input });
  return event;
}

describe('ProfileSectionComponent', () => {
  let repository: FakeAuthRepository;
  let doubles: TestDoubles;
  let component: ProfileSectionComponent;

  beforeEach(async () => {
    repository = new FakeAuthRepository();
    doubles = createTestDoubles();
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(doubles),
        { provide: AuthRepository, useValue: repository },
        { provide: LocalizedText, useValue: { translate: (key: string) => key, locale: () => 'en' } },
      ],
    });
    await TestBed.inject(AuthFeature).loadStatus();
    component = TestBed.runInInjectionContext(() => new ProfileSectionComponent());
    TestBed.tick();
  });

  it('given a signed-in owner when shown then the stored name is filled in and nothing can be saved yet', () => {
    expect(component['name']()).toBe('owner');
    expect(component['changed']()).toBe(false);
  });

  it('given a new name when saving then it is sent trimmed', async () => {
    component['updateName'](inputEvent('  Sample Owner  '));

    await component['submit'](new Event('submit'));

    expect(repository.renames).toEqual(['Sample Owner']);
  });

  it('given an empty name when saving then it is refused with an error and nothing is sent', async () => {
    component['updateName'](inputEvent('   '));

    await component['submit'](new Event('submit'));

    expect(repository.renames).toEqual([]);
    expect(component['nameError']()).toBe('auth.errors.nameRequired');
  });

  it('given the available languages when shown then English and Dutch can be chosen', async () => {
    await Promise.resolve();

    expect(component['languages']().map((language) => language.code)).toEqual(['en', 'nl']);
  });

  it('given Dutch when chosen then the interface switches to Dutch', async () => {
    component['chooseLanguage'](selectEvent('nl'));
    await Promise.resolve();

    expect(doubles.languageProvider.activeLanguage()).toBe('nl');
  });

  it('given the system theme when shown then system, light and dark can be chosen', () => {
    expect(component['themes']).toEqual(['system', 'light', 'dark']);
    expect(component['activeTheme']()).toBe('system');
  });

  it('given dark when chosen then the dark theme is applied straight away', () => {
    component['chooseTheme'](selectEvent('dark'));

    expect(doubles.themeProvider.activeTheme()).toBe('dark');
  });
});
