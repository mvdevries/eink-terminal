import { TestBed } from '@angular/core/testing';
import { TestDoubles, createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { LanguageSelection } from './language-selection';

describe('LanguageSelection', () => {
  let doubles: TestDoubles;
  let selection: LanguageSelection;

  beforeEach(() => {
    doubles = createTestDoubles();
    TestBed.configureTestingModule({ providers: provideTestDoubles(doubles) });
    selection = TestBed.inject(LanguageSelection);
  });

  it('given the English fallback when a known language is chosen then it becomes active', async () => {
    const activated = await selection.choose('nl');

    expect(activated).toBe(true);
    expect(selection.activeLanguage()).toBe('nl');
  });

  it('given the English fallback when an unknown language is chosen then it stays active', async () => {
    const activated = await selection.choose('de');

    expect(activated).toBe(false);
    expect(selection.activeLanguage()).toBe('en');
  });

  it('given the provider when languages are requested then they are the provider languages', async () => {
    const languages = await selection.availableLanguages();

    expect(languages).toEqual(doubles.languageProvider.languages);
  });
});
