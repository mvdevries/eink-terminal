import { signal } from '@angular/core';
import { LanguageOption, LanguageProvider } from '../../application/interfaces/language-provider';

export class FakeLanguageProvider extends LanguageProvider {
  private readonly activeLanguageState = signal('en');
  languages: readonly LanguageOption[] = [
    { code: 'en', name: 'English', direction: 'ltr' },
    { code: 'nl', name: 'Nederlands', direction: 'ltr' },
  ];
  browserLanguages: readonly string[] = ['en-US'];

  readonly activeLanguage = this.activeLanguageState.asReadonly();

  availableLanguages(): Promise<readonly LanguageOption[]> {
    return Promise.resolve(this.languages);
  }

  preferredBrowserLanguages(): readonly string[] {
    return this.browserLanguages;
  }

  use(code: string): Promise<boolean> {
    const known = this.languages.some((language) => language.code === code);
    if (known) {
      this.activeLanguageState.set(code);
    }
    return Promise.resolve(known);
  }
}
