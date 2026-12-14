import { CurrentDisplay, CurrentDisplayKind, Device, DeviceLog } from '../../../domain/devices/device';
import { CurrentDisplayResponse } from '../generated/models/current-display-response';
import { DeviceLogResponse } from '../generated/models/device-log-response';
import { DeviceResponse } from '../generated/models/device-response';

export function toDevice(response: DeviceResponse): Device {
  return {
    id: response.id,
    macAddress: response.macAddress,
    name: response.name,
    model: response.model,
    friendlyId: response.friendlyId,
    pairingStatus: response.pairingStatus,
    batteryPercent: response.batteryPercent,
    wifiRssi: response.wifiRssi,
    firmwareVersion: response.firmwareVersion,
    refreshRateSeconds: response.refreshRateSeconds,
    lastSeenAt: response.lastSeenAt,
    sleepUntil: response.sleepUntil,
    scheduleId: response.scheduleId,
  };
}

export function toDeviceLog(response: DeviceLogResponse): DeviceLog {
  return {
    id: response.id,
    timestamp: response.timestamp,
    level: response.level,
    message: response.message,
  };
}

const DISPLAY_KINDS: readonly CurrentDisplayKind[] = [
  'content',
  'pending',
  'sleeping',
  'nothingScheduled',
  'error',
];

function toDisplayKind(response: CurrentDisplayResponse): CurrentDisplayKind {
  const known = DISPLAY_KINDS.find((kind) => kind === response.kind);
  if (known !== undefined) {
    return known;
  }
  return response.renderId === null ? 'nothingScheduled' : 'content';
}

export function toCurrentDisplay(response: CurrentDisplayResponse): CurrentDisplay {
  return {
    renderId: response.renderId,
    filename: response.filename,
    renderedAt: response.renderedAt,
    refreshRateSeconds: response.refreshRateSeconds,
    kind: toDisplayKind(response),
    sleepUntil: response.sleepUntil,
  };
}
