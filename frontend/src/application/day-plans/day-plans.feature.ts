import { Injectable, Signal, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { ScheduleFeature } from '../schedule/schedule.feature';
import { ToastsFeature } from '../toasts/toasts.feature';

const NAME_REQUIRED_ERROR: MgmtError = { kind: 'invalid', code: 'day_plan.empty_name' };
const DAY_PLAN_IN_USE_ERROR: MgmtError = { kind: 'conflict', code: 'day_plan.in_use' };
const NOT_LOADED_ERROR: MgmtError = { kind: 'unexpected', code: 'unexpected' };

@Injectable({ providedIn: 'root' })
export class DayPlansFeature {
  private readonly repository = inject(ScheduleRepository);
  private readonly scheduleFeature = inject(ScheduleFeature);
  private readonly toasts = inject(ToastsFeature);
  private readonly busyState = signal(false);
  private readonly errorState = signal<MgmtError | undefined>(undefined);

  readonly busy: Signal<boolean> = this.busyState.asReadonly();
  readonly error: Signal<MgmtError | undefined> = this.errorState.asReadonly();

  clearError(): void {
    this.errorState.set(undefined);
  }

  async create(name: string): Promise<EntityId | undefined> {
    const trimmed = name.trim();
    const schedule = this.scheduleFeature.schedule();
    if (trimmed === '') {
      this.errorState.set(NAME_REQUIRED_ERROR);
      return undefined;
    }
    if (schedule.status !== 'loaded') {
      this.errorState.set(NOT_LOADED_ERROR);
      return undefined;
    }
    const created = await this.run(() => this.repository.createDayPlan(schedule.value.id, trimmed));
    if (created === undefined) {
      return undefined;
    }
    await this.scheduleFeature.reload();
    this.toasts.show({ kind: 'success', messageKey: 'scheduling.dayPlans.toasts.created' });
    return created.value.id;
  }

  async rename(dayPlanId: EntityId, name: string): Promise<boolean> {
    const trimmed = name.trim();
    if (trimmed === '') {
      this.errorState.set(NAME_REQUIRED_ERROR);
      return false;
    }
    const renamed = await this.run(() => this.repository.renameDayPlan(dayPlanId, trimmed));
    if (renamed === undefined) {
      return false;
    }
    await this.scheduleFeature.reload();
    this.toasts.show({ kind: 'success', messageKey: 'scheduling.dayPlans.toasts.renamed' });
    return true;
  }

  async remove(dayPlanId: EntityId): Promise<boolean> {
    const inUse = this.scheduleFeature.assignments().some((day) => day.dayPlanId === dayPlanId);
    if (inUse) {
      this.errorState.set(DAY_PLAN_IN_USE_ERROR);
      return false;
    }
    const removed = await this.run(() => this.repository.deleteDayPlan(dayPlanId));
    if (removed === undefined) {
      return false;
    }
    await this.scheduleFeature.reload();
    this.toasts.show({ kind: 'success', messageKey: 'scheduling.dayPlans.toasts.removed' });
    return true;
  }

  private async run<Value>(
    action: () => Promise<Result<Value>>,
  ): Promise<{ readonly value: Value } | undefined> {
    if (this.busyState()) {
      return undefined;
    }
    this.busyState.set(true);
    this.errorState.set(undefined);
    const result = await action();
    this.busyState.set(false);
    if (!result.ok) {
      this.errorState.set(result.error);
      return undefined;
    }
    return { value: result.value };
  }
}
