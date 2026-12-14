import {
  FakeScheduleRepository,
  aBlock,
  aDayPlan,
  aSchedule,
} from '../../../application/schedule/scheduling-test-support';
import { buildDayColumns, buildHourLabels, buildPlanChips, nowLinePercent } from './schedule.view-model';

describe('buildDayColumns', () => {
  const plans = [
    aDayPlan('plan-1', 'Workday', [aBlock('late', '18:00', '23:59'), aBlock('early', '06:00', '12:00')]),
    aDayPlan('plan-2', 'Weekend', [aBlock('night', '02:00', '05:00')]),
  ];
  const assignments = aSchedule('plan-1').days.map((day) =>
    day.weekday === 'sunday' ? { ...day, dayPlanId: 'plan-2' } : day,
  );

  it('given blocks in any order when building a column then they are placed by start time', () => {
    const column = buildDayColumns(plans, assignments, undefined)[0];

    expect(column?.blocks.map((block) => block.id)).toEqual(['early', 'late']);
    expect(column?.blocks[0]?.startPercent).toBeCloseTo(25);
    expect(column?.blocks[0]?.sizePercent).toBeCloseTo(25);
  });

  it('given a different plan on every weekday when building then each block gets its own fill across the week', () => {
    const weekPlans = ['monday', 'tuesday', 'wednesday'].map((weekday) =>
      aDayPlan(`plan-${weekday}`, weekday, [aBlock(`block-${weekday}`, '07:00', '12:00')]),
    );
    const weekAssignments = weekPlans.map((plan) => ({
      weekday: plan.name as 'monday' | 'tuesday' | 'wednesday',
      dayPlanId: plan.id,
    }));

    const columns = buildDayColumns(weekPlans, weekAssignments, undefined);

    expect(columns.slice(0, 3).map((column) => column.blocks[0]?.fill)).toEqual([1, 2, 3]);
  });

  it('given one plan on every weekday when building then its block keeps the same fill each day', () => {
    const columns = buildDayColumns(plans, assignments, undefined);

    expect(columns[0]?.blocks.map((block) => block.fill)).toEqual(
      columns[5]?.blocks.map((block) => block.fill),
    );
  });

  it('given several day plans on one weekday when building then their blocks get different fills in day order', () => {
    const hourlyPlans = ['09', '07', '08'].map((hour) =>
      aDayPlan(`plan-${hour}`, hour, [aBlock(`block-${hour}`, `${hour}:00`, `${hour}:30`)]),
    );
    const mondayAssignments = hourlyPlans.map((plan) => ({ weekday: 'monday' as const, dayPlanId: plan.id }));

    const column = buildDayColumns(hourlyPlans, mondayAssignments, undefined)[0];

    expect(column?.blocks.map((block) => block.fill)).toEqual([1, 2, 3]);
  });

  it('given a block in the night when building then it is placed at its own time', () => {
    const column = buildDayColumns(plans, assignments, undefined)[6];

    expect(column?.blocks[0]?.startPercent).toBeCloseTo((2 * 100) / 24);
    expect(column?.blocks[0]?.sizePercent).toBeCloseTo((3 * 100) / 24);
  });

  it('given a block from 06:00 until midnight when building then it is shorter than a whole-day block', () => {
    const dayPlans = [
      aDayPlan('plan-1', 'Week', [aBlock('whole', '00:00', '00:00')]),
      aDayPlan('plan-2', 'Weekend', [aBlock('late-start', '06:00', '00:00')]),
    ];

    const columns = buildDayColumns(dayPlans, assignments, undefined);

    expect(columns[0]?.blocks[0]).toMatchObject({ startPercent: 0, sizePercent: 100, label: '00:00–00:00' });
    expect(columns[6]?.blocks[0]).toMatchObject({ startPercent: 25, sizePercent: 75, label: '06:00–00:00' });
  });

  it('given the current moment when building then every weekday carries the line and only that weekday is today', () => {
    const columns = buildDayColumns(plans, assignments, { weekday: 'tuesday', minutes: 15 * 60 });

    expect(columns.every((column) => column.nowPercent !== undefined)).toBe(true);
    expect(columns.filter((column) => column.today).map((column) => column.weekday)).toEqual(['tuesday']);
    expect(columns[1]?.nowPercent).toBeCloseTo((15 * 100) / 24);
  });

  it('given no current moment when building then no line and no today are shown', () => {
    const columns = buildDayColumns(plans, assignments, undefined);

    expect(columns.every((column) => column.nowPercent === undefined && !column.today)).toBe(true);
  });

  it('given a moment in the night when building then the line is shown at that time', () => {
    const columns = buildDayColumns(plans, assignments, { weekday: 'tuesday', minutes: 3 * 60 });

    expect(columns[1]?.nowPercent).toBeCloseTo((3 * 100) / 24);
  });

  it('given midnight when computing the line then it is at the top of the grid', () => {
    const percent = nowLinePercent({ weekday: 'monday', minutes: 0 });

    expect(percent).toBe(0);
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
  it('given the whole day when building labels then they run every two hours from midnight to midnight', () => {
    const labels = buildHourLabels();

    expect(labels[0]).toEqual({ text: '00:00', percent: 0 });
    expect(labels.at(-1)).toEqual({ text: '00:00', percent: 100 });
    expect(labels.length).toBe(13);
  });
});
