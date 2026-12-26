import { DEFAULT_THEME, THEME_STORAGE_KEY, readStoredTheme, writeStoredTheme } from './theme-preference';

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

describe('readStoredTheme', () => {
  it('given no stored value when read then the theme follows the system', () => {
    const theme = readStoredTheme(new MemoryStorage() as unknown as Storage);

    expect(theme).toBe('system');
  });

  it('given a stored dark theme when read then it returns dark', () => {
    const storage = new MemoryStorage();
    storage.setItem(THEME_STORAGE_KEY, 'dark');

    const theme = readStoredTheme(storage as unknown as Storage);

    expect(theme).toBe('dark');
  });

  it('given an unknown stored value when read then the default theme is used', () => {
    const storage = new MemoryStorage();
    storage.setItem(THEME_STORAGE_KEY, 'sepia');

    const theme = readStoredTheme(storage as unknown as Storage);

    expect(theme).toBe(DEFAULT_THEME);
  });

  it('given no storage at all when read then the default theme is used', () => {
    const theme = readStoredTheme(undefined);

    expect(theme).toBe(DEFAULT_THEME);
  });

  it('given blocked storage when read then the default theme is used', () => {
    const theme = readStoredTheme(new BrokenStorage() as unknown as Storage);

    expect(theme).toBe(DEFAULT_THEME);
  });
});

describe('writeStoredTheme', () => {
  it('given available storage when a theme is written then it is stored under the theme key', () => {
    const storage = new MemoryStorage();

    const written = writeStoredTheme(storage as unknown as Storage, 'dark');

    expect(written).toBe(true);
    expect(storage.getItem(THEME_STORAGE_KEY)).toBe('dark');
  });

  it('given no storage when a theme is written then nothing is reported as stored', () => {
    const written = writeStoredTheme(undefined, 'dark');

    expect(written).toBe(false);
  });

  it('given blocked storage when a theme is written then the write is reported as failed', () => {
    const written = writeStoredTheme(new BrokenStorage() as unknown as Storage, 'dark');

    expect(written).toBe(false);
  });
});
