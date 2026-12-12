import { LanguageOption, TextDirection } from '../../application/interfaces/language-provider';

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

function toDirection(value: unknown): TextDirection {
  return value === 'rtl' ? 'rtl' : 'ltr';
}

function toLanguageOption(entry: unknown): LanguageOption | undefined {
  if (!isRecord(entry)) {
    return undefined;
  }
  const { code, name, direction } = entry;
  if (typeof code !== 'string' || typeof name !== 'string' || code === '' || name === '') {
    return undefined;
  }
  return { code, name, direction: toDirection(direction) };
}

export function parseLanguageOptions(raw: unknown): readonly LanguageOption[] {
  if (!Array.isArray(raw)) {
    return [];
  }
  return raw
    .map((entry: unknown) => toLanguageOption(entry))
    .filter((option): option is LanguageOption => option !== undefined);
}
