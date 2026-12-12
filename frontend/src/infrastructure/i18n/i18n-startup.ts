import { Injectable, inject } from '@angular/core';
import { TranslocoService } from '@jsverse/transloco';
import { firstValueFrom } from 'rxjs';
import { LanguageProvider } from '../../application/interfaces/language-provider';
import { DocumentLanguage } from './document-language';
import { AUTOMATIC_LANGUAGE, FALLBACK_LANGUAGE, resolveLanguage } from './language-resolution';

export const STARTUP_FAILURE_MESSAGE =
  'EInk terminal could not load its translations. Reload the page to try again.';

@Injectable({ providedIn: 'root' })
export class I18nStartup {
  private readonly transloco = inject(TranslocoService);
  private readonly languageProvider = inject(LanguageProvider);
  private readonly documentLanguage = inject(DocumentLanguage);

  async start(): Promise<void> {
    try {
      await this.loadFallbackLanguage();
      await this.activateChosenLanguage();
    } catch (error) {
      this.documentLanguage.showStartupFailure(STARTUP_FAILURE_MESSAGE);
      throw error;
    }
  }

  private async loadFallbackLanguage(): Promise<void> {
    await firstValueFrom(this.transloco.load(FALLBACK_LANGUAGE));
  }

  private async activateChosenLanguage(): Promise<void> {
    const available = await this.languageProvider.availableLanguages();
    const chosen = resolveLanguage(
      AUTOMATIC_LANGUAGE,
      this.languageProvider.preferredBrowserLanguages(),
      available,
    );
    const activated = await this.languageProvider.use(chosen);
    if (!activated && !(await this.languageProvider.use(FALLBACK_LANGUAGE))) {
      throw new Error('The fallback language could not be activated');
    }
  }
}
