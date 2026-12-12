import { TimeOfDay } from '../common/values';
import { Block, BlockInput } from './day-plan';
import { Schedule, Weekday } from './schedule';
import { minutesAfterMidnight } from './time-of-day';

export type BlockIssue = 'startInvalid' | 'endInvalid' | 'sameStartAndEnd' | 'intervalInvalid';

const MINUTES_PER_DAY = 24 * 60;

const WEEKDAYS_FROM_SUNDAY: readonly Weekday[] = [
  'sunday',
  'monday',
  'tuesday',
  'wednesday',
  'thursday',
  'friday',
  'saturday',
];

export function validateBlock(block: BlockInput): readonly BlockIssue[] {
  const issues: BlockIssue[] = [];
  const start = minutesAfterMidnight(block.start);
  const end = minutesAfterMidnight(block.end);
  if (start === undefined) {
    issues.push('startInvalid');
  }
  if (end === undefined) {
    issues.push('endInvalid');
  }
  if (start !== undefined && end !== undefined && start === end) {
    issues.push('sameStartAndEnd');
  }
  if (!Number.isInteger(block.intervalSeconds) || block.intervalSeconds <= 0) {
    issues.push('intervalInvalid');
  }
  return issues;
}

export function sortBlocks(blocks: readonly Block[]): readonly Block[] {
  return [...blocks].sort((left, right) => startMinutes(left.start) - startMinutes(right.start));
}

export function blocksOverlap(left: BlockInput, right: BlockInput): boolean {
  const leftRange = coveredMinutes(left);
  const rightRange = coveredMinutes(right);
  if (leftRange === undefined || rightRange === undefined) {
    return false;
  }
  return leftRange.some((minute) => rightRange.includes(minute));
}

export function findOverlappingBlocks(candidate: BlockInput, existing: readonly Block[]): readonly Block[] {
  return existing.filter((block) => blocksOverlap(candidate, block));
}

export function dayPlanIdFor(schedule: Schedule, weekday: Weekday): string | undefined {
  return schedule.days.find((day) => day.weekday === weekday)?.dayPlanId;
}

export function weekdayOf(date: Date): Weekday {
  return WEEKDAYS_FROM_SUNDAY[date.getDay()] ?? 'sunday';
}

function startMinutes(time: TimeOfDay): number {
  return minutesAfterMidnight(time) ?? MINUTES_PER_DAY;
}

function coveredMinutes(block: BlockInput): readonly number[] | undefined {
  const start = minutesAfterMidnight(block.start);
  const end = minutesAfterMidnight(block.end);
  if (start === undefined || end === undefined || start === end) {
    return undefined;
  }
  const length = end > start ? end - start : end + MINUTES_PER_DAY - start;
  return Array.from({ length }, (_, offset) => (start + offset) % MINUTES_PER_DAY);
}
