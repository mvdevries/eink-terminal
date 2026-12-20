export const DISPLAY_LANGUAGES = ['en', 'nl'] as const;

export type DisplayLanguage = (typeof DISPLAY_LANGUAGES)[number];

export const DEFAULT_DISPLAY_LANGUAGE: DisplayLanguage = 'en';

export function isDisplayLanguage(value: string): value is DisplayLanguage {
  return (DISPLAY_LANGUAGES as readonly string[]).includes(value);
}

export function toDisplayLanguage(value: string | null | undefined): DisplayLanguage {
  return value !== null && value !== undefined && isDisplayLanguage(value) ? value : DEFAULT_DISPLAY_LANGUAGE;
}
