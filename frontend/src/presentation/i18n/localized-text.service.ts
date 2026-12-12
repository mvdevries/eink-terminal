import { Injectable, inject } from '@angular/core';
import { TranslocoService } from '@jsverse/transloco';
import { LanguageProvider } from '../../application/interfaces/language-provider';

export type TextParameters = Readonly<Record<string, string | number>>;

@Injectable({ providedIn: 'root' })
export class LocalizedText {
  private readonly transloco = inject(TranslocoService);
  private readonly languageProvider = inject(LanguageProvider);

  locale(): string {
    return this.languageProvider.activeLanguage();
  }

  translate(key: string, parameters?: TextParameters): string {
    return this.transloco.translate(key, parameters, this.locale());
  }
}
