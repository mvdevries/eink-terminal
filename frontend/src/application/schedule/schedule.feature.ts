import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { DayPlan } from '../../domain/scheduling/day-plan';
import { Schedule, Weekday } from '../../domain/scheduling/schedule';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class ScheduleFeature {
  private readonly repository = inject(ScheduleRepository);
  private readonly scheduleState = signal<Loadable<Schedule>>(IDLE);
  private readonly dayPlansState = signal<Loadable<readonly DayPlan[]>>(IDLE);

  readonly schedule: Signal<Loadable<Schedule>> = this.scheduleState.asReadonly();
  readonly dayPlans: Signal<Loadable<readonly DayPlan[]>> = this.dayPlansState.asReadonly();

  load(deviceId: EntityId): Promise<void> {
    return notImplemented('ScheduleFeature.load', deviceId, this.repository);
  }

  assignDayPlan(weekday: Weekday, dayPlanId: EntityId): Promise<boolean> {
    return notImplemented('ScheduleFeature.assignDayPlan', weekday, dayPlanId);
  }
}
