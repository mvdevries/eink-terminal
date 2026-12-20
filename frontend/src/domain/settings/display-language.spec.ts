import { isDisplayLanguage, toDisplayLanguage } from './display-language';

describe('display-language', () => {
  it('given a supported language when checked then it is a display language', () => {
    const results = ['en', 'nl'].map((language) => isDisplayLanguage(language));

    expect(results).toEqual([true, true]);
  });

  it('given an unknown or missing language when converted then english is used', () => {
    const results = ['de', 'NL', null, undefined].map((language) => toDisplayLanguage(language));

    expect(results).toEqual(['en', 'en', 'en', 'en']);
  });

  it('given dutch when converted then dutch is kept', () => {
    const result = toDisplayLanguage('nl');

    expect(result).toBe('nl');
  });
});
