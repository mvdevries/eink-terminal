export interface Settings {
  readonly refreshMinSeconds: number;
  readonly refreshMaxSeconds: number;
  readonly retentionDays: number;
  readonly idleMessage: string;
  readonly timeZone: string;
  readonly baseUrl: string;
}

export interface SettingsChange {
  readonly refreshMinSeconds: number;
  readonly refreshMaxSeconds: number;
  readonly retentionDays: number;
  readonly idleMessage: string;
  readonly timeZone: string;
}
