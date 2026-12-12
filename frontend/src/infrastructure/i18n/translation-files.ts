import { Translation } from '@jsverse/transloco';

export const TRANSLATION_NAMESPACES: readonly string[] = [
  'common',
  'shell',
  'errors',
  'auth',
  'devices',
  'scheduling',
  'apps',
  'rendering',
  'settings',
];

export interface NamespaceContent {
  readonly namespace: string;
  readonly content: Translation;
}

export function translationFileAddress(language: string, namespace: string): string {
  return `i18n/${language}/${namespace}.json`;
}

export function languagesFileAddress(): string {
  return 'i18n/languages.json';
}

export function nestNamespaces(files: readonly NamespaceContent[]): Translation {
  return Object.fromEntries(files.map((file) => [file.namespace, file.content]));
}
