import { Timestamp } from '../../domain/common/values';

const MINUTE_MS = 60_000;

function parseDate(timestamp: Timestamp | null): Date | undefined {
  if (timestamp === null) {
    return undefined;
  }
  const date = new Date(timestamp);
  return Number.isNaN(date.getTime()) ? undefined : date;
}

function sameDate(first: Date, second: Date): boolean {
  return first.toDateString() === second.toDateString();
}

export function sameDay(first: Timestamp, second: Timestamp): boolean {
  const left = parseDate(first);
  const right = parseDate(second);
  return left !== undefined && right !== undefined && sameDate(left, right);
}

export function formatDateTime(timestamp: Timestamp, locale: string): string {
  const date = parseDate(timestamp);
  return date === undefined
    ? timestamp
    : new Intl.DateTimeFormat(locale, { dateStyle: 'medium', timeStyle: 'short', hourCycle: 'h23' }).format(
        date,
      );
}

export function formatTime(timestamp: Timestamp | null, locale: string): string | undefined {
  const date = parseDate(timestamp);
  return date === undefined
    ? undefined
    : new Intl.DateTimeFormat(locale, { timeStyle: 'short', hourCycle: 'h23' }).format(date);
}

export function formatPeriod(from: Timestamp, until: Timestamp, locale: string): string {
  const start = parseDate(from);
  const end = parseDate(until);
  if (start === undefined || end === undefined || end.getTime() - start.getTime() < MINUTE_MS) {
    return formatDateTime(from, locale);
  }
  const endText = sameDate(start, end) ? (formatTime(until, locale) ?? until) : formatDateTime(until, locale);
  return `${formatDateTime(from, locale)} – ${endText}`;
}
