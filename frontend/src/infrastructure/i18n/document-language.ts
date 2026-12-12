import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';
import { LanguageOption } from '../../application/interfaces/language-provider';

@Injectable({ providedIn: 'root' })
export class DocumentLanguage {
  private readonly document = inject(DOCUMENT);

  apply(language: LanguageOption): void {
    const root = this.document.documentElement;
    root.setAttribute('lang', language.code);
    root.setAttribute('dir', language.direction);
  }

  browserLanguages(): readonly string[] {
    return this.document.defaultView?.navigator.languages ?? [];
  }

  showStartupFailure(message: string): void {
    this.document.body.textContent = message;
  }
}
