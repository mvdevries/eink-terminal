import { EntityId, Timestamp } from '../common/values';

export type PairingStatus = 'pending' | 'claimed';

export interface Device {
  readonly id: EntityId;
  readonly macAddress: string;
  readonly name: string | null;
  readonly model: string;
  readonly friendlyId: string;
  readonly pairingStatus: PairingStatus;
  readonly batteryPercent: number | null;
  readonly wifiRssi: number | null;
  readonly firmwareVersion: string | null;
  readonly refreshRateSeconds: number | null;
  readonly lastSeenAt: Timestamp | null;
  readonly sleepUntil: Timestamp | null;
  readonly scheduleId: EntityId | null;
}

export interface DeviceLog {
  readonly id: EntityId;
  readonly timestamp: Timestamp;
  readonly level: string;
  readonly message: string;
}

export type CurrentDisplayKind = 'content' | 'pending' | 'sleeping' | 'nothingScheduled' | 'error';

export interface CurrentDisplay {
  readonly renderId: EntityId | null;
  readonly filename: string | null;
  readonly renderedAt: Timestamp | null;
  readonly refreshRateSeconds: number;
  readonly kind: CurrentDisplayKind;
  readonly sleepUntil: Timestamp | null;
}
