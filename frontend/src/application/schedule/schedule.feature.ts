import { Injectable, Signal, computed, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { Device } from '../../domain/devices/device';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { DayPlan } from '../../domain/scheduling/day-plan';
import { Schedule, ScheduleDay, WEEKDAYS, Weekday } from '../../domain/scheduling/schedule';
import { DevicesFeature } from '../devices/devices.feature';
import { Clock } from '../interfaces/clock';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';
import { blocksOverlap, minutesOfDate, spanOfBlock, weekdayOfDate } from './schedule-calculations';

export interface ScheduleOverview {
  readonly schedule: Schedule;
  readonly dayPlans: readonly DayPlan[];
}

export interface NowMarker {
  readonly weekday: Weekday;
  readonly minutes: number;
}

const NO_DEVICE_ERROR: MgmtError = { kind: 'notFound', code: 'no_device' };

const OVERLAPPING_DAY_PLANS_ERROR: MgmtError = { kind: 'invalid', code: 'schedule.overlapping_day_plans' };

function savedDayPlansFor(schedule: Schedule, weekday: Weekday): readonly EntityId[] {
  return schedule.days.filter((day) => day.weekday === weekday).map((day) => day.dayPlanId);
}

function sameSet(first: readonly EntityId[], second: readonly EntityId[]): boolean {
  return first.length === second.length && first.every((id) => second.includes(id));
}

function plansOverlap(first: DayPlan, second: DayPlan): boolean {
  return first.blocks.some((block) => {
    const span = spanOfBlock(block);
    return (
      span !== undefined &&
      second.blocks.some((other) => {
        const otherSpan = spanOfBlock(other);
        return otherSpan !== undefined && blocksOverlap(span, otherSpan);
      })
    );
  });
}

function pickDevice(devices: readonly Device[]): Device | undefined {
  return devices.find((device) => device.pairingStatus === 'claimed') ?? devices[0];
}

@Injectable({ providedIn: 'root' })
export class ScheduleFeature {
  private readonly repository = inject(ScheduleRepository);
  private readonly devicesFeature = inject(DevicesFeature);
  private readonly toasts = inject(ToastsFeature);
  private readonly clock = inject(Clock);
  private readonly scheduleState = signal<Loadable<Schedule>>(IDLE);
  private readonly dayPlansState = signal<Loadable<readonly DayPlan[]>>(IDLE);
  private readonly draftState = signal<Readonly<Partial<Record<Weekday, readonly EntityId[]>>>>({});
  private readonly savingState = signal(false);
  private readonly nowState = signal<NowMarker | undefined>(undefined);

  readonly schedule: Signal<Loadable<Schedule>> = this.scheduleState.asReadonly();
  readonly dayPlans: Signal<Loadable<readonly DayPlan[]>> = this.dayPlansState.asReadonly();
  readonly saving: Signal<boolean> = this.savingState.asReadonly();
  readonly now: Signal<NowMarker | undefined> = this.nowState.asReadonly();

  readonly overview: Signal<Loadable<ScheduleOverview>> = computed(() => {
    const schedule = this.scheduleState();
    const dayPlans = this.dayPlansState();
    if (schedule.status === 'failed') {
      return schedule;
    }
    if (dayPlans.status === 'failed') {
      return dayPlans;
    }
    if (schedule.status === 'loaded' && dayPlans.status === 'loaded') {
      return { status: 'loaded', value: { schedule: schedule.value, dayPlans: dayPlans.value } };
    }
    return schedule.status === 'idle' ? IDLE : { status: 'loading' };
  });

  readonly assignments: Signal<readonly ScheduleDay[]> = computed(() => {
    const schedule = this.scheduleState();
    if (schedule.status !== 'loaded') {
      return [];
    }
    const draft = this.draftState();
    return WEEKDAYS.flatMap((weekday) =>
      (draft[weekday] ?? savedDayPlansFor(schedule.value, weekday)).map((dayPlanId) => ({
        weekday,
        dayPlanId,
      })),
    );
  });

  readonly dirty: Signal<boolean> = computed(() => {
    const schedule = this.scheduleState();
    if (schedule.status !== 'loaded') {
      return false;
    }
    const draft = this.draftState();
    return WEEKDAYS.some((weekday) => {
      const staged = draft[weekday];
      return staged !== undefined && !sameSet(staged, savedDayPlansFor(schedule.value, weekday));
    });
  });

  async open(): Promise<void> {
    const alreadyLoaded = this.scheduleState().status === 'loaded';
    if (!alreadyLoaded) {
      this.markLoading();
    }
    await this.loadForFirstDevice();
  }

  async reload(): Promise<void> {
    const schedule = this.scheduleState();
    if (schedule.status === 'loaded') {
      await this.loadSchedule(schedule.value.deviceId, false);
    }
  }

  async load(deviceId: EntityId): Promise<void> {
    this.markLoading();
    await this.loadSchedule(deviceId, true);
  }

  toggleDayPlan(weekday: Weekday, dayPlanId: EntityId): boolean {
    const current = this.plansOn(weekday);
    if (current.includes(dayPlanId)) {
      this.stage(
        weekday,
        current.filter((id) => id !== dayPlanId),
      );
      return true;
    }
    if (this.overlapsPlansOn(weekday, dayPlanId)) {
      this.toasts.showError(OVERLAPPING_DAY_PLANS_ERROR);
      return false;
    }
    this.stage(weekday, [...current, dayPlanId]);
    return true;
  }

  private plansOn(weekday: Weekday): readonly EntityId[] {
    return this.assignments()
      .filter((day) => day.weekday === weekday)
      .map((day) => day.dayPlanId);
  }

  private stage(weekday: Weekday, dayPlanIds: readonly EntityId[]): void {
    this.draftState.update((draft) => ({ ...draft, [weekday]: dayPlanIds }));
  }

  private overlapsPlansOn(weekday: Weekday, dayPlanId: EntityId): boolean {
    const dayPlans = this.dayPlansState();
    if (dayPlans.status !== 'loaded') {
      return false;
    }
    const candidate = dayPlans.value.find((plan) => plan.id === dayPlanId);
    const others = dayPlans.value.filter((plan) => this.plansOn(weekday).includes(plan.id));
    return candidate !== undefined && others.some((other) => plansOverlap(candidate, other));
  }

  dayPlanOfBlock(blockId: EntityId): DayPlan | undefined {
    const dayPlans = this.dayPlansState();
    return dayPlans.status === 'loaded'
      ? dayPlans.value.find((plan) => plan.blocks.some((block) => block.id === blockId))
      : undefined;
  }

  async saveAssignments(): Promise<boolean> {
    const schedule = this.scheduleState();
    if (schedule.status !== 'loaded' || this.savingState()) {
      return false;
    }
    this.savingState.set(true);
    const result = await this.repository.setDays(schedule.value.id, this.assignments());
    this.savingState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return false;
    }
    this.scheduleState.set({ status: 'loaded', value: result.value });
    this.draftState.set({});
    this.toasts.show({ kind: 'success', messageKey: 'scheduling.dayPlans.toasts.assignmentsSaved' });
    return true;
  }

  private markLoading(): void {
    this.scheduleState.set({ status: 'loading' });
    this.dayPlansState.set({ status: 'loading' });
  }

  private async loadForFirstDevice(): Promise<void> {
    await this.devicesFeature.load();
    const devices = this.devicesFeature.devices();
    if (devices.status === 'failed') {
      this.fail(devices.error);
      return;
    }
    const device = devices.status === 'loaded' ? pickDevice(devices.value) : undefined;
    if (device === undefined) {
      this.fail(NO_DEVICE_ERROR);
      return;
    }
    await this.loadSchedule(device.id, this.scheduleState().status !== 'loaded');
  }

  private async loadSchedule(deviceId: EntityId, showLoading: boolean): Promise<void> {
    if (showLoading) {
      this.markLoading();
    }
    const schedule = await this.repository.getForDevice(deviceId);
    if (!schedule.ok) {
      this.fail(schedule.error);
      return;
    }
    const summaries = await this.repository.listDayPlans(schedule.value.id);
    if (!summaries.ok) {
      this.fail(summaries.error);
      return;
    }
    const plans = await Promise.all(summaries.value.map((summary) => this.repository.getDayPlan(summary.id)));
    const failed = plans.find((plan) => !plan.ok);
    if (failed !== undefined) {
      this.fail(failed.error);
      return;
    }
    this.scheduleState.set({ status: 'loaded', value: schedule.value });
    this.dayPlansState.set({
      status: 'loaded',
      value: plans.flatMap((plan) => (plan.ok ? [plan.value] : [])),
    });
    this.draftState.set({});
    this.updateNow();
  }

  private updateNow(): void {
    const date = new Date(this.clock.now());
    this.nowState.set({ weekday: weekdayOfDate(date), minutes: minutesOfDate(date) });
  }

  private fail(error: MgmtError): void {
    this.scheduleState.set({ status: 'failed', error });
    this.dayPlansState.set({ status: 'failed', error });
    this.toasts.showError(error);
  }
}
