import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { BlockInput, DayPlan, DayPlanSummary, SlideInput } from '../../domain/scheduling/day-plan';
import { Schedule, ScheduleDay } from '../../domain/scheduling/schedule';
import { Api } from './generated/api';

@Injectable()
export class MgmtScheduleRepository extends ScheduleRepository {
  private readonly api = inject(Api);

  getForDevice(deviceId: EntityId): Promise<Result<Schedule>> {
    return notImplemented('MgmtScheduleRepository.getForDevice', this.api, deviceId);
  }

  setDays(scheduleId: EntityId, days: readonly ScheduleDay[]): Promise<Result<Schedule>> {
    return notImplemented('MgmtScheduleRepository.setDays', this.api, scheduleId, days);
  }

  listDayPlans(scheduleId: EntityId): Promise<Result<readonly DayPlanSummary[]>> {
    return notImplemented('MgmtScheduleRepository.listDayPlans', this.api, scheduleId);
  }

  createDayPlan(scheduleId: EntityId, name: string): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.createDayPlan', this.api, scheduleId, name);
  }

  getDayPlan(dayPlanId: EntityId): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.getDayPlan', this.api, dayPlanId);
  }

  renameDayPlan(dayPlanId: EntityId, name: string): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.renameDayPlan', this.api, dayPlanId, name);
  }

  deleteDayPlan(dayPlanId: EntityId): Promise<Result<void>> {
    return notImplemented('MgmtScheduleRepository.deleteDayPlan', this.api, dayPlanId);
  }

  addBlock(dayPlanId: EntityId, block: BlockInput): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.addBlock', this.api, dayPlanId, block);
  }

  updateBlock(dayPlanId: EntityId, blockId: EntityId, block: BlockInput): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.updateBlock', this.api, dayPlanId, blockId, block);
  }

  deleteBlock(dayPlanId: EntityId, blockId: EntityId): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.deleteBlock', this.api, dayPlanId, blockId);
  }

  addSlide(dayPlanId: EntityId, blockId: EntityId, slide: SlideInput): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.addSlide', this.api, dayPlanId, blockId, slide);
  }

  updateSlide(
    dayPlanId: EntityId,
    blockId: EntityId,
    slideId: EntityId,
    slide: SlideInput,
  ): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.updateSlide', this.api, dayPlanId, blockId, slideId, slide);
  }

  deleteSlide(dayPlanId: EntityId, blockId: EntityId, slideId: EntityId): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.deleteSlide', this.api, dayPlanId, blockId, slideId);
  }

  reorderSlides(
    dayPlanId: EntityId,
    blockId: EntityId,
    slideIds: readonly EntityId[],
  ): Promise<Result<DayPlan>> {
    return notImplemented('MgmtScheduleRepository.reorderSlides', this.api, dayPlanId, blockId, slideIds);
  }
}
