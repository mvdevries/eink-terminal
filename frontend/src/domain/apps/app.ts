import { EntityId, JsonValue, Timestamp } from '../common/values';

export type AppStatus = 'ok' | 'broken';

export type Template = 'full' | 'half';

export type AppSourceType = 'zip';

export interface View {
  readonly id: EntityId;
  readonly key: string;
  readonly name: string;
  readonly template: Template;
  readonly hasPreview?: boolean;
}

export interface SettingField {
  readonly key: string;
  readonly label: string;
  readonly type: string;
  readonly required: boolean;
  readonly default: JsonValue | null;
  readonly options: readonly string[] | null;
  readonly min: number | null;
  readonly max: number | null;
}

export interface AppSource {
  readonly type: AppSourceType;
  readonly originalFileName: string;
  readonly importedAt: Timestamp;
}

export interface UsedIn {
  readonly dayPlanId: EntityId;
  readonly dayPlanName: string;
  readonly blockId: EntityId;
  readonly slideId: EntityId;
  readonly viewKey: string;
}

export interface AppSummary {
  readonly id: EntityId;
  readonly slug: string;
  readonly name: string;
  readonly version: string;
  readonly status: AppStatus;
  readonly lastError: string | null;
  readonly viewCount: number;
  readonly usedInCount: number;
  readonly templates: readonly Template[];
}

export interface App {
  readonly id: EntityId;
  readonly slug: string;
  readonly name: string;
  readonly version: string;
  readonly status: AppStatus;
  readonly lastError: string | null;
  readonly views: readonly View[];
  readonly files: readonly string[];
  readonly settingsSchema: readonly SettingField[];
  readonly secretsSchema: readonly SettingField[];
  readonly settings: JsonValue | null;
  readonly secretKeysSet: readonly string[];
  readonly source: AppSource;
  readonly usedIn: readonly UsedIn[];
  readonly dataTtlSeconds: number | null;
}

export interface AppPackage {
  readonly fileName: string;
  readonly content: Blob;
}

export type AppSecrets = Readonly<Record<string, string>>;
