import { Result } from '../common/result';
import { EntityId } from '../common/values';
import { BlockInput, DayPlan, DayPlanSummary, SlideInput } from '../scheduling/day-plan';
import { Schedule, ScheduleDay } from '../scheduling/schedule';

export abstract class ScheduleRepository {
  abstract getForDevice(deviceId: EntityId): Promise<Result<Schedule>>;
  abstract setDays(scheduleId: EntityId, days: readonly ScheduleDay[]): Promise<Result<Schedule>>;
  abstract listDayPlans(scheduleId: EntityId): Promise<Result<readonly DayPlanSummary[]>>;
  abstract createDayPlan(scheduleId: EntityId, name: string): Promise<Result<DayPlan>>;
  abstract getDayPlan(dayPlanId: EntityId): Promise<Result<DayPlan>>;
  abstract renameDayPlan(dayPlanId: EntityId, name: string): Promise<Result<DayPlan>>;
  abstract deleteDayPlan(dayPlanId: EntityId): Promise<Result<void>>;
  abstract addBlock(dayPlanId: EntityId, block: BlockInput): Promise<Result<DayPlan>>;
  abstract updateBlock(dayPlanId: EntityId, blockId: EntityId, block: BlockInput): Promise<Result<DayPlan>>;
  abstract deleteBlock(dayPlanId: EntityId, blockId: EntityId): Promise<Result<DayPlan>>;
  abstract addSlide(dayPlanId: EntityId, blockId: EntityId, slide: SlideInput): Promise<Result<DayPlan>>;
  abstract updateSlide(
    dayPlanId: EntityId,
    blockId: EntityId,
    slideId: EntityId,
    slide: SlideInput,
  ): Promise<Result<DayPlan>>;
  abstract deleteSlide(dayPlanId: EntityId, blockId: EntityId, slideId: EntityId): Promise<Result<DayPlan>>;
  abstract reorderSlides(
    dayPlanId: EntityId,
    blockId: EntityId,
    slideIds: readonly EntityId[],
  ): Promise<Result<DayPlan>>;
}
