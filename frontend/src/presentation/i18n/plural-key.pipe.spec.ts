import { PluralKeyPipe, pluralKey } from './plural-key.pipe';

describe('pluralKey', () => {
  it('given a count of one when choosing a key then the singular form is used', () => {
    const key = pluralKey('apps.list.viewCount', 1);

    expect(key).toBe('apps.list.viewCount.one');
  });

  it('given a count of zero when choosing a key then the plural form is used', () => {
    const key = pluralKey('apps.list.viewCount', 0);

    expect(key).toBe('apps.list.viewCount.other');
  });

  it('given a count above one when the pipe chooses a key then the plural form is used', () => {
    const key = new PluralKeyPipe().transform('apps.list.viewCount', 3);

    expect(key).toBe('apps.list.viewCount.other');
  });
});
