import { Timestamp } from '../../domain/common/values';
import { CurrentDisplay, Device, DeviceLog } from '../../domain/devices/device';

export type TextParameters = Readonly<Record<string, string | number>>;

export interface TextDescriptor {
  readonly key: string;
  readonly parameters?: TextParameters;
}

export type DeviceHealth = 'pending' | 'online' | 'stale' | 'neverSeen';

export type HealthTone = 'default' | 'ok' | 'pending' | 'slow';

export type LogLevelFilter = 'all' | 'info' | 'warn' | 'error';

const MILLISECONDS_PER_SECOND = 1000;
const MILLISECONDS_PER_MINUTE = 60_000;
const MINUTES_PER_HOUR = 60;
const HOURS_PER_DAY = 24;
const SECONDS_PER_MINUTE = 60;
const ONLINE_WINDOW_IN_REFRESHES = 2;
const DEFAULT_REFRESH_SECONDS = 900;

function parseTimestamp(timestamp: Timestamp | null): number | undefined {
  if (timestamp === null) {
    return undefined;
  }
  const milliseconds = Date.parse(timestamp);
  return Number.isNaN(milliseconds) ? undefined : milliseconds;
}

export function deviceDisplayName(device: Device): string {
  const name = device.name?.trim();
  return name === undefined || name === '' ? device.friendlyId : name;
}

export function deviceHealth(device: Device, nowMilliseconds: number): DeviceHealth {
  if (device.pairingStatus === 'pending') {
    return 'pending';
  }
  const seen = parseTimestamp(device.lastSeenAt);
  if (seen === undefined) {
    return 'neverSeen';
  }
  const windowMilliseconds =
    (device.refreshRateSeconds ?? DEFAULT_REFRESH_SECONDS) *
    ONLINE_WINDOW_IN_REFRESHES *
    MILLISECONDS_PER_SECOND;
  return nowMilliseconds - seen <= windowMilliseconds ? 'online' : 'stale';
}

const HEALTH_TONES: Readonly<Record<DeviceHealth, HealthTone>> = {
  pending: 'pending',
  online: 'ok',
  stale: 'slow',
  neverSeen: 'default',
};

export function healthTone(health: DeviceHealth): HealthTone {
  return HEALTH_TONES[health];
}

export function elapsedDescriptor(timestamp: Timestamp | null, nowMilliseconds: number): TextDescriptor {
  const moment = parseTimestamp(timestamp);
  if (moment === undefined) {
    return { key: 'devices.time.never' };
  }
  const minutes = Math.floor(Math.max(nowMilliseconds - moment, 0) / MILLISECONDS_PER_MINUTE);
  if (minutes < 1) {
    return { key: 'devices.time.justNow' };
  }
  if (minutes < MINUTES_PER_HOUR) {
    return { key: 'devices.time.minutesAgo', parameters: { count: minutes } };
  }
  const hours = Math.floor(minutes / MINUTES_PER_HOUR);
  if (hours < HOURS_PER_DAY) {
    return { key: 'devices.time.hoursAgo', parameters: { count: hours } };
  }
  return { key: 'devices.time.daysAgo', parameters: { count: Math.floor(hours / HOURS_PER_DAY) } };
}

export function nextRefreshDescriptor(device: Device, nowMilliseconds: number): TextDescriptor {
  const seen = parseTimestamp(device.lastSeenAt);
  if (seen === undefined || device.refreshRateSeconds === null) {
    return { key: 'devices.time.unknown' };
  }
  const remaining = seen + device.refreshRateSeconds * MILLISECONDS_PER_SECOND - nowMilliseconds;
  if (remaining <= 0) {
    return { key: 'devices.time.due' };
  }
  const minutes = Math.max(Math.ceil(remaining / MILLISECONDS_PER_MINUTE), 1);
  if (minutes < MINUTES_PER_HOUR) {
    return { key: 'devices.time.minutes', parameters: { count: minutes } };
  }
  return { key: 'devices.time.hours', parameters: { count: Math.ceil(minutes / MINUTES_PER_HOUR) } };
}

export interface DisplayState {
  readonly text: TextDescriptor;
  readonly tone: HealthTone;
}

export function displayState(display: CurrentDisplay | undefined, locale: string): DisplayState | undefined {
  switch (display?.kind) {
    case 'pending':
      return { text: { key: 'devices.state.pending' }, tone: 'pending' };
    case 'error':
      return { text: { key: 'devices.state.error' }, tone: 'slow' };
    case 'nothingScheduled':
      return { text: { key: 'devices.state.nothingScheduled' }, tone: 'default' };
    case 'sleeping':
      return { text: sleepingDescriptor(display.sleepUntil, locale), tone: 'default' };
    default:
      return undefined;
  }
}

function sleepingDescriptor(sleepUntil: Timestamp | null, locale: string): TextDescriptor {
  const time = formatClock(sleepUntil, locale);
  return time === undefined
    ? { key: 'devices.state.sleeping' }
    : { key: 'devices.state.sleepingUntil', parameters: { time } };
}

export function refreshRateDescriptor(seconds: number | null): TextDescriptor {
  if (seconds === null) {
    return { key: 'devices.value.unknown' };
  }
  if (seconds < SECONDS_PER_MINUTE) {
    return { key: 'devices.value.everySeconds', parameters: { count: seconds } };
  }
  return {
    key: 'devices.value.everyMinutes',
    parameters: { count: Math.round(seconds / SECONDS_PER_MINUTE) },
  };
}

export function batteryDescriptor(percent: number | null): TextDescriptor {
  return percent === null
    ? { key: 'devices.value.unknown' }
    : { key: 'devices.value.percent', parameters: { value: Math.round(percent) } };
}

export function wifiDescriptor(rssi: number | null): TextDescriptor {
  return rssi === null
    ? { key: 'devices.value.unknown' }
    : { key: 'devices.value.dbm', parameters: { value: Math.round(rssi) } };
}

export function formatTimestamp(timestamp: Timestamp | null, locale: string): string | undefined {
  const moment = parseTimestamp(timestamp);
  if (moment === undefined) {
    return undefined;
  }
  return new Intl.DateTimeFormat(locale, { dateStyle: 'short', timeStyle: 'short' }).format(moment);
}

export function formatClock(timestamp: Timestamp | null, locale: string): string | undefined {
  const moment = parseTimestamp(timestamp);
  if (moment === undefined) {
    return undefined;
  }
  return new Intl.DateTimeFormat(locale, { timeStyle: 'short' }).format(moment);
}

export function sortDevices(devices: readonly Device[]): readonly Device[] {
  return [...devices].sort((left, right) => {
    if (left.pairingStatus !== right.pairingStatus) {
      return left.pairingStatus === 'claimed' ? -1 : 1;
    }
    return deviceDisplayName(left).localeCompare(deviceDisplayName(right));
  });
}

export function visibleLogs(logs: readonly DeviceLog[], level: LogLevelFilter): readonly DeviceLog[] {
  return logs
    .filter((log) => level === 'all' || log.level.toLowerCase() === level)
    .sort((left, right) => (parseTimestamp(right.timestamp) ?? 0) - (parseTimestamp(left.timestamp) ?? 0));
}
