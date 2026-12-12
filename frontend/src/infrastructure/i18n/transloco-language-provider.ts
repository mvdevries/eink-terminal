import { Injectable, inject } from '@angular/core';
import { TranslocoService } from '@jsverse/transloco';
import { firstValueFrom } from 'rxjs';
import { LanguageOption, LanguageProvider } from '../../application/interfaces/language-provider';
import { DocumentLanguage } from './document-language';
import { LanguageCatalog } from './language-catalog';
import { LanguagePreference } from './language-preference';

@Injectable()
export class TranslocoLanguageProvider extends LanguageProvider {
  private readonly transloco = inject(TranslocoService);
  private readonly catalog = inject(LanguageCatalog);
  private readonly documentLanguage = inject(DocumentLanguage);
  private readonly preference = inject(LanguagePreference);

  readonly activeLanguage = this.transloco.activeLang;

  availableLanguages(): Promise<readonly LanguageOption[]> {
    return this.catalog.load();
  }

  preferredBrowserLanguages(): readonly string[] {
    return this.documentLanguage.browserLanguages();
  }

  async use(code: string): Promise<boolean> {
    const activated = await this.restore(code);
    if (activated) {
      this.preference.write(code);
    }
    return activated;
  }

  async restore(code: string): Promise<boolean> {
    const language = await this.findLanguage(code);
    if (language === undefined || !(await this.loadTranslations(code))) {
      return false;
    }
    this.transloco.setActiveLang(code);
    this.documentLanguage.apply(language);
    return true;
  }

  private async findLanguage(code: string): Promise<LanguageOption | undefined> {
    const languages = await this.catalog.load();
    return languages.find((language) => language.code === code);
  }

  private async loadTranslations(code: string): Promise<boolean> {
    try {
      await firstValueFrom(this.transloco.load(code));
      return true;
    } catch {
      return false;
    }
  }
}
