import { AUTOMATIC_LANGUAGE } from './language-resolution';
import { LANGUAGE_STORAGE_KEY, readStoredLanguage, writeStoredLanguage } from './language-preference';

class MemoryStorage {
  private readonly values = new Map<string, string>();

  getItem(key: string): string | null {
    return this.values.get(key) ?? null;
  }

  setItem(key: string, value: string): void {
    this.values.set(key, value);
  }
}

class BrokenStorage {
  getItem(): string | null {
    throw new Error('storage is blocked');
  }

  setItem(): void {
    throw new Error('storage is blocked');
  }
}

describe('readStoredLanguage', () => {
  it('given no stored value when read then the language is automatic', () => {
    const storage = new MemoryStorage();

    const preference = readStoredLanguage(storage as unknown as Storage);

    expect(preference).toBe(AUTOMATIC_LANGUAGE);
  });

  it('given a stored Dutch value when read then it returns nl', () => {
    const storage = new MemoryStorage();
    storage.setItem(LANGUAGE_STORAGE_KEY, 'nl');

    const preference = readStoredLanguage(storage as unknown as Storage);

    expect(preference).toBe('nl');
  });

  it('given no storage at all when read then the language is automatic', () => {
    const preference = readStoredLanguage(undefined);

    expect(preference).toBe(AUTOMATIC_LANGUAGE);
  });

  it('given blocked storage when read then the language is automatic', () => {
    const preference = readStoredLanguage(new BrokenStorage() as unknown as Storage);

    expect(preference).toBe(AUTOMATIC_LANGUAGE);
  });
});

describe('writeStoredLanguage', () => {
  it('given available storage when a language is written then it is stored under the language key', () => {
    const storage = new MemoryStorage();

    const written = writeStoredLanguage(storage as unknown as Storage, 'nl');

    expect(written).toBe(true);
    expect(storage.getItem(LANGUAGE_STORAGE_KEY)).toBe('nl');
  });

  it('given no storage when a language is written then nothing is reported as stored', () => {
    const written = writeStoredLanguage(undefined, 'nl');

    expect(written).toBe(false);
  });

  it('given blocked storage when a language is written then the write is reported as failed', () => {
    const written = writeStoredLanguage(new BrokenStorage() as unknown as Storage, 'nl');

    expect(written).toBe(false);
  });
});
