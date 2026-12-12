export type EntityId = string;

export type Timestamp = string;

export type TimeOfDay = string;

export type JsonValue =
  string | number | boolean | null | readonly JsonValue[] | { readonly [key: string]: JsonValue };
