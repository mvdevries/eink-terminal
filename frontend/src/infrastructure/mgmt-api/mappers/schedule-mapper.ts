import {
  Block,
  BlockInput,
  DayPlan,
  DayPlanSummary,
  Slide,
  SlideInput,
  SlideView,
  SlideViewInput,
} from '../../../domain/scheduling/day-plan';
import { Schedule, ScheduleDay } from '../../../domain/scheduling/schedule';
import { BlockRequest } from '../generated/models/block-request';
import { BlockResponse } from '../generated/models/block-response';
import { DayPlanResponse } from '../generated/models/day-plan-response';
import { DayPlanSummaryResponse } from '../generated/models/day-plan-summary-response';
import { ScheduleDayRequest } from '../generated/models/schedule-day-request';
import { ScheduleDayResponse } from '../generated/models/schedule-day-response';
import { ScheduleResponse } from '../generated/models/schedule-response';
import { SlideRequest } from '../generated/models/slide-request';
import { SlideResponse } from '../generated/models/slide-response';
import { SlideViewRequest } from '../generated/models/slide-view-request';
import { SlideViewResponse } from '../generated/models/slide-view-response';
import { toNullableJsonValue } from './json-value-mapper';

function toScheduleDay(response: ScheduleDayResponse): ScheduleDay {
  return { weekday: response.weekday, dayPlanId: response.dayPlanId };
}

export function toScheduleDayRequest(day: ScheduleDay): ScheduleDayRequest {
  return { weekday: day.weekday, dayPlanId: day.dayPlanId };
}

export function toSchedule(response: ScheduleResponse): Schedule {
  return { id: response.id, deviceId: response.deviceId, days: response.days.map(toScheduleDay) };
}

export function toDayPlanSummary(response: DayPlanSummaryResponse): DayPlanSummary {
  return { id: response.id, name: response.name, usedOn: response.usedOn };
}

function toSlideView(response: SlideViewResponse): SlideView {
  return {
    id: response.id,
    position: response.position,
    viewId: response.viewId,
    settings: toNullableJsonValue(response.settings),
  };
}

function toSlide(response: SlideResponse): Slide {
  return {
    id: response.id,
    order: response.order,
    layout: response.layout,
    views: response.views.map(toSlideView),
  };
}

function toBlock(response: BlockResponse): Block {
  return {
    id: response.id,
    start: response.start,
    end: response.end,
    intervalSeconds: response.intervalSeconds,
    order: response.order,
    rotation: response.rotation,
    slides: response.slides.map(toSlide),
  };
}

export function toDayPlan(response: DayPlanResponse): DayPlan {
  return { id: response.id, name: response.name, blocks: response.blocks.map(toBlock) };
}

export function toBlockRequest(block: BlockInput): BlockRequest {
  return {
    start: block.start,
    end: block.end,
    intervalSeconds: block.intervalSeconds,
    rotation: block.rotation,
  };
}

function toSlideViewRequest(view: SlideViewInput): SlideViewRequest {
  return { position: view.position, viewId: view.viewId, settings: view.settings };
}

export function toSlideRequest(slide: SlideInput): SlideRequest {
  return { layout: slide.layout, views: slide.views.map(toSlideViewRequest) };
}
