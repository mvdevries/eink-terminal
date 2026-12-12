import { Injectable, inject } from '@angular/core';
import { LanguageOption, LanguageProvider } from '../../application/interfaces/language-provider';

@Injectable({ providedIn: 'root' })
export class LanguageSelection {
  private readonly languageProvider = inject(LanguageProvider);

  readonly activeLanguage = this.languageProvider.activeLanguage;

  availableLanguages(): Promise<readonly LanguageOption[]> {
    return this.languageProvider.availableLanguages();
  }

  choose(code: string): Promise<boolean> {
    return this.languageProvider.use(code);
  }
}
