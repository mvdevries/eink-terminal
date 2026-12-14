import { blocksOverlap, validateBlock } from './block-rules';
import { BlockInput } from './day-plan';

function anInput(start: string, end: string, overrides: Partial<BlockInput> = {}): BlockInput {
  return { start, end, intervalSeconds: 300, rotation: 'sequence', ...overrides };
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
