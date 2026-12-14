import { TimeOfDay } from '../../domain/common/values';
import { Block, BlockInput, DayPlan } from '../../domain/scheduling/day-plan';
import { ScheduleDay, WEEKDAYS, Weekday } from '../../domain/scheduling/schedule';
import {
  endMinutesAfterMidnight,
  formatTimeOfDay,
  minutesAfterMidnight,
} from '../../domain/scheduling/time-of-day';

export type BlockFillNumber = 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12;

export type BlockFillKind = BlockFillNumber | 'night';

export const BLOCK_FILLS: readonly BlockFillNumber[] = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12];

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

export function fillOfBlockAt(index: number): BlockFillNumber {
  const count = BLOCK_FILLS.length;
  return BLOCK_FILLS[((index % count) + count) % count] ?? 1;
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

const UNASSIGNED_WEEKDAY = WEEKDAYS.length;
const NO_START = 24 * 60;

function firstWeekdayIndex(plan: DayPlan, assignments: readonly ScheduleDay[]): number {
  const indexes = assignments
    .filter((day) => day.dayPlanId === plan.id)
    .map((day) => WEEKDAYS.indexOf(day.weekday));
  return Math.min(UNASSIGNED_WEEKDAY, ...indexes);
}

function firstStartOf(plan: DayPlan): number {
  return spanOfBlock(sortedBlocks(plan.blocks)[0] ?? { start: '', end: '' })?.startMinutes ?? NO_START;
}

export function sortDayPlansByWeekdayAndStart(
  dayPlans: readonly DayPlan[],
  assignments: readonly ScheduleDay[],
): readonly DayPlan[] {
  return [...dayPlans].sort(
    (first, second) =>
      firstWeekdayIndex(first, assignments) - firstWeekdayIndex(second, assignments) ||
      firstStartOf(first) - firstStartOf(second) ||
      first.name.localeCompare(second.name),
  );
}
