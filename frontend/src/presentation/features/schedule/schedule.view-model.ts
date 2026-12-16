import { formatBlockRange, formatTimeOfDay } from '../../../domain/scheduling/time-of-day';
import { EntityId } from '../../../domain/common/values';
import { DayPlan } from '../../../domain/scheduling/day-plan';
import { ScheduleDay, WEEKDAYS, Weekday } from '../../../domain/scheduling/schedule';
import {
  BlockFillKind,
  fillOfBlockAt,
  intervalMinutesOfBlock,
  sortDayPlansByWeekdayAndStart,
  sortedBlocks,
  spanOfBlock,
} from '../../../application/schedule/schedule-calculations';
import { NowMarker } from '../../../application/schedule/schedule.feature';
import { WindowClass } from '../../layout/breakpoint.service';

export const GRID_START_MINUTES = 0;
export const GRID_END_MINUTES = 24 * 60;
export const GRID_HOUR_STEP = 2;

const GRID_SPAN_MINUTES = GRID_END_MINUTES - GRID_START_MINUTES;
const PERCENT = 100;

export interface PositionedBlock {
  readonly id: EntityId;
  readonly dayPlanId: EntityId;
  readonly label: string;
  readonly planName: string;
  readonly appCount: number;
  readonly intervalMinutes: number;
  readonly fill: BlockFillKind;
  readonly startPercent: number;
  readonly sizePercent: number;
}

export interface DayColumn {
  readonly weekday: Weekday;
  readonly dayPlanId: EntityId;
  readonly blocks: readonly PositionedBlock[];
  readonly today: boolean;
  readonly nowPercent: number | undefined;
}

export interface PlanChip {
  readonly id: EntityId;
  readonly name: string;
  readonly weekdays: readonly Weekday[];
}

export interface HourLabel {
  readonly text: string;
  readonly percent: number;
}

function percentOfGrid(minutes: number): number {
  const clamped = Math.min(Math.max(minutes, GRID_START_MINUTES), GRID_END_MINUTES);
  return ((clamped - GRID_START_MINUTES) / GRID_SPAN_MINUTES) * PERCENT;
}

function positionBlocks(plan: DayPlan): readonly PositionedBlock[] {
  return sortedBlocks(plan.blocks).flatMap((block, index) => {
    const span = spanOfBlock(block);
    if (span === undefined || span.endMinutes <= GRID_START_MINUTES) {
      return [];
    }
    const startPercent = percentOfGrid(span.startMinutes);
    return [
      {
        id: block.id,
        dayPlanId: plan.id,
        label: formatBlockRange(block.start, block.end),
        planName: plan.name,
        appCount: block.slides.reduce((total, slide) => total + slide.views.length, 0),
        intervalMinutes: intervalMinutesOfBlock(block),
        fill: fillOfBlockAt(index),
        startPercent,
        sizePercent: percentOfGrid(span.endMinutes) - startPercent,
      },
    ];
  });
}

export function nowLinePercent(now: NowMarker | undefined): number | undefined {
  if (now === undefined || now.minutes < GRID_START_MINUTES || now.minutes > GRID_END_MINUTES) {
    return undefined;
  }
  return percentOfGrid(now.minutes);
}

export function nowTimeLabel(now: NowMarker | undefined): string | undefined {
  if (now === undefined || nowLinePercent(now) === undefined) {
    return undefined;
  }
  const hours = Math.floor(now.minutes / 60) % 24;
  const minutes = now.minutes % 60;
  return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}`;
}

function firstStartMinutes(plan: DayPlan): number {
  const starts = plan.blocks.map((block) => spanOfBlock(block)?.startMinutes ?? GRID_END_MINUTES);
  return Math.min(GRID_END_MINUTES, ...starts);
}

function sortedByStart(blocks: readonly PositionedBlock[]): readonly PositionedBlock[] {
  return [...blocks].sort((first, second) => first.startPercent - second.startPercent);
}

function fillsInWeekOrder(columns: readonly (readonly PositionedBlock[])[]): ReadonlyMap<EntityId, number> {
  const fills = new Map<EntityId, number>();
  for (const block of columns.flat()) {
    if (!fills.has(block.id)) {
      fills.set(block.id, fills.size);
    }
  }
  return fills;
}

export function buildDayColumns(
  dayPlans: readonly DayPlan[],
  assignments: readonly ScheduleDay[],
  now: NowMarker | undefined,
): readonly DayColumn[] {
  const plansPerDay = WEEKDAYS.map((weekday) =>
    assignments
      .filter((day) => day.weekday === weekday)
      .map((day) => dayPlans.find((candidate) => candidate.id === day.dayPlanId))
      .filter((plan): plan is DayPlan => plan !== undefined)
      .sort((first, second) => firstStartMinutes(first) - firstStartMinutes(second)),
  );
  const blocksPerDay = plansPerDay.map((plans) =>
    sortedByStart(plans.flatMap((plan) => positionBlocks(plan))),
  );
  const fills = fillsInWeekOrder(blocksPerDay);
  return WEEKDAYS.map((weekday, index) => ({
    weekday,
    dayPlanId: plansPerDay[index]?.[0]?.id ?? '',
    blocks: (blocksPerDay[index] ?? []).map((block) => ({
      ...block,
      fill: fillOfBlockAt(fills.get(block.id) ?? 0),
    })),
    today: now?.weekday === weekday,
    nowPercent: nowLinePercent(now),
  }));
}

export function buildPlanChips(
  dayPlans: readonly DayPlan[],
  assignments: readonly ScheduleDay[],
): readonly PlanChip[] {
  return sortDayPlansByWeekdayAndStart(dayPlans, assignments).map((plan) => ({
    id: plan.id,
    name: plan.name,
    weekdays: WEEKDAYS.filter((weekday) =>
      assignments.some((day) => day.dayPlanId === plan.id && day.weekday === weekday),
    ),
  }));
}

export function buildHourLabels(): readonly HourLabel[] {
  const labels: HourLabel[] = [];
  for (let minutes = GRID_START_MINUTES; minutes <= GRID_END_MINUTES; minutes += GRID_HOUR_STEP * 60) {
    labels.push({ text: formatTimeOfDay(minutes), percent: percentOfGrid(minutes) });
  }
  return labels;
}

export interface DayTab {
  readonly index: number;
  readonly weekday: Weekday;
  readonly visible: boolean;
  readonly today: boolean;
}

const VISIBLE_DAYS: Readonly<Record<WindowClass, number>> = {
  compact: 1,
  medium: 3,
  expanded: WEEKDAYS.length,
};

export function visibleDayCount(windowClass: WindowClass): number {
  return VISIBLE_DAYS[windowClass];
}

export function todayColumnIndex(columns: readonly DayColumn[]): number {
  return Math.max(
    columns.findIndex((column) => column.today),
    0,
  );
}

export function firstVisibleDayIndex(selectedIndex: number, count: number): number {
  return Math.min(Math.max(selectedIndex, 0), Math.max(WEEKDAYS.length - count, 0));
}

export function buildDayTabs(
  columns: readonly DayColumn[],
  firstVisible: number,
  count: number,
): readonly DayTab[] {
  return columns.map((column, index) => ({
    index,
    weekday: column.weekday,
    visible: index >= firstVisible && index < firstVisible + count,
    today: column.today,
  }));
}
