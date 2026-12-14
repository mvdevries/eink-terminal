import { TestBed } from '@angular/core/testing';
import { AuthFeature } from '../../../application/auth/auth.feature';
import { FakeAuthRepository } from '../../../application/auth/fake-auth-repository';
import { AuthRepository } from '../../../domain/repositories/auth-repository';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { LocalizedText } from '../../i18n/localized-text.service';
import { ProfileSectionComponent } from './profile-section.component';

function inputEvent(value: string): Event {
  const input = document.createElement('input');
  input.value = value;
  const event = new Event('input');
  Object.defineProperty(event, 'target', { value: input });
  return event;
}

describe('ProfileSectionComponent', () => {
  let repository: FakeAuthRepository;
  let component: ProfileSectionComponent;

  beforeEach(async () => {
    repository = new FakeAuthRepository();
    repository.status = { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' };
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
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
});
