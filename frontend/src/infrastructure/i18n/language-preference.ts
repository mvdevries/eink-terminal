import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';
import { AUTOMATIC_LANGUAGE } from './language-resolution';

export const LANGUAGE_STORAGE_KEY = 'eink-terminal.language';

export function readStoredLanguage(storage: Storage | undefined): string {
  try {
    return storage?.getItem(LANGUAGE_STORAGE_KEY) ?? AUTOMATIC_LANGUAGE;
  } catch {
    return AUTOMATIC_LANGUAGE;
  }
}

export function writeStoredLanguage(storage: Storage | undefined, code: string): boolean {
  try {
    storage?.setItem(LANGUAGE_STORAGE_KEY, code);
    return storage !== undefined;
  } catch {
    return false;
  }
}

@Injectable({ providedIn: 'root' })
export class LanguagePreference {
  private readonly document = inject(DOCUMENT);

  read(): string {
    return readStoredLanguage(this.storage());
  }

  write(code: string): boolean {
    return writeStoredLanguage(this.storage(), code);
  }

  private storage(): Storage | undefined {
    try {
      return this.document.defaultView?.localStorage;
    } catch {
      return undefined;
    }
  }
}
