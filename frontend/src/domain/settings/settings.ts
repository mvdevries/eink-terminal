import { EntityId } from '../common/values';
import { DisplayLanguage } from './display-language';

export interface Settings {
  readonly refreshMinSeconds: number;
  readonly refreshMaxSeconds: number;
  readonly retentionHours: number;
  readonly timeZone: string;
  readonly sleepScreenViewId: EntityId | null;
  readonly nothingScheduledScreenViewId: EntityId | null;
  readonly baseUrl: string;
  readonly displayLanguage: DisplayLanguage;
}

export interface SettingsChange {
  readonly refreshMinSeconds: number;
  readonly refreshMaxSeconds: number;
  readonly retentionHours: number;
  readonly sleepScreenViewId: EntityId | null;
  readonly nothingScheduledScreenViewId: EntityId | null;
  readonly displayLanguage: DisplayLanguage;
}
