import { Injectable, inject, signal } from '@angular/core';
import { ThemeChoice, ThemeProvider } from '../../application/interfaces/theme-provider';
import { DocumentTheme } from './document-theme';
import { DEFAULT_THEME, ThemePreference } from './theme-preference';

@Injectable()
export class BrowserThemeProvider extends ThemeProvider {
  private readonly preference = inject(ThemePreference);
  private readonly documentTheme = inject(DocumentTheme);
  private readonly activeThemeState = signal<ThemeChoice>(DEFAULT_THEME);

  readonly activeTheme = this.activeThemeState.asReadonly();

  use(choice: ThemeChoice): void {
    this.activate(choice);
    this.preference.write(choice);
  }

  restore(): void {
    this.activate(this.preference.read());
  }

  private activate(choice: ThemeChoice): void {
    this.activeThemeState.set(choice);
    this.documentTheme.apply(choice);
  }
}
