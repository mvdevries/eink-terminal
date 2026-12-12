import {
  blocksOverlap,
  dayPlanIdFor,
  findOverlappingBlocks,
  sortBlocks,
  validateBlock,
  weekdayOf,
} from './block-rules';
import { Block, BlockInput } from './day-plan';
import { Schedule } from './schedule';

function anInput(start: string, end: string, overrides: Partial<BlockInput> = {}): BlockInput {
  return { start, end, intervalSeconds: 300, rotation: 'sequence', ...overrides };
}

function aBlock(id: string, start: string, end: string): Block {
  return { id, start, end, intervalSeconds: 300, order: 0, rotation: 'sequence', slides: [] };
}

describe('validateBlock', () => {
  it('given a valid block when validating then there are no issues', () => {
    expect(validateBlock(anInput('08:00', '12:00'))).toEqual([]);
  });

  it('given an invalid start when validating then the start is flagged', () => {
    expect(validateBlock(anInput('25:00', '12:00'))).toContain('startInvalid');
  });

  it('given an invalid end when validating then the end is flagged', () => {
    expect(validateBlock(anInput('08:00', 'noon'))).toContain('endInvalid');
  });

  it('given equal start and end when validating then it is flagged', () => {
    expect(validateBlock(anInput('08:00', '08:00'))).toContain('sameStartAndEnd');
  });

  it('given a zero interval when validating then the interval is flagged', () => {
    expect(validateBlock(anInput('08:00', '12:00', { intervalSeconds: 0 }))).toContain('intervalInvalid');
  });
});

describe('sortBlocks', () => {
  it('given unordered blocks when sorting then they are ordered by start time', () => {
    const blocks = [aBlock('b', '14:00', '16:00'), aBlock('a', '06:00', '08:00')];

    const sorted = sortBlocks(blocks);

    expect(sorted.map((block) => block.id)).toEqual(['a', 'b']);
  });
});

describe('blocksOverlap', () => {
  it('given blocks sharing minutes when comparing then they overlap', () => {
    expect(blocksOverlap(anInput('08:00', '10:00'), anInput('09:00', '11:00'))).toBe(true);
  });

  it('given adjacent blocks when comparing then they do not overlap', () => {
    expect(blocksOverlap(anInput('08:00', '10:00'), anInput('10:00', '12:00'))).toBe(false);
  });

  it('given a block across midnight when comparing then it overlaps an early block', () => {
    expect(blocksOverlap(anInput('22:00', '02:00'), anInput('01:00', '03:00'))).toBe(true);
  });

  it('given an invalid block when comparing then there is no overlap', () => {
    expect(blocksOverlap(anInput('xx', '10:00'), anInput('09:00', '11:00'))).toBe(false);
  });
});

describe('findOverlappingBlocks', () => {
  it('given existing blocks when finding overlaps then only the overlapping ones are returned', () => {
    const existing = [aBlock('a', '08:00', '10:00'), aBlock('b', '12:00', '14:00')];

    const found = findOverlappingBlocks(anInput('09:00', '11:00'), existing);

    expect(found.map((block) => block.id)).toEqual(['a']);
  });
});

describe('dayPlanIdFor', () => {
  const schedule: Schedule = {
    id: 's1',
    deviceId: 'd1',
    days: [{ weekday: 'monday', dayPlanId: 'plan-1' }],
  };

  it('given an assigned weekday when looking up then the day plan id is returned', () => {
    expect(dayPlanIdFor(schedule, 'monday')).toBe('plan-1');
  });

  it('given an unassigned weekday when looking up then nothing is returned', () => {
    expect(dayPlanIdFor(schedule, 'tuesday')).toBeUndefined();
  });
});

describe('weekdayOf', () => {
  it('given a monday when reading its weekday then monday is returned', () => {
    expect(weekdayOf(new Date(2026, 0, 5))).toBe('monday');
  });

  it('given a sunday when reading its weekday then sunday is returned', () => {
    expect(weekdayOf(new Date(2026, 0, 4))).toBe('sunday');
  });
});
