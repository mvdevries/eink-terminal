import { SettingField } from '../../domain/apps/app';
import { JsonValue } from '../../domain/common/values';

export type FormValue = string | boolean;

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
  const value = stored === undefined ? field.default : stored;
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
  return Object.fromEntries(schema.map((field) => [field.key, '']));
}

function isBlank(value: FormValue | undefined): boolean {
  return typeof value === 'string' ? value.trim() === '' : value === undefined;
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
    const missing = field.required && !keysSet.includes(field.key) && isBlank(values[field.key]);
    return missing ? [[field.key, { key: 'apps.validation.required' }] as const] : [];
  });
  return Object.fromEntries(entries);
}

function toJson(field: SettingField, value: FormValue | undefined): JsonValue {
  if (field.type === 'boolean') {
    return value === true;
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

export function typedSecrets(values: FormValues): Readonly<Record<string, string>> {
  const entries = Object.entries(values).flatMap(([key, value]) =>
    typeof value === 'string' && value !== '' ? [[key, value] as const] : [],
  );
  return Object.fromEntries(entries);
}
