import { EnvironmentProviders, Provider, inject, provideAppInitializer } from '@angular/core';
import { Clock } from '../application/interfaces/clock';
import { ThemeProvider } from '../application/interfaces/theme-provider';
import { SystemClock } from './browser/system-clock';
import { BrowserThemeProvider } from './theme/browser-theme-provider';

export const browserProviders: (Provider | EnvironmentProviders)[] = [
  { provide: Clock, useClass: SystemClock },
  BrowserThemeProvider,
  { provide: ThemeProvider, useExisting: BrowserThemeProvider },
  provideAppInitializer(() => {
    inject(BrowserThemeProvider).restore();
  }),
];
