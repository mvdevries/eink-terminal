import { TestBed } from '@angular/core/testing';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { DevicesFeature } from '../devices/devices.feature';
import { ScheduleFeature } from '../schedule/schedule.feature';
import {
  FakeDevicesFeature,
  FakeScheduleRepository,
  aDayPlan,
  aDevice,
} from '../schedule/scheduling-test-support';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { DayPlansFeature } from './day-plans.feature';

describe('DayPlansFeature', () => {
  let repository: FakeScheduleRepository;
  let schedule: ScheduleFeature;
  let feature: DayPlansFeature;

  beforeEach(async () => {
    repository = new FakeScheduleRepository();
    repository.dayPlans = [aDayPlan('plan-1', 'Workday'), aDayPlan('plan-9', 'Holiday')];
    repository.schedule = {
      ...repository.schedule,
      days: repository.schedule.days.map((day) => ({ ...day, dayPlanId: 'plan-1' })),
    };
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        { provide: ScheduleRepository, useValue: repository },
        { provide: DevicesFeature, useValue: new FakeDevicesFeature([aDevice('device-1')]) },
      ],
    });
    schedule = TestBed.inject(ScheduleFeature);
    feature = TestBed.inject(DayPlansFeature);
    await schedule.open('device-1');
  });

  it('given a blank name when creating then nothing is sent and the name is required', async () => {
    const created = await feature.create('   ');

    expect(created).toBeUndefined();
    expect(feature.nameError()?.code).toBe('day_plan.empty_name');
    expect(TestBed.inject(ToastsFeature).toasts()).toEqual([]);
    expect(repository.calls).not.toContain('createDayPlan');
  });

  it('given a name when creating then the trimmed plan is created and the overview reloads', async () => {
    const created = await feature.create('  Weekend ');

    expect(created).toBeDefined();
    const overview = schedule.overview();
    expect(overview.status === 'loaded' && overview.value.dayPlans.map((plan) => plan.name)).toContain(
      'Weekend',
    );
  });

  it('given a device without a schedule when creating then a toast names the missing schedule', async () => {
    repository.failure = { kind: 'notFound', code: 'schedule.not_found' };
    await schedule.open('device-1');
    repository.failure = undefined;

    const created = await feature.create('Weekend');

    expect(created).toBeUndefined();
    expect(repository.calls).not.toContain('createDayPlan');
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'scheduling.errors.schedule_not_found',
    });
  });

  it('given a plan that is assigned to a weekday when removing then it is blocked with an error toast', async () => {
    const removed = await feature.remove('plan-1');

    expect(removed).toBe(false);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'scheduling.errors.day_plan_in_use',
    });
    expect(repository.calls).not.toContain('deleteDayPlan');
  });

  it('given an unused plan when removing then it is deleted', async () => {
    const removed = await feature.remove('plan-9');

    expect(removed).toBe(true);
    expect(repository.dayPlans.map((plan) => plan.id)).toEqual(['plan-1']);
  });

  it('given a new name when renaming then the plan gets that name', async () => {
    const renamed = await feature.rename('plan-9', 'Vacation');

    expect(renamed).toBe(true);
    expect(repository.dayPlans.find((plan) => plan.id === 'plan-9')?.name).toBe('Vacation');
  });

  it('given a failing repository when renaming then the error is shown as a toast', async () => {
    repository.failure = { kind: 'notFound', code: 'http_404' };

    const renamed = await feature.rename('plan-9', 'Vacation');

    expect(renamed).toBe(false);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.notFound',
    });
  });

  it('given the server rejects the name when renaming then it is shown at the name field', async () => {
    repository.failure = { kind: 'invalid', code: 'day_plan.empty_name' };

    const renamed = await feature.rename('plan-9', 'Vacation');

    expect(renamed).toBe(false);
    expect(feature.nameError()?.code).toBe('day_plan.empty_name');
  });
});
