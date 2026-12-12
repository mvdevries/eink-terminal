import { LanguageOption } from '../../application/interfaces/language-provider';

export const FALLBACK_LANGUAGE = 'en';

export const SUPPORTED_LANGUAGE_CODES: readonly string[] = [FALLBACK_LANGUAGE, 'nl'];

export const AUTOMATIC_LANGUAGE = 'auto';

function sameCode(left: string, right: string): boolean {
  return left.toLowerCase() === right.toLowerCase();
}

function baseCode(code: string): string {
  return code.split('-')[0] ?? code;
}

function findExact(code: string, available: readonly LanguageOption[]): LanguageOption | undefined {
  return available.find((option) => sameCode(option.code, code));
}

function findByBase(code: string, available: readonly LanguageOption[]): LanguageOption | undefined {
  return available.find((option) => sameCode(baseCode(option.code), baseCode(code)));
}

function matchBrowserLanguage(
  browserLanguages: readonly string[],
  available: readonly LanguageOption[],
): string | undefined {
  for (const browserLanguage of browserLanguages) {
    const match = findExact(browserLanguage, available) ?? findByBase(browserLanguage, available);
    if (match !== undefined) {
      return match.code;
    }
  }
  return undefined;
}

export function resolveLanguage(
  preference: string,
  browserLanguages: readonly string[],
  available: readonly LanguageOption[],
): string {
  if (preference === AUTOMATIC_LANGUAGE) {
    return matchBrowserLanguage(browserLanguages, available) ?? FALLBACK_LANGUAGE;
  }
  return findExact(preference, available)?.code ?? FALLBACK_LANGUAGE;
}
