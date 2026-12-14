import { BlockInput } from '../../domain/scheduling/day-plan';
import {
  fillOfBlockAt,
  isValidBlock,
  minutesOfDate,
  normalizeTime,
  sortedBlocks,
  validateBlock,
  weekdayOfDate,
  sortDayPlansByWeekdayAndStart,
} from './schedule-calculations';
import { aBlock, aDayPlan } from './scheduling-test-support';

function input(start: string, end: string, intervalSeconds = 300): BlockInput {
  return { start, end, intervalSeconds, rotation: 'sequence' };
}

describe('validateBlock', () => {
  it('given a block inside the day without neighbours when validating then it is valid', () => {
    const validation = validateBlock(input('08:00', '09:00'), []);

    expect(isValidBlock(validation)).toBe(true);
  });

  it('given an end before the start when validating then the end is rejected', () => {
    const validation = validateBlock(input('09:00', '08:00'), []);

    expect(validation.end).toBe('endNotAfterStart');
  });

  it('given an end equal to the start when validating then the end is rejected', () => {
    const validation = validateBlock(input('09:00', '09:00'), []);

    expect(validation.end).toBe('endNotAfterStart');
  });

  it('given an end at midnight when validating then the block runs until the end of the day', () => {
    const validation = validateBlock(input('18:00', '00:00'), []);

    expect(isValidBlock(validation)).toBe(true);
  });

  it('given a start and end at midnight when validating then the whole day is valid', () => {
    const validation = validateBlock(input('00:00', '00:00'), []);

    expect(isValidBlock(validation)).toBe(true);
  });

  it('given a block until midnight when validating a late block then the overlap is rejected', () => {
    const validation = validateBlock(input('23:00', '23:30'), [aBlock('block-1', '18:00', '00:00')]);

    expect(validation.start).toBe('overlapsOtherBlock');
  });

  it('given a start that is not a time when validating then the start is rejected', () => {
    const validation = validateBlock(input('', '09:00'), []);

    expect(validation.start).toBe('invalidStart');
  });

  it('given an interval of zero when validating then the interval is rejected', () => {
    const validation = validateBlock(input('08:00', '09:00', 0), []);

    expect(validation.interval).toBe('intervalNotPositive');
  });

  it('given a block that overlaps another block when validating then the start is rejected', () => {
    const others = [aBlock('other', '08:30:00', '10:00:00')];

    const validation = validateBlock(input('08:00', '09:00'), others);

    expect(validation.start).toBe('overlapsOtherBlock');
  });

  it('given a block that touches another block when validating then it is valid', () => {
    const others = [aBlock('other', '09:00:00', '10:00:00')];

    const validation = validateBlock(input('08:00', '09:00'), others);

    expect(isValidBlock(validation)).toBe(true);
  });

  it('given a gap between two blocks when validating a block in the gap then it is valid', () => {
    const others = [aBlock('first', '06:00', '08:00'), aBlock('second', '10:00', '12:00')];

    const validation = validateBlock(input('08:00', '10:00'), others);

    expect(isValidBlock(validation)).toBe(true);
  });
});

describe('fillOfBlockAt', () => {
  it('given twelve consecutive positions when choosing fills then all fills differ', () => {
    const fills = Array.from({ length: 12 }, (_, index) => fillOfBlockAt(index));

    expect(new Set(fills).size).toBe(12);
  });

  it('given a position beyond the series when choosing a fill then the series repeats', () => {
    expect(fillOfBlockAt(12)).toBe(fillOfBlockAt(0));
    expect(fillOfBlockAt(13)).toBe(fillOfBlockAt(1));
  });

  it('given the first position when choosing a fill then it is fill 1', () => {
    expect(fillOfBlockAt(0)).toBe(1);
  });

  it('given a negative position when choosing a fill then it stays within the series', () => {
    expect(fillOfBlockAt(-1)).toBe(12);
  });
});

describe('sortedBlocks', () => {
  it('given blocks in any order when sorting then they are ordered by start', () => {
    const blocks = [aBlock('late', '15:00', '16:00'), aBlock('early', '07:00', '08:00')];

    const sorted = sortedBlocks(blocks);

    expect(sorted.map((block) => block.id)).toEqual(['early', 'late']);
  });
});

describe('normalizeTime', () => {
  it('given a time with seconds when normalizing then the seconds are dropped', () => {
    const time = normalizeTime('06:30:00');

    expect(time).toBe('06:30');
  });
});

describe('weekdayOfDate and minutesOfDate', () => {
  it('given a Friday afternoon when reading it then the weekday and minutes are returned', () => {
    const date = new Date(2026, 11, 11, 17, 44);

    expect(weekdayOfDate(date)).toBe('friday');
    expect(minutesOfDate(date)).toBe(17 * 60 + 44);
  });
});

describe('sortDayPlansByWeekdayAndStart', () => {
  it('given plans on several weekdays when sorting then they are ordered by first weekday and then by start time', () => {
    const plans = [
      aDayPlan('tuesday-late', 'Tuesday late', [aBlock('a', '13:00', '23:00')]),
      aDayPlan('monday-late', 'Monday late', [aBlock('b', '13:00', '23:00')]),
      aDayPlan('unassigned', 'Spare', [aBlock('c', '06:00', '07:00')]),
      aDayPlan('monday-early', 'Monday early', [aBlock('d', '07:00', '12:00')]),
    ];
    const assignments = [
      { weekday: 'tuesday' as const, dayPlanId: 'tuesday-late' },
      { weekday: 'monday' as const, dayPlanId: 'monday-late' },
      { weekday: 'monday' as const, dayPlanId: 'monday-early' },
    ];

    const sorted = sortDayPlansByWeekdayAndStart(plans, assignments);

    expect(sorted.map((plan) => plan.id)).toEqual([
      'monday-early',
      'monday-late',
      'tuesday-late',
      'unassigned',
    ]);
  });
});
