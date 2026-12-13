import { formatBlockRange } from '../../../domain/scheduling/time-of-day';
import { ViewOption } from '../../../application/block-editor/view-catalog';
import { EntityId } from '../../../domain/common/values';
import { Block, DayPlan, Slide } from '../../../domain/scheduling/day-plan';
import { fillOfBlock, sortedBlocks, spanOfBlock } from '../../../application/schedule/schedule-calculations';
import { DayStripBlock } from '../../design-system/day-strip/day-strip.component';

export interface SlideRowModel {
  readonly id: EntityId;
  readonly position: number;
  readonly layout: Slide['layout'];
  readonly viewNames: readonly string[];
  readonly sources: readonly string[];
  readonly first: boolean;
  readonly last: boolean;
}

export const NEW_BLOCK_SEGMENT = 'new';

export const DEFAULT_BLOCK_START = '08:00';
export const DEFAULT_BLOCK_END = '09:00';
export const DEFAULT_INTERVAL_MINUTES = 5;

const BASE_INTERVAL_MINUTES: readonly number[] = [1, 2, 5, 10, 15, 30, 60];

export function intervalChoices(currentMinutes: number): readonly number[] {
  return BASE_INTERVAL_MINUTES.includes(currentMinutes)
    ? BASE_INTERVAL_MINUTES
    : [...BASE_INTERVAL_MINUTES, currentMinutes].sort((first, second) => first - second);
}

export function buildSlideRows(
  block: Block | undefined,
  options: readonly ViewOption[],
): readonly SlideRowModel[] {
  const slides = [...(block?.slides ?? [])].sort((first, second) => first.order - second.order);
  return slides.map((slide, index) => {
    const views = slide.views.map((view) => options.find((option) => option.viewId === view.viewId));
    return {
      id: slide.id,
      position: index + 1,
      layout: slide.layout,
      viewNames: views.map((option) => option?.viewName ?? ''),
      sources: views.map((option) => (option === undefined ? '' : `${option.appSlug} · ${option.template}`)),
      first: index === 0,
      last: index === slides.length - 1,
    };
  });
}

export function buildStrip(dayPlan: DayPlan, currentBlockId: EntityId | undefined): readonly DayStripBlock[] {
  return sortedBlocks(dayPlan.blocks).flatMap((block) => {
    const span = spanOfBlock(block);
    const fill = block.id === currentBlockId ? 'night' : fillOfBlock(block);
    return span === undefined
      ? []
      : [{ id: block.id, label: formatBlockRange(block.start, block.end), fill, ...span }];
  });
}
