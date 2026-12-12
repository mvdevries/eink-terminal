import { LanguageOption } from '../../application/interfaces/language-provider';
import { AUTOMATIC_LANGUAGE, FALLBACK_LANGUAGE, resolveLanguage } from './language-resolution';

const available: readonly LanguageOption[] = [
  { code: 'en', name: 'English', direction: 'ltr' },
  { code: 'nl', name: 'Nederlands', direction: 'ltr' },
];

describe('resolveLanguage', () => {
  it('given an automatic preference and a Dutch browser when resolved then it picks nl', () => {
    const chosen = resolveLanguage(AUTOMATIC_LANGUAGE, ['nl-NL'], available);

    expect(chosen).toBe('nl');
  });

  it('given an automatic preference and a regional browser code when resolved then it matches the base language', () => {
    const chosen = resolveLanguage(AUTOMATIC_LANGUAGE, ['nl-BE', 'en-US'], available);

    expect(chosen).toBe('nl');
  });

  it('given an automatic preference and an unsupported browser when resolved then it falls back to English', () => {
    const chosen = resolveLanguage(AUTOMATIC_LANGUAGE, ['de-DE'], available);

    expect(chosen).toBe(FALLBACK_LANGUAGE);
  });

  it('given an automatic preference and no browser languages when resolved then it falls back to English', () => {
    const chosen = resolveLanguage(AUTOMATIC_LANGUAGE, [], available);

    expect(chosen).toBe(FALLBACK_LANGUAGE);
  });

  it('given a stored Dutch preference and an English browser when resolved then the preference wins', () => {
    const chosen = resolveLanguage('nl', ['en-US'], available);

    expect(chosen).toBe('nl');
  });

  it('given a stored preference in other casing when resolved then it matches the available language', () => {
    const chosen = resolveLanguage('NL', ['en-US'], available);

    expect(chosen).toBe('nl');
  });

  it('given a stored preference that is no longer available when resolved then the browser language is used', () => {
    const chosen = resolveLanguage('de', ['nl-NL'], available);

    expect(chosen).toBe('nl');
  });

  it('given a stored preference that is no longer available and an unsupported browser when resolved then it falls back to English', () => {
    const chosen = resolveLanguage('de', ['fr-FR'], available);

    expect(chosen).toBe(FALLBACK_LANGUAGE);
  });
});
