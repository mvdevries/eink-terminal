import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { DayPlanSummary } from '../../domain/scheduling/day-plan';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class DayPlansFeature {
  private readonly repository = inject(ScheduleRepository);
  private readonly dayPlansState = signal<Loadable<readonly DayPlanSummary[]>>(IDLE);

  readonly dayPlans: Signal<Loadable<readonly DayPlanSummary[]>> = this.dayPlansState.asReadonly();

  load(scheduleId: EntityId): Promise<void> {
    return notImplemented('DayPlansFeature.load', scheduleId, this.repository);
  }

  create(name: string): Promise<EntityId | undefined> {
    return notImplemented('DayPlansFeature.create', name);
  }

  rename(dayPlanId: EntityId, name: string): Promise<boolean> {
    return notImplemented('DayPlansFeature.rename', dayPlanId, name);
  }

  remove(dayPlanId: EntityId): Promise<boolean> {
    return notImplemented('DayPlansFeature.remove', dayPlanId);
  }
}
