import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { LanguageOption } from '../../application/interfaces/language-provider';
import { parseLanguageOptions } from './language-options';
import { languagesFileAddress } from './translation-files';

@Injectable({ providedIn: 'root' })
export class LanguageCatalog {
  private readonly http = inject(HttpClient);
  private pending: Promise<readonly LanguageOption[]> | undefined;

  load(): Promise<readonly LanguageOption[]> {
    this.pending ??= this.fetch();
    return this.pending;
  }

  private async fetch(): Promise<readonly LanguageOption[]> {
    try {
      return parseLanguageOptions(await firstValueFrom(this.http.get<unknown>(languagesFileAddress())));
    } catch (error) {
      this.pending = undefined;
      throw error;
    }
  }
}
