import { BlockInput } from '../../domain/scheduling/day-plan';
import {
  fillOfBlock,
  isValidBlock,
  minutesOfDate,
  normalizeTime,
  sortedBlocks,
  validateBlock,
  weekdayOfDate,
} from './schedule-calculations';
import { aBlock } from './scheduling-test-support';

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

describe('fillOfBlock', () => {
  it('given blocks starting at different hours when choosing a fill then the part of the day decides', () => {
    const fills = [
      fillOfBlock(aBlock('a', '06:00', '07:00')),
      fillOfBlock(aBlock('b', '13:00', '14:00')),
      fillOfBlock(aBlock('c', '19:00', '20:00')),
      fillOfBlock(aBlock('d', '23:00', '23:30')),
    ];

    expect(fills).toEqual(['morning', 'focus', 'evening', 'night']);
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
