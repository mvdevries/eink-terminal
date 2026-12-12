import { aBlock, aDayPlan, aSchedule, aSlide } from '../../../application/schedule/scheduling-test-support';
import { buildDayPlanRows, isAssigned } from './day-plans.view-model';

describe('buildDayPlanRows', () => {
  const plans = [
    aDayPlan('plan-1', 'Workday', [
      aBlock('late', '18:00', '20:00', [aSlide('s1', 0)]),
      aBlock('early', '06:00', '09:00', [aSlide('s2', 0), aSlide('s3', 1)]),
    ]),
    aDayPlan('plan-2', 'Holiday'),
  ];
  const assignments = aSchedule('plan-1').days;

  it('given plans when building rows then counts of blocks and views are included', () => {
    const rows = buildDayPlanRows(plans, assignments);

    expect(rows[0]?.blockCount).toBe(2);
    expect(rows[0]?.viewCount).toBe(3);
  });

  it('given plans when building rows then a plan without weekdays is marked unused', () => {
    const rows = buildDayPlanRows(plans, assignments);

    expect(rows.map((row) => row.used)).toEqual([true, false]);
  });

  it('given blocks when building a strip then the segments are ordered by start', () => {
    const rows = buildDayPlanRows(plans, assignments);

    expect(rows[0]?.strip.map((segment) => segment.id)).toEqual(['early', 'late']);
  });

  it('given a plan without blocks when building rows then editing opens a new block', () => {
    const rows = buildDayPlanRows(plans, assignments);

    expect(rows[1]?.editBlockId).toBe('new');
    expect(rows[0]?.editBlockId).toBe('early');
  });
});

describe('isAssigned', () => {
  it('given assignments when asking for a weekday and plan then only the assigned pair matches', () => {
    const assignments = aSchedule('plan-1').days;

    expect(isAssigned(assignments, 'monday', 'plan-1')).toBe(true);
    expect(isAssigned(assignments, 'monday', 'plan-2')).toBe(false);
  });
});
