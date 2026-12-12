import {
  FakeScheduleRepository,
  aBlock,
  aDayPlan,
  aSchedule,
} from '../../../application/schedule/scheduling-test-support';
import { buildDayColumns, buildHourLabels, buildPlanChips } from './schedule.view-model';

describe('buildDayColumns', () => {
  const plans = [
    aDayPlan('plan-1', 'Workday', [aBlock('late', '18:00', '23:59'), aBlock('early', '06:00', '12:00')]),
    aDayPlan('plan-2', 'Weekend', [aBlock('night', '02:00', '05:00')]),
  ];
  const assignments = aSchedule('plan-1').days.map((day) =>
    day.weekday === 'sunday' ? { ...day, dayPlanId: 'plan-2' } : day,
  );

  it('given a schedule when building columns then every weekday has its plan name', () => {
    const columns = buildDayColumns(plans, assignments, undefined);

    expect(columns.map((column) => column.planName)).toEqual([
      'Workday',
      'Workday',
      'Workday',
      'Workday',
      'Workday',
      'Workday',
      'Weekend',
    ]);
  });

  it('given blocks in any order when building a column then they are placed by start time', () => {
    const column = buildDayColumns(plans, assignments, undefined)[0];

    expect(column?.blocks.map((block) => block.id)).toEqual(['early', 'late']);
    expect(column?.blocks[0]?.startPercent).toBe(0);
    expect(column?.blocks[0]?.sizePercent).toBeCloseTo((6 * 60 * 100) / (18 * 60));
  });

  it('given a block before the visible range when building then it is left out', () => {
    const column = buildDayColumns(plans, assignments, undefined)[6];

    expect(column?.blocks).toEqual([]);
  });

  it('given the current moment when building then only that weekday shows the marker', () => {
    const columns = buildDayColumns(plans, assignments, { weekday: 'tuesday', minutes: 15 * 60 });

    expect(columns.filter((column) => column.nowPercent !== undefined).map((column) => column.weekday)).toEqual([
      'tuesday',
    ]);
    expect(columns[1]?.nowPercent).toBeCloseTo((9 * 100) / 18);
  });

  it('given a moment before the visible range when building then no marker is shown', () => {
    const columns = buildDayColumns(plans, assignments, { weekday: 'tuesday', minutes: 3 * 60 });

    expect(columns.every((column) => column.nowPercent === undefined)).toBe(true);
  });
});

describe('buildPlanChips', () => {
  it('given plans and assignments when building chips then each chip lists its weekdays', () => {
    const plans = [aDayPlan('plan-1', 'Workday'), aDayPlan('plan-2', 'Holiday')];
    const assignments = new FakeScheduleRepository().schedule.days;

    const chips = buildPlanChips(plans, assignments);

    expect(chips[0]?.weekdays.length).toBe(7);
    expect(chips[1]?.weekdays).toEqual([]);
  });
});

describe('buildHourLabels', () => {
  it('given the visible range when building labels then they run every two hours from 06:00 to 24:00', () => {
    const labels = buildHourLabels();

    expect(labels[0]).toEqual({ text: '06:00', percent: 0 });
    expect(labels.at(-1)).toEqual({ text: '24:00', percent: 100 });
    expect(labels.length).toBe(10);
  });
});
