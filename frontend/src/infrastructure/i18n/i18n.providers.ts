import { EnvironmentProviders, Provider, inject, isDevMode, provideAppInitializer } from '@angular/core';
import { TranslocoOptions, provideTransloco, provideTranslocoMissingHandler } from '@jsverse/transloco';
import { LanguageProvider } from '../../application/interfaces/language-provider';
import { I18nStartup } from './i18n-startup';
import { FALLBACK_LANGUAGE, SUPPORTED_LANGUAGE_CODES } from './language-resolution';
import { StrictMissingHandler } from './strict-missing-handler';
import { TranslationFilesLoader } from './translation-files.loader';
import { TranslocoLanguageProvider } from './transloco-language-provider';

export function createTranslocoConfig(production: boolean): TranslocoOptions['config'] {
  return {
    availableLangs: [...SUPPORTED_LANGUAGE_CODES],
    defaultLang: FALLBACK_LANGUAGE,
    fallbackLang: FALLBACK_LANGUAGE,
    reRenderOnLangChange: true,
    prodMode: production,
    missingHandler: { useFallbackTranslation: true, logMissingKey: false, allowEmpty: false },
  };
}

export function createI18nProviders(development: boolean): (Provider | EnvironmentProviders)[] {
  const providers: (Provider | EnvironmentProviders)[] = [
    provideTransloco({ config: createTranslocoConfig(!development), loader: TranslationFilesLoader }),
    TranslocoLanguageProvider,
    { provide: LanguageProvider, useExisting: TranslocoLanguageProvider },
    provideAppInitializer(() => inject(I18nStartup).start()),
  ];
  return development ? [...providers, provideTranslocoMissingHandler(StrictMissingHandler)] : providers;
}

export const i18nProviders: (Provider | EnvironmentProviders)[] = createI18nProviders(isDevMode());
