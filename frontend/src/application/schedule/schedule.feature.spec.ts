import { TestBed } from '@angular/core/testing';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { DevicesFeature } from '../devices/devices.feature';
import { TestDoubles, createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { ScheduleFeature } from './schedule.feature';
import {
  FakeDevicesFeature,
  FakeScheduleRepository,
  aBlock,
  aDayPlan,
  aDevice,
} from './scheduling-test-support';

describe('ScheduleFeature', () => {
  let doubles: TestDoubles;
  let repository: FakeScheduleRepository;
  let devices: FakeDevicesFeature;
  let feature: ScheduleFeature;

  beforeEach(() => {
    doubles = createTestDoubles();
    repository = new FakeScheduleRepository();
    repository.dayPlans = [
      aDayPlan('plan-1', 'Workday', [aBlock('block-1', '08:00', '09:00')]),
      aDayPlan('plan-2', 'Weekend'),
    ];
    devices = new FakeDevicesFeature([aDevice('device-1')]);
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(doubles),
        { provide: ScheduleRepository, useValue: repository },
        { provide: DevicesFeature, useValue: devices },
      ],
    });
    feature = TestBed.inject(ScheduleFeature);
  });

  it('given a device when opening then the schedule and all day plans are loaded', async () => {
    await feature.open();

    const overview = feature.overview();
    expect(overview.status).toBe('loaded');
    expect(overview.status === 'loaded' && overview.value.dayPlans.map((plan) => plan.name)).toEqual([
      'Workday',
      'Weekend',
    ]);
  });

  it('given no device when opening then the overview fails with the no device code', async () => {
    devices = new FakeDevicesFeature([]);
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(doubles),
        { provide: ScheduleRepository, useValue: repository },
        { provide: DevicesFeature, useValue: devices },
      ],
    });
    feature = TestBed.inject(ScheduleFeature);

    await feature.open();

    const overview = feature.overview();
    expect(overview.status === 'failed' && overview.error.code).toBe('no_device');
  });

  it('given a failing repository when opening then the overview fails with that error', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_503' };

    await feature.open();

    const overview = feature.overview();
    expect(overview.status === 'failed' && overview.error.kind).toBe('unavailable');
  });

  it('given a loaded schedule when adding a second plan to a day then both plans are on that day and it is dirty', async () => {
    await feature.open();

    const accepted = feature.toggleDayPlan('saturday', 'plan-2');

    expect(accepted).toBe(true);
    expect(
      feature
        .assignments()
        .filter((day) => day.weekday === 'saturday')
        .map((day) => day.dayPlanId),
    ).toEqual(['plan-1', 'plan-2']);
    expect(feature.dirty()).toBe(true);
  });

  it('given a plan on a day when toggling it then it is removed from that day', async () => {
    await feature.open();

    feature.toggleDayPlan('monday', 'plan-1');

    expect(feature.assignments().some((day) => day.weekday === 'monday')).toBe(false);
    expect(feature.dirty()).toBe(true);
  });

  it('given a plan that overlaps the plan on a day when adding it then it is refused with an error toast', async () => {
    repository.dayPlans = [
      ...repository.dayPlans,
      aDayPlan('plan-3', 'Overlap', [aBlock('block-3', '08:30', '10:00')]),
    ];
    await feature.open();

    const accepted = feature.toggleDayPlan('monday', 'plan-3');

    expect(accepted).toBe(false);
    expect(
      feature
        .assignments()
        .filter((day) => day.weekday === 'monday')
        .map((day) => day.dayPlanId),
    ).toEqual(['plan-1']);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'scheduling.errors.overlapping_day_plans',
    });
  });

  it('given staged assignments when saving then every assignment is sent and the draft is cleared', async () => {
    await feature.open();
    feature.toggleDayPlan('sunday', 'plan-2');

    const saved = await feature.saveAssignments();

    expect(saved).toBe(true);
    expect(repository.lastDays.length).toBe(8);
    expect(
      repository.lastDays.filter((day) => day.weekday === 'sunday').map((day) => day.dayPlanId),
    ).toContain('plan-2');
    expect(feature.dirty()).toBe(false);
  });

  it('given a schedule without any days when staging a plan for a day then it is assigned and dirty', async () => {
    repository.schedule = { ...repository.schedule, days: [] };
    await feature.open();

    feature.toggleDayPlan('saturday', 'plan-2');

    expect(feature.assignments()).toEqual([{ weekday: 'saturday', dayPlanId: 'plan-2' }]);
    expect(feature.dirty()).toBe(true);
  });

  it('given a schedule without any days when saving staged days then exactly those days are sent', async () => {
    repository.schedule = { ...repository.schedule, days: [] };
    await feature.open();
    feature.toggleDayPlan('saturday', 'plan-2');
    feature.toggleDayPlan('monday', 'plan-1');

    const saved = await feature.saveAssignments();

    expect(saved).toBe(true);
    expect(repository.lastDays).toEqual([
      { weekday: 'monday', dayPlanId: 'plan-1' },
      { weekday: 'saturday', dayPlanId: 'plan-2' },
    ]);
    expect(feature.dirty()).toBe(false);
  });

  it('given a plan removed and added again when checking then it is not dirty', async () => {
    await feature.open();

    feature.toggleDayPlan('monday', 'plan-1');
    feature.toggleDayPlan('monday', 'plan-1');

    expect(feature.dirty()).toBe(false);
  });

  it('given a failing save when saving assignments then an error toast is shown and nothing is saved', async () => {
    await feature.open();
    feature.toggleDayPlan('sunday', 'plan-2');
    repository.failure = { kind: 'conflict', code: 'http_409' };

    const saved = await feature.saveAssignments();

    expect(saved).toBe(false);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.conflict',
    });
    expect(feature.dirty()).toBe(true);
  });

  it('given a block in a plan when looking up its plan then the plan is returned', async () => {
    await feature.open();

    const plan = feature.dayPlanOfBlock('block-1');

    expect(plan?.id).toBe('plan-1');
  });

  it('given a clock when loading then the now marker follows the clock', async () => {
    await feature.open();

    const now = feature.now();

    expect(now?.minutes).toBe(minutesAt(doubles.clock.now()));
  });
});

function minutesAt(timestamp: number): number {
  const date = new Date(timestamp);
  return date.getHours() * 60 + date.getMinutes();
}
