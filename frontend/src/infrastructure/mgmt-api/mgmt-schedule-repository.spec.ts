import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtScheduleRepository } from './mgmt-schedule-repository';

const dayPlanBody = { id: 'plan-1', name: 'Weekday', blocks: [] };
const slideInput = {
  layout: 'full' as const,
  views: [{ position: 'full' as const, viewId: 'view-1', settings: null }],
};
const blockInput = { start: '08:00', end: '09:00', intervalSeconds: 300, rotation: 'sequence' as const };

describe('MgmtScheduleRepository', () => {
  let repository: MgmtScheduleRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtScheduleRepository,
      ],
    });
    repository = TestBed.inject(MgmtScheduleRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given a device when its schedule is fetched then days are mapped', async () => {
    const body = {
      id: 'schedule-1',
      deviceId: 'device-1',
      days: [{ weekday: 'monday', dayPlanId: 'plan-1' }],
    };
    const pending = repository.getForDevice('device-1');
    http.expectOne('/mgmt/devices/device-1/schedule').flush(body);

    const result = await pending;

    expect(result).toEqual({ ok: true, value: body });
  });

  it('given days when set then they are put under the schedule', async () => {
    const pending = repository.setDays('schedule-1', [{ weekday: 'friday', dayPlanId: 'plan-1' }]);
    const request = http.expectOne('/mgmt/schedules/schedule-1/days');
    request.flush({ id: 'schedule-1', deviceId: 'device-1', days: [] });

    await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ days: [{ weekday: 'friday', dayPlanId: 'plan-1' }] });
  });

  it('given a schedule when day plans are listed then summaries are mapped', async () => {
    const pending = repository.listDayPlans('schedule-1');
    http
      .expectOne('/mgmt/schedules/schedule-1/day-plans')
      .flush([{ id: 'plan-1', name: 'Weekday', usedOn: ['monday'] }]);

    const result = await pending;

    expect(result).toEqual({ ok: true, value: [{ id: 'plan-1', name: 'Weekday', usedOn: ['monday'] }] });
  });

  it('given a name when a day plan is created then it is posted under the schedule', async () => {
    const pending = repository.createDayPlan('schedule-1', 'Weekday');
    const request = http.expectOne('/mgmt/schedules/schedule-1/day-plans');
    request.flush(dayPlanBody);

    const result = await pending;

    expect(request.request.body).toEqual({ name: 'Weekday' });
    expect(result).toEqual({ ok: true, value: dayPlanBody });
  });

  it('given a day plan when fetched then it is mapped', async () => {
    const pending = repository.getDayPlan('plan-1');
    http.expectOne('/mgmt/day-plans/plan-1').flush(dayPlanBody);

    const result = await pending;

    expect(result).toEqual({ ok: true, value: dayPlanBody });
  });

  it('given a new name when a day plan is renamed then it is put', async () => {
    const pending = repository.renameDayPlan('plan-1', 'Weekend');
    const request = http.expectOne('/mgmt/day-plans/plan-1');
    request.flush({ ...dayPlanBody, name: 'Weekend' });

    await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ name: 'Weekend' });
  });

  it('given a day plan in use when deleted then a conflict failure is returned', async () => {
    const pending = repository.deleteDayPlan('plan-1');
    http
      .expectOne('/mgmt/day-plans/plan-1')
      .flush({ title: 'day_plan.in_use' }, { status: 409, statusText: 'Conflict' });

    const result = await pending;

    expect(result).toEqual({ ok: false, error: { kind: 'conflict', code: 'day_plan.in_use' } });
  });

  it('given a block when added then it is posted to the day plan', async () => {
    const pending = repository.addBlock('plan-1', blockInput);
    const request = http.expectOne('/mgmt/day-plans/plan-1/blocks');
    request.flush(dayPlanBody);

    await pending;

    expect(request.request.body).toEqual(blockInput);
  });

  it('given a block when updated then it is put to the block path', async () => {
    const pending = repository.updateBlock('plan-1', 'block-1', blockInput);
    const request = http.expectOne('/mgmt/day-plans/plan-1/blocks/block-1');
    request.flush(dayPlanBody);

    await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(blockInput);
  });

  it('given a block when deleted then the updated day plan is returned', async () => {
    const pending = repository.deleteBlock('plan-1', 'block-1');
    const request = http.expectOne('/mgmt/day-plans/plan-1/blocks/block-1');
    request.flush(dayPlanBody);

    const result = await pending;

    expect(request.request.method).toBe('DELETE');
    expect(result).toEqual({ ok: true, value: dayPlanBody });
  });

  it('given a slide when added then it is posted to the block', async () => {
    const pending = repository.addSlide('plan-1', 'block-1', slideInput);
    const request = http.expectOne('/mgmt/day-plans/plan-1/blocks/block-1/slides');
    request.flush(dayPlanBody);

    await pending;

    expect(request.request.body).toEqual(slideInput);
  });

  it('given a slide when updated then it is put to the slide path', async () => {
    const pending = repository.updateSlide('plan-1', 'block-1', 'slide-1', slideInput);
    const request = http.expectOne('/mgmt/day-plans/plan-1/blocks/block-1/slides/slide-1');
    request.flush(dayPlanBody);

    await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(slideInput);
  });

  it('given a slide when deleted then the updated day plan is returned', async () => {
    const pending = repository.deleteSlide('plan-1', 'block-1', 'slide-1');
    const request = http.expectOne('/mgmt/day-plans/plan-1/blocks/block-1/slides/slide-1');
    request.flush(dayPlanBody);

    const result = await pending;

    expect(request.request.method).toBe('DELETE');
    expect(result).toEqual({ ok: true, value: dayPlanBody });
  });

  it('given slide ids when reordered then they are put as an ids list', async () => {
    const pending = repository.reorderSlides('plan-1', 'block-1', ['slide-2', 'slide-1']);
    const request = http.expectOne('/mgmt/day-plans/plan-1/blocks/block-1/slides/order');
    request.flush(dayPlanBody);

    await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ ids: ['slide-2', 'slide-1'] });
  });
});
