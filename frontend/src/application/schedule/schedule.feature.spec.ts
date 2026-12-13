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

  it('given a loaded schedule when staging another plan for a day then the assignments change and are dirty', async () => {
    await feature.open();

    feature.assignDayPlan('saturday', 'plan-2');

    expect(feature.assignments().find((day) => day.weekday === 'saturday')?.dayPlanId).toBe('plan-2');
    expect(feature.dirty()).toBe(true);
  });

  it('given staged assignments when saving then all seven days are sent and the draft is cleared', async () => {
    await feature.open();
    feature.assignDayPlan('sunday', 'plan-2');

    const saved = await feature.saveAssignments();

    expect(saved).toBe(true);
    expect(repository.lastDays.length).toBe(7);
    expect(repository.lastDays.find((day) => day.weekday === 'sunday')?.dayPlanId).toBe('plan-2');
    expect(feature.dirty()).toBe(false);
  });

  it('given a schedule without any days when staging a plan for a day then it is assigned and dirty', async () => {
    repository.schedule = { ...repository.schedule, days: [] };
    await feature.open();

    feature.assignDayPlan('saturday', 'plan-2');

    expect(feature.assignments()).toEqual([{ weekday: 'saturday', dayPlanId: 'plan-2' }]);
    expect(feature.dirty()).toBe(true);
  });

  it('given a schedule without any days when saving staged days then exactly those days are sent', async () => {
    repository.schedule = { ...repository.schedule, days: [] };
    await feature.open();
    feature.assignDayPlan('saturday', 'plan-2');
    feature.assignDayPlan('monday', 'plan-1');

    const saved = await feature.saveAssignments();

    expect(saved).toBe(true);
    expect(repository.lastDays).toEqual([
      { weekday: 'monday', dayPlanId: 'plan-1' },
      { weekday: 'saturday', dayPlanId: 'plan-2' },
    ]);
    expect(feature.dirty()).toBe(false);
  });

  it('given a staged plan equal to the saved plan when checking then it is not dirty', async () => {
    await feature.open();

    feature.assignDayPlan('monday', 'plan-1');

    expect(feature.dirty()).toBe(false);
  });

  it('given a failing save when saving assignments then an error toast is shown and nothing is saved', async () => {
    await feature.open();
    feature.assignDayPlan('sunday', 'plan-2');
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
