import { signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result, failure, success } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { Device } from '../../domain/devices/device';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import {
  Block,
  BlockInput,
  DayPlan,
  DayPlanSummary,
  Slide,
  SlideInput,
} from '../../domain/scheduling/day-plan';
import { Schedule, ScheduleDay, WEEKDAYS } from '../../domain/scheduling/schedule';
import { IDLE, Loadable } from '../loadable';

export function aSlide(id: string, order: number): Slide {
  return {
    id,
    order,
    layout: 'full',
    views: [{ id: `${id}-view`, position: 'full', viewId: 'view-1', settings: null }],
  };
}

export function aBlock(id: string, start: string, end: string, slides: readonly Slide[] = []): Block {
  return { id, start, end, intervalSeconds: 300, order: 0, rotation: 'sequence', slides };
}

export function aDayPlan(id: string, name: string, blocks: readonly Block[] = []): DayPlan {
  return { id, name, blocks };
}

export function aSchedule(dayPlanId: EntityId): Schedule {
  return {
    id: 'schedule-1',
    deviceId: 'device-1',
    days: WEEKDAYS.map((weekday) => ({ weekday, dayPlanId })),
  };
}

export class FakeScheduleRepository extends ScheduleRepository {
  schedule: Schedule = aSchedule('plan-1');
  dayPlans: DayPlan[] = [aDayPlan('plan-1', 'Workday')];
  failure: MgmtError | undefined;
  readonly calls: string[] = [];
  lastDays: readonly ScheduleDay[] = [];
  lastReorder: readonly EntityId[] = [];
  nextBlockId = 'block-new';

  private run<Value>(call: string, produce: () => Value): Result<Value> {
    this.calls.push(call);
    return this.failure === undefined ? success(produce()) : failure(this.failure);
  }

  private plan(id: EntityId): DayPlan {
    return this.dayPlans.find((candidate) => candidate.id === id) ?? aDayPlan(id, id);
  }

  private replace(plan: DayPlan): DayPlan {
    this.dayPlans = this.dayPlans.map((candidate) => (candidate.id === plan.id ? plan : candidate));
    return plan;
  }

  getForDevice(): Promise<Result<Schedule>> {
    return Promise.resolve(this.run('getForDevice', () => this.schedule));
  }

  setDays(_scheduleId: EntityId, days: readonly ScheduleDay[]): Promise<Result<Schedule>> {
    this.lastDays = days;
    return Promise.resolve(this.run('setDays', () => ({ ...this.schedule, days })));
  }

  listDayPlans(): Promise<Result<readonly DayPlanSummary[]>> {
    return Promise.resolve(
      this.run('listDayPlans', () =>
        this.dayPlans.map((plan) => ({ id: plan.id, name: plan.name, usedOn: [] })),
      ),
    );
  }

  createDayPlan(_scheduleId: EntityId, name: string): Promise<Result<DayPlan>> {
    return Promise.resolve(
      this.run('createDayPlan', () => {
        const created = aDayPlan(`plan-${String(this.dayPlans.length + 1)}`, name);
        this.dayPlans = [...this.dayPlans, created];
        return created;
      }),
    );
  }

  getDayPlan(dayPlanId: EntityId): Promise<Result<DayPlan>> {
    return Promise.resolve(this.run('getDayPlan', () => this.plan(dayPlanId)));
  }

  renameDayPlan(dayPlanId: EntityId, name: string): Promise<Result<DayPlan>> {
    return Promise.resolve(this.run('renameDayPlan', () => this.replace({ ...this.plan(dayPlanId), name })));
  }

  deleteDayPlan(dayPlanId: EntityId): Promise<Result<void>> {
    return Promise.resolve(
      this.run('deleteDayPlan', () => {
        this.dayPlans = this.dayPlans.filter((plan) => plan.id !== dayPlanId);
      }),
    );
  }

  addBlock(dayPlanId: EntityId, block: BlockInput): Promise<Result<DayPlan>> {
    return Promise.resolve(
      this.run('addBlock', () => {
        const plan = this.plan(dayPlanId);
        const created = { ...aBlock(this.nextBlockId, block.start, block.end), ...block };
        return this.replace({ ...plan, blocks: [...plan.blocks, created] });
      }),
    );
  }

  updateBlock(dayPlanId: EntityId, blockId: EntityId, block: BlockInput): Promise<Result<DayPlan>> {
    return Promise.resolve(
      this.run('updateBlock', () => {
        const plan = this.plan(dayPlanId);
        const blocks = plan.blocks.map((existing) =>
          existing.id === blockId ? { ...existing, ...block } : existing,
        );
        return this.replace({ ...plan, blocks });
      }),
    );
  }

  deleteBlock(dayPlanId: EntityId, blockId: EntityId): Promise<Result<DayPlan>> {
    return Promise.resolve(
      this.run('deleteBlock', () => {
        const plan = this.plan(dayPlanId);
        return this.replace({ ...plan, blocks: plan.blocks.filter((block) => block.id !== blockId) });
      }),
    );
  }

  addSlide(dayPlanId: EntityId, blockId: EntityId, slide: SlideInput): Promise<Result<DayPlan>> {
    return Promise.resolve(
      this.run('addSlide', () => {
        const plan = this.plan(dayPlanId);
        const blocks = plan.blocks.map((block) =>
          block.id === blockId
            ? {
                ...block,
                slides: [
                  ...block.slides,
                  {
                    ...aSlide(`slide-${String(block.slides.length + 1)}`, block.slides.length),
                    layout: slide.layout,
                  },
                ],
              }
            : block,
        );
        return this.replace({ ...plan, blocks });
      }),
    );
  }

  updateSlide(dayPlanId: EntityId): Promise<Result<DayPlan>> {
    return Promise.resolve(this.run('updateSlide', () => this.plan(dayPlanId)));
  }

  deleteSlide(dayPlanId: EntityId, blockId: EntityId, slideId: EntityId): Promise<Result<DayPlan>> {
    return Promise.resolve(
      this.run('deleteSlide', () => {
        const plan = this.plan(dayPlanId);
        const blocks = plan.blocks.map((block) =>
          block.id === blockId
            ? { ...block, slides: block.slides.filter((slide) => slide.id !== slideId) }
            : block,
        );
        return this.replace({ ...plan, blocks });
      }),
    );
  }

  reorderSlides(
    dayPlanId: EntityId,
    blockId: EntityId,
    slideIds: readonly EntityId[],
  ): Promise<Result<DayPlan>> {
    this.lastReorder = slideIds;
    return Promise.resolve(
      this.run('reorderSlides', () => {
        const plan = this.plan(dayPlanId);
        const blocks = plan.blocks.map((block) =>
          block.id === blockId
            ? {
                ...block,
                slides: slideIds.flatMap((id, order) => {
                  const slide = block.slides.find((candidate) => candidate.id === id);
                  return slide === undefined ? [] : [{ ...slide, order }];
                }),
              }
            : block,
        );
        return this.replace({ ...plan, blocks });
      }),
    );
  }
}

export function aDevice(id: string): Device {
  return {
    id,
    macAddress: '00:00:00:00:00:00',
    name: null,
    model: 'test-model',
    friendlyId: 'TEST01',
    pairingStatus: 'claimed',
    batteryPercent: null,
    wifiRssi: null,
    firmwareVersion: null,
    refreshRateSeconds: null,
    lastSeenAt: null,
    sleepUntil: null,
    scheduleId: null,
  };
}

export class FakeDevicesFeature {
  readonly devices = signal<Loadable<readonly Device[]>>(IDLE);

  constructor(devices: readonly Device[]) {
    this.devices.set({ status: 'loaded', value: devices });
  }

  load(): Promise<void> {
    return Promise.resolve();
  }
}
