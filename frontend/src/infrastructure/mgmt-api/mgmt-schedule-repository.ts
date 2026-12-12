import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { BlockInput, DayPlan, DayPlanSummary, SlideInput } from '../../domain/scheduling/day-plan';
import { Schedule, ScheduleDay } from '../../domain/scheduling/schedule';
import { Api } from './generated/api';
import { addBlock } from './generated/fn/scheduling/add-block';
import { addSlide } from './generated/fn/scheduling/add-slide';
import { createDayPlan } from './generated/fn/scheduling/create-day-plan';
import { deleteBlock } from './generated/fn/scheduling/delete-block';
import { deleteDayPlan } from './generated/fn/scheduling/delete-day-plan';
import { deleteSlide } from './generated/fn/scheduling/delete-slide';
import { getDayPlan } from './generated/fn/scheduling/get-day-plan';
import { getDayPlans } from './generated/fn/scheduling/get-day-plans';
import { getSchedule } from './generated/fn/scheduling/get-schedule';
import { renameDayPlan } from './generated/fn/scheduling/rename-day-plan';
import { reorderSlides } from './generated/fn/scheduling/reorder-slides';
import { setScheduleDays } from './generated/fn/scheduling/set-schedule-days';
import { updateBlock } from './generated/fn/scheduling/update-block';
import { updateSlide } from './generated/fn/scheduling/update-slide';
import {
  toBlockRequest,
  toDayPlan,
  toDayPlanSummary,
  toSchedule,
  toScheduleDayRequest,
  toSlideRequest,
} from './mappers/schedule-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtScheduleRepository extends ScheduleRepository {
  private readonly api = inject(Api);

  getForDevice(deviceId: EntityId): Promise<Result<Schedule>> {
    return toResult(async () => toSchedule(await this.api.invoke(getSchedule, { deviceId })));
  }

  setDays(scheduleId: EntityId, days: readonly ScheduleDay[]): Promise<Result<Schedule>> {
    const body = { days: days.map(toScheduleDayRequest) };
    return toResult(async () => toSchedule(await this.api.invoke(setScheduleDays, { id: scheduleId, body })));
  }

  listDayPlans(scheduleId: EntityId): Promise<Result<readonly DayPlanSummary[]>> {
    return toResult(async () =>
      (await this.api.invoke(getDayPlans, { id: scheduleId })).map(toDayPlanSummary),
    );
  }

  createDayPlan(scheduleId: EntityId, name: string): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(await this.api.invoke(createDayPlan, { id: scheduleId, body: { name } })),
    );
  }

  getDayPlan(dayPlanId: EntityId): Promise<Result<DayPlan>> {
    return toResult(async () => toDayPlan(await this.api.invoke(getDayPlan, { id: dayPlanId })));
  }

  renameDayPlan(dayPlanId: EntityId, name: string): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(await this.api.invoke(renameDayPlan, { id: dayPlanId, body: { name } })),
    );
  }

  deleteDayPlan(dayPlanId: EntityId): Promise<Result<void>> {
    return toResult(() => this.api.invoke(deleteDayPlan, { id: dayPlanId }));
  }

  addBlock(dayPlanId: EntityId, block: BlockInput): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(await this.api.invoke(addBlock, { id: dayPlanId, body: toBlockRequest(block) })),
    );
  }

  updateBlock(dayPlanId: EntityId, blockId: EntityId, block: BlockInput): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(await this.api.invoke(updateBlock, { id: dayPlanId, blockId, body: toBlockRequest(block) })),
    );
  }

  deleteBlock(dayPlanId: EntityId, blockId: EntityId): Promise<Result<DayPlan>> {
    return toResult(async () => toDayPlan(await this.api.invoke(deleteBlock, { id: dayPlanId, blockId })));
  }

  addSlide(dayPlanId: EntityId, blockId: EntityId, slide: SlideInput): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(await this.api.invoke(addSlide, { id: dayPlanId, blockId, body: toSlideRequest(slide) })),
    );
  }

  updateSlide(
    dayPlanId: EntityId,
    blockId: EntityId,
    slideId: EntityId,
    slide: SlideInput,
  ): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(
        await this.api.invoke(updateSlide, { id: dayPlanId, blockId, slideId, body: toSlideRequest(slide) }),
      ),
    );
  }

  deleteSlide(dayPlanId: EntityId, blockId: EntityId, slideId: EntityId): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(await this.api.invoke(deleteSlide, { id: dayPlanId, blockId, slideId })),
    );
  }

  reorderSlides(
    dayPlanId: EntityId,
    blockId: EntityId,
    slideIds: readonly EntityId[],
  ): Promise<Result<DayPlan>> {
    return toResult(async () =>
      toDayPlan(
        await this.api.invoke(reorderSlides, { id: dayPlanId, blockId, body: { ids: [...slideIds] } }),
      ),
    );
  }
}
