import { TimeOfDay } from '../common/values';

const MINUTES_PER_HOUR = 60;
const MINUTES_PER_DAY = 24 * MINUTES_PER_HOUR;
const TIME_OF_DAY_PATTERN = /^(\d{2}):(\d{2})(?::(\d{2}))?$/;

export function minutesAfterMidnight(time: TimeOfDay): number | undefined {
  const match = TIME_OF_DAY_PATTERN.exec(time);
  if (match === null) {
    return undefined;
  }
  const hours = Number(match[1]);
  const minutes = Number(match[2]);
  const seconds = Number(match[3] ?? '0');
  const valid = hours < 24 && minutes < MINUTES_PER_HOUR && seconds < 60;
  return valid ? hours * MINUTES_PER_HOUR + minutes : undefined;
}

export function formatTimeOfDay(minutes: number): TimeOfDay {
  const wrapped = ((Math.floor(minutes) % MINUTES_PER_DAY) + MINUTES_PER_DAY) % MINUTES_PER_DAY;
  const hours = Math.floor(wrapped / MINUTES_PER_HOUR);
  const rest = wrapped % MINUTES_PER_HOUR;
  return `${String(hours).padStart(2, '0')}:${String(rest).padStart(2, '0')}`;
}

export function endMinutesAfterMidnight(time: TimeOfDay): number | undefined {
  const minutes = minutesAfterMidnight(time);
  return minutes === 0 ? MINUTES_PER_DAY : minutes;
}

export function formatBlockStart(time: TimeOfDay): TimeOfDay {
  const minutes = minutesAfterMidnight(time);
  return minutes === undefined ? time : formatTimeOfDay(minutes);
}

export function formatBlockEnd(time: TimeOfDay): TimeOfDay {
  const minutes = endMinutesAfterMidnight(time);
  return minutes === undefined ? time : formatTimeOfDay(minutes);
}

export function formatBlockRange(start: TimeOfDay, end: TimeOfDay): string {
  return `${formatBlockStart(start)}–${formatBlockEnd(end)}`;
}
