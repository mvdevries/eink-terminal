import { formatBlockRange } from '../../../domain/scheduling/time-of-day';
import { EntityId } from '../../../domain/common/values';
import { DayPlan } from '../../../domain/scheduling/day-plan';
import { ScheduleDay, Weekday } from '../../../domain/scheduling/schedule';
import {
  countViews,
  fillOfBlockAt,
  sortDayPlansByWeekdayAndStart,
  sortedBlocks,
  spanOfBlock,
} from '../../../application/schedule/schedule-calculations';
import { DayStripBlock } from '../../design-system/day-strip/day-strip.component';

export interface DayPlanRow {
  readonly id: EntityId;
  readonly name: string;
  readonly blockCount: number;
  readonly viewCount: number;
  readonly strip: readonly DayStripBlock[];
  readonly used: boolean;
  readonly editBlockId: EntityId;
}

export const NEW_BLOCK_ROUTE_SEGMENT = 'new';

function stripOf(plan: DayPlan): readonly DayStripBlock[] {
  return sortedBlocks(plan.blocks).flatMap((block, index) => {
    const span = spanOfBlock(block);
    return span === undefined
      ? []
      : [
          {
            id: block.id,
            label: formatBlockRange(block.start, block.end),
            fill: fillOfBlockAt(index),
            ...span,
          },
        ];
  });
}

export function buildDayPlanRows(
  dayPlans: readonly DayPlan[],
  assignments: readonly ScheduleDay[],
): readonly DayPlanRow[] {
  return sortDayPlansByWeekdayAndStart(dayPlans, assignments).map((plan) => ({
    id: plan.id,
    name: plan.name,
    blockCount: plan.blocks.length,
    viewCount: countViews(plan),
    strip: stripOf(plan),
    used: assignments.some((day) => day.dayPlanId === plan.id),
    editBlockId: sortedBlocks(plan.blocks)[0]?.id ?? NEW_BLOCK_ROUTE_SEGMENT,
  }));
}

export function isAssigned(
  assignments: readonly ScheduleDay[],
  weekday: Weekday,
  dayPlanId: EntityId,
): boolean {
  return assignments.some((day) => day.weekday === weekday && day.dayPlanId === dayPlanId);
}
