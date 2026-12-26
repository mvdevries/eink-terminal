import { Injectable, inject } from '@angular/core';
import { THEME_CHOICES, ThemeProvider, isThemeChoice } from '../../application/interfaces/theme-provider';

@Injectable({ providedIn: 'root' })
export class ThemeSelection {
  private readonly themeProvider = inject(ThemeProvider);

  readonly choices = THEME_CHOICES;
  readonly activeTheme = this.themeProvider.activeTheme;

  choose(value: string): boolean {
    if (!isThemeChoice(value)) {
      return false;
    }
    this.themeProvider.use(value);
    return true;
  }
}
