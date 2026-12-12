import { TRANSLATION_NAMESPACES, nestNamespaces, translationFileAddress } from './translation-files';
import { parseLanguageOptions } from './language-options';

describe('translationFileAddress', () => {
  it('given a language and a namespace when addressed then it points at that namespace file', () => {
    const address = translationFileAddress('nl', 'shell');

    expect(address).toBe('i18n/nl/shell.json');
  });
});

describe('nestNamespaces', () => {
  it('given loaded namespace files when nested then each file sits under its namespace name', () => {
    const nested = nestNamespaces([
      { namespace: 'common', content: { appName: 'EInk terminal' } },
      { namespace: 'errors', content: { invalid: 'That input is not valid' } },
    ]);

    expect(nested).toEqual({
      common: { appName: 'EInk terminal' },
      errors: { invalid: 'That input is not valid' },
    });
  });

  it('given the shared namespaces when listed then common, shell and errors are loaded first', () => {
    expect(TRANSLATION_NAMESPACES.slice(0, 3)).toEqual(['common', 'shell', 'errors']);
  });
});

describe('parseLanguageOptions', () => {
  it('given a valid language list when parsed then every language is kept', () => {
    const options = parseLanguageOptions([
      { code: 'en', name: 'English', direction: 'ltr' },
      { code: 'nl', name: 'Nederlands', direction: 'ltr' },
    ]);

    expect(options.map((option) => option.code)).toEqual(['en', 'nl']);
  });

  it('given a language without a name when parsed then it is dropped', () => {
    const options = parseLanguageOptions([
      { code: 'en', name: 'English', direction: 'ltr' },
      { code: 'nl', direction: 'ltr' },
    ]);

    expect(options.map((option) => option.code)).toEqual(['en']);
  });

  it('given an unknown direction when parsed then it defaults to left-to-right', () => {
    const options = parseLanguageOptions([{ code: 'en', name: 'English', direction: 'sideways' }]);

    expect(options[0]?.direction).toBe('ltr');
  });

  it('given a value that is not a list when parsed then no languages are returned', () => {
    expect(parseLanguageOptions({ code: 'en' })).toEqual([]);
  });
});
