import { TimeOfDay } from '../../domain/common/values';
import { Block, BlockInput, DayPlan } from '../../domain/scheduling/day-plan';
import { Weekday } from '../../domain/scheduling/schedule';
import {
  endMinutesAfterMidnight,
  formatTimeOfDay,
  minutesAfterMidnight,
} from '../../domain/scheduling/time-of-day';

export type BlockFillKind = 'morning' | 'focus' | 'evening' | 'night';

export type BlockValidationCode =
  'invalidStart' | 'invalidEnd' | 'endNotAfterStart' | 'intervalNotPositive' | 'overlapsOtherBlock';

export interface BlockValidation {
  readonly start?: BlockValidationCode;
  readonly end?: BlockValidationCode;
  readonly interval?: BlockValidationCode;
}

export interface BlockSpan {
  readonly startMinutes: number;
  readonly endMinutes: number;
}

const MINUTES_PER_HOUR = 60;
const SECONDS_PER_MINUTE = 60;
const MORNING_ENDS_AT_MINUTES = 12 * MINUTES_PER_HOUR;
const FOCUS_ENDS_AT_MINUTES = 18 * MINUTES_PER_HOUR;
const EVENING_ENDS_AT_MINUTES = 22 * MINUTES_PER_HOUR;
const WEEKDAYS_BY_DATE_INDEX: readonly Weekday[] = [
  'sunday',
  'monday',
  'tuesday',
  'wednesday',
  'thursday',
  'friday',
  'saturday',
];

export function weekdayOfDate(date: Date): Weekday {
  return WEEKDAYS_BY_DATE_INDEX[date.getDay()] ?? 'monday';
}

export function minutesOfDate(date: Date): number {
  return date.getHours() * MINUTES_PER_HOUR + date.getMinutes();
}

export function spanOfBlock(block: Pick<Block, 'start' | 'end'>): BlockSpan | undefined {
  const startMinutes = minutesAfterMidnight(block.start);
  const endMinutes = endMinutesAfterMidnight(block.end);
  return startMinutes === undefined || endMinutes === undefined ? undefined : { startMinutes, endMinutes };
}

export function fillOfBlock(block: Pick<Block, 'start' | 'end'>): BlockFillKind {
  const startMinutes = spanOfBlock(block)?.startMinutes ?? 0;
  if (startMinutes < MORNING_ENDS_AT_MINUTES) {
    return 'morning';
  }
  if (startMinutes < FOCUS_ENDS_AT_MINUTES) {
    return 'focus';
  }
  return startMinutes < EVENING_ENDS_AT_MINUTES ? 'evening' : 'night';
}

export function intervalMinutesOfBlock(block: Pick<Block, 'intervalSeconds'>): number {
  return Math.round(block.intervalSeconds / SECONDS_PER_MINUTE);
}

export function sortedBlocks(blocks: readonly Block[]): readonly Block[] {
  return [...blocks].sort(
    (first, second) => (spanOfBlock(first)?.startMinutes ?? 0) - (spanOfBlock(second)?.startMinutes ?? 0),
  );
}

export function normalizeTime(time: TimeOfDay): TimeOfDay {
  const minutes = minutesAfterMidnight(time);
  return minutes === undefined ? time : formatTimeOfDay(minutes);
}

export function countViews(plan: DayPlan): number {
  return plan.blocks.reduce(
    (total, block) => total + block.slides.reduce((slideTotal, slide) => slideTotal + slide.views.length, 0),
    0,
  );
}

export function blocksOverlap(first: BlockSpan, second: BlockSpan): boolean {
  return first.startMinutes < second.endMinutes && second.startMinutes < first.endMinutes;
}

function validateTimes(input: BlockInput, others: readonly Block[]): BlockValidation {
  const start = minutesAfterMidnight(input.start);
  const end = endMinutesAfterMidnight(input.end);
  if (start === undefined) {
    return { start: 'invalidStart' };
  }
  if (end === undefined) {
    return { end: 'invalidEnd' };
  }
  if (end <= start) {
    return { end: 'endNotAfterStart' };
  }
  const candidate: BlockSpan = { startMinutes: start, endMinutes: end };
  const overlaps = others.some((other) => {
    const span = spanOfBlock(other);
    return span !== undefined && blocksOverlap(candidate, span);
  });
  return overlaps ? { start: 'overlapsOtherBlock' } : {};
}

export function validateBlock(input: BlockInput, others: readonly Block[]): BlockValidation {
  const times = validateTimes(input, others);
  return input.intervalSeconds > 0 ? times : { ...times, interval: 'intervalNotPositive' };
}

export function isValidBlock(validation: BlockValidation): boolean {
  return validation.start === undefined && validation.end === undefined && validation.interval === undefined;
}
