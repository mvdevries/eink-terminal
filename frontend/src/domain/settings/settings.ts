import { EntityId } from '../common/values';

export interface Settings {
  readonly refreshMinSeconds: number;
  readonly refreshMaxSeconds: number;
  readonly retentionHours: number;
  readonly timeZone: string;
  readonly sleepScreenViewId: EntityId | null;
  readonly nothingScheduledScreenViewId: EntityId | null;
  readonly baseUrl: string;
}

export interface SettingsChange {
  readonly refreshMinSeconds: number;
  readonly refreshMaxSeconds: number;
  readonly retentionHours: number;
  readonly timeZone: string;
  readonly sleepScreenViewId: EntityId | null;
  readonly nothingScheduledScreenViewId: EntityId | null;
}
