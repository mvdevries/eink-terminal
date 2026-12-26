import { Signal } from '@angular/core';

export type ThemeChoice = 'system' | 'light' | 'dark';

export const THEME_CHOICES: readonly ThemeChoice[] = ['system', 'light', 'dark'];

export function isThemeChoice(value: unknown): value is ThemeChoice {
  return THEME_CHOICES.some((choice) => choice === value);
}

export abstract class ThemeProvider {
  abstract readonly activeTheme: Signal<ThemeChoice>;
  abstract use(choice: ThemeChoice): void;
}
