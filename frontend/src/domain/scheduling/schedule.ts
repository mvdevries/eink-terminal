import { EntityId } from '../common/values';

export type Weekday = 'monday' | 'tuesday' | 'wednesday' | 'thursday' | 'friday' | 'saturday' | 'sunday';

export const WEEKDAYS: readonly Weekday[] = [
  'monday',
  'tuesday',
  'wednesday',
  'thursday',
  'friday',
  'saturday',
  'sunday',
];

export interface ScheduleDay {
  readonly weekday: Weekday;
  readonly dayPlanId: EntityId;
}

export interface Schedule {
  readonly id: EntityId;
  readonly deviceId: EntityId;
  readonly days: readonly ScheduleDay[];
}
