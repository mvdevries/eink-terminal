import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import {
  provideRouter,
  withComponentInputBinding,
  withInMemoryScrolling,
  withRouterConfig,
} from '@angular/router';
import { routes } from './app.routes';
import { applicationProviders } from './application/providers';
import { browserProviders } from './infrastructure/browser.providers';
import { i18nProviders } from './infrastructure/i18n/i18n.providers';
import { mgmtApiProviders } from './infrastructure/mgmt-api.providers';
import { preferencesProviders } from './infrastructure/preferences/preferences.providers';
import { dialogProviders } from './presentation/dialogs.providers';
import { shellProviders } from './presentation/shell.providers';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(
      routes,
      withComponentInputBinding(),
      withInMemoryScrolling({ scrollPositionRestoration: 'enabled' }),
      withRouterConfig({ canceledNavigationResolution: 'computed' }),
    ),
    ...browserProviders,
    ...mgmtApiProviders,
    ...preferencesProviders,
    ...i18nProviders,
    ...applicationProviders,
    ...shellProviders,
    ...dialogProviders,
  ],
};
