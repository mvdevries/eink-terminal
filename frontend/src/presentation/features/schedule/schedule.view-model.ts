import { formatBlockRange } from '../../../domain/scheduling/time-of-day';
import { EntityId } from '../../../domain/common/values';
import { DayPlan } from '../../../domain/scheduling/day-plan';
import { ScheduleDay, WEEKDAYS, Weekday } from '../../../domain/scheduling/schedule';
import {
  BlockFillKind,
  fillOfBlock,
  intervalMinutesOfBlock,
  sortedBlocks,
  spanOfBlock,
} from '../../../application/schedule/schedule-calculations';
import { NowMarker } from '../../../application/schedule/schedule.feature';

export const GRID_START_MINUTES = 0;
export const GRID_END_MINUTES = 24 * 60;
export const GRID_HOUR_STEP = 2;

const GRID_SPAN_MINUTES = GRID_END_MINUTES - GRID_START_MINUTES;
const PERCENT = 100;

export interface PositionedBlock {
  readonly id: EntityId;
  readonly dayPlanId: EntityId;
  readonly label: string;
  readonly slideCount: number;
  readonly intervalMinutes: number;
  readonly fill: BlockFillKind;
  readonly startPercent: number;
  readonly sizePercent: number;
}

export interface DayColumn {
  readonly weekday: Weekday;
  readonly dayPlanId: EntityId;
  readonly planName: string;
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
  return sortedBlocks(plan.blocks).flatMap((block) => {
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
        slideCount: block.slides.length,
        intervalMinutes: intervalMinutesOfBlock(block),
        fill: fillOfBlock(block),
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

export function buildDayColumns(
  dayPlans: readonly DayPlan[],
  assignments: readonly ScheduleDay[],
  now: NowMarker | undefined,
): readonly DayColumn[] {
  return WEEKDAYS.map((weekday) => {
    const plans = assignments
      .filter((day) => day.weekday === weekday)
      .map((day) => dayPlans.find((candidate) => candidate.id === day.dayPlanId))
      .filter((plan): plan is DayPlan => plan !== undefined);
    return {
      weekday,
      dayPlanId: plans[0]?.id ?? '',
      planName: plans.map((plan) => plan.name).join(' + '),
      blocks: plans.flatMap((plan) => positionBlocks(plan)),
      today: now?.weekday === weekday,
      nowPercent: nowLinePercent(now),
    };
  });
}

export function buildPlanChips(
  dayPlans: readonly DayPlan[],
  assignments: readonly ScheduleDay[],
): readonly PlanChip[] {
  return dayPlans.map((plan) => ({
    id: plan.id,
    name: plan.name,
    weekdays: assignments.filter((day) => day.dayPlanId === plan.id).map((day) => day.weekday),
  }));
}

export function buildHourLabels(): readonly HourLabel[] {
  const labels: HourLabel[] = [];
  for (let minutes = GRID_START_MINUTES; minutes <= GRID_END_MINUTES; minutes += GRID_HOUR_STEP * 60) {
    const hour = String(minutes / 60).padStart(2, '0');
    labels.push({ text: `${hour}:00`, percent: percentOfGrid(minutes) });
  }
  return labels;
}
