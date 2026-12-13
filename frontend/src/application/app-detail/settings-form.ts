import { SettingField } from '../../domain/apps/app';
import { JsonValue } from '../../domain/common/values';

export interface DictionaryEntry {
  readonly name: string;
  readonly value: string;
}

export type DictionaryEntries = readonly DictionaryEntry[];

export type FormValue = string | boolean | DictionaryEntries;

const DICTIONARY_TYPE = 'dictionary';

export function isDictionaryField(field: SettingField): boolean {
  return field.type === DICTIONARY_TYPE;
}

export function isDictionaryValue(value: FormValue | undefined): value is DictionaryEntries {
  return Array.isArray(value);
}

function entriesOf(value: JsonValue | undefined): DictionaryEntries {
  if (!isRecord(value ?? null)) {
    return [];
  }
  return Object.entries(value as Readonly<Record<string, JsonValue>>).map(([name, entry]) => ({
    name,
    value: typeof entry === 'string' ? entry : '',
  }));
}

function objectOf(entries: DictionaryEntries): Readonly<Record<string, string>> {
  return Object.fromEntries(entries.map((entry) => [entry.name.trim(), entry.value]));
}

export type FormValues = Readonly<Record<string, FormValue>>;

export interface FieldError {
  readonly key: string;
  readonly parameters?: Readonly<Record<string, number>>;
}

export type FieldErrors = Readonly<Record<string, FieldError>>;

function isRecord(value: JsonValue | null): value is Readonly<Record<string, JsonValue>> {
  return typeof value === 'object' && value !== null && !Array.isArray(value);
}

function initialValue(field: SettingField, stored: JsonValue | undefined): FormValue {
  const value = stored ?? field.default;
  if (isDictionaryField(field)) {
    return entriesOf(value ?? undefined);
  }
  if (field.type === 'boolean') {
    return value === true;
  }
  if (value === null) {
    return '';
  }
  if (field.type === 'json') {
    return JSON.stringify(value, null, 2);
  }
  if (typeof value === 'string') {
    return value;
  }
  return typeof value === 'object' ? JSON.stringify(value) : String(value);
}

export function initialSettingValues(
  schema: readonly SettingField[],
  settings: JsonValue | null,
): FormValues {
  const stored = isRecord(settings) ? settings : {};
  return Object.fromEntries(schema.map((field) => [field.key, initialValue(field, stored[field.key])]));
}

export function emptySecretValues(schema: readonly SettingField[]): FormValues {
  return Object.fromEntries(schema.map((field) => [field.key, isDictionaryField(field) ? [] : '']));
}

function parsedSecret(text: string | undefined): JsonValue | undefined {
  if (text === undefined) {
    return undefined;
  }
  try {
    return JSON.parse(text) as JsonValue;
  } catch {
    return undefined;
  }
}

export function initialSecretValues(
  schema: readonly SettingField[],
  secrets: Readonly<Record<string, string>>,
): FormValues {
  return Object.fromEntries(
    schema.map((field) => [
      field.key,
      isDictionaryField(field) ? entriesOf(parsedSecret(secrets[field.key])) : (secrets[field.key] ?? ''),
    ]),
  );
}

function isBlank(value: FormValue | undefined): boolean {
  if (isDictionaryValue(value)) {
    return value.length === 0;
  }
  return typeof value === 'string' ? value.trim() === '' : value === undefined;
}

function validateDictionary(entries: DictionaryEntries): FieldError | undefined {
  if (entries.some((entry) => entry.name.trim() === '' || entry.value.trim() === '')) {
    return { key: 'apps.validation.dictionaryIncomplete' };
  }
  const names = entries.map((entry) => entry.name.trim());
  return new Set(names).size === names.length ? undefined : { key: 'apps.validation.dictionaryDuplicate' };
}

function validateNumber(field: SettingField, text: string): FieldError | undefined {
  const number = Number(text);
  if (!Number.isFinite(number)) {
    return { key: 'apps.validation.number' };
  }
  if (field.min !== null && number < field.min) {
    return { key: 'apps.validation.min', parameters: { min: field.min } };
  }
  if (field.max !== null && number > field.max) {
    return { key: 'apps.validation.max', parameters: { max: field.max } };
  }
  return undefined;
}

function validateJson(text: string): FieldError | undefined {
  try {
    JSON.parse(text);
    return undefined;
  } catch {
    return { key: 'apps.validation.json' };
  }
}

function validateSelect(field: SettingField, text: string): FieldError | undefined {
  const options = field.options ?? [];
  return options.includes(text) ? undefined : { key: 'apps.validation.select' };
}

function validateTyped(field: SettingField, text: string): FieldError | undefined {
  switch (field.type) {
    case 'number':
      return validateNumber(field, text);
    case 'json':
      return validateJson(text);
    case 'select':
      return validateSelect(field, text);
    default:
      return undefined;
  }
}

function validateField(field: SettingField, value: FormValue | undefined): FieldError | undefined {
  if (typeof value === 'boolean') {
    return undefined;
  }
  if (isBlank(value)) {
    return field.required ? { key: 'apps.validation.required' } : undefined;
  }
  if (isDictionaryValue(value)) {
    return validateDictionary(value);
  }
  return validateTyped(field, value ?? '');
}

export function validateSettings(schema: readonly SettingField[], values: FormValues): FieldErrors {
  const entries = schema.flatMap((field) => {
    const error = validateField(field, values[field.key]);
    return error === undefined ? [] : [[field.key, error] as const];
  });
  return Object.fromEntries(entries);
}

export function validateSecrets(
  schema: readonly SettingField[],
  values: FormValues,
  keysSet: readonly string[],
): FieldErrors {
  const entries = schema.flatMap((field) => {
    const value = values[field.key];
    const missing = field.required && !keysSet.includes(field.key) && isBlank(value);
    if (missing) {
      return [[field.key, { key: 'apps.validation.required' }] as const];
    }
    const invalid = isDictionaryValue(value) ? validateDictionary(value) : undefined;
    return invalid === undefined ? [] : [[field.key, invalid] as const];
  });
  return Object.fromEntries(entries);
}

function toJson(field: SettingField, value: FormValue | undefined): JsonValue {
  if (field.type === 'boolean') {
    return value === true;
  }
  if (isDictionaryValue(value)) {
    return value.length === 0 ? null : objectOf(value);
  }
  const text = typeof value === 'string' ? value : '';
  if (text.trim() === '') {
    return null;
  }
  if (field.type === 'number') {
    return Number(text);
  }
  if (field.type === 'json') {
    return JSON.parse(text) as JsonValue;
  }
  return text;
}

export function toSettings(schema: readonly SettingField[], values: FormValues): JsonValue {
  return Object.fromEntries(schema.map((field) => [field.key, toJson(field, values[field.key])]));
}

function secretText(value: FormValue | undefined): string {
  if (isDictionaryValue(value)) {
    return value.length === 0 ? '' : JSON.stringify(objectOf(value));
  }
  return typeof value === 'string' ? value : '';
}

export function typedSecrets(
  schema: readonly SettingField[],
  values: FormValues,
): Readonly<Record<string, string>> {
  return Object.fromEntries(schema.map((field) => [field.key, secretText(values[field.key])]));
}

export function changedSecrets(
  schema: readonly SettingField[],
  values: FormValues,
  saved: FormValues,
): Readonly<Record<string, string>> {
  const current = typedSecrets(schema, values);
  const before = typedSecrets(schema, saved);
  return Object.fromEntries(Object.entries(current).filter(([key, value]) => value !== before[key]));
}
