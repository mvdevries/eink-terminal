import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';
import { ThemeChoice, isThemeChoice } from '../../application/interfaces/theme-provider';

export const THEME_STORAGE_KEY = 'eink-terminal.theme';

export const DEFAULT_THEME: ThemeChoice = 'system';

export function readStoredTheme(storage: Storage | undefined): ThemeChoice {
  try {
    const stored = storage?.getItem(THEME_STORAGE_KEY);
    return isThemeChoice(stored) ? stored : DEFAULT_THEME;
  } catch {
    return DEFAULT_THEME;
  }
}

export function writeStoredTheme(storage: Storage | undefined, choice: ThemeChoice): boolean {
  try {
    storage?.setItem(THEME_STORAGE_KEY, choice);
    return storage !== undefined;
  } catch {
    return false;
  }
}

@Injectable({ providedIn: 'root' })
export class ThemePreference {
  private readonly document = inject(DOCUMENT);

  read(): ThemeChoice {
    return readStoredTheme(this.storage());
  }

  write(choice: ThemeChoice): boolean {
    return writeStoredTheme(this.storage(), choice);
  }

  private storage(): Storage | undefined {
    try {
      return this.document.defaultView?.localStorage;
    } catch {
      return undefined;
    }
  }
}
