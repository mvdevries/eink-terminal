import { Signal } from '@angular/core';

export type TextDirection = 'ltr' | 'rtl';

export interface LanguageOption {
  readonly code: string;
  readonly name: string;
  readonly direction: TextDirection;
}

export abstract class LanguageProvider {
  abstract readonly activeLanguage: Signal<string>;
  abstract availableLanguages(): Promise<readonly LanguageOption[]>;
  abstract preferredBrowserLanguages(): readonly string[];
  abstract use(code: string): Promise<boolean>;
}
