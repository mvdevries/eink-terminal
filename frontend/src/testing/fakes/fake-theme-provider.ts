import { signal } from '@angular/core';
import { ThemeChoice, ThemeProvider } from '../../application/interfaces/theme-provider';

export class FakeThemeProvider extends ThemeProvider {
  private readonly activeThemeState = signal<ThemeChoice>('system');

  readonly activeTheme = this.activeThemeState.asReadonly();

  use(choice: ThemeChoice): void {
    this.activeThemeState.set(choice);
  }
}
