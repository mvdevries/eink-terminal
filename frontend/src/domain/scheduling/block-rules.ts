import { BlockInput } from './day-plan';
import { minutesAfterMidnight } from './time-of-day';

export type BlockIssue = 'startInvalid' | 'endInvalid' | 'sameStartAndEnd' | 'intervalInvalid';

const MINUTES_PER_DAY = 24 * 60;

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

export function blocksOverlap(left: BlockInput, right: BlockInput): boolean {
  const leftRange = coveredMinutes(left);
  const rightRange = coveredMinutes(right);
  if (leftRange === undefined || rightRange === undefined) {
    return false;
  }
  return leftRange.some((minute) => rightRange.includes(minute));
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
