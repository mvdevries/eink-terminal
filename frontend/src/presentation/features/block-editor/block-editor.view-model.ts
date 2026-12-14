import { formatBlockRange } from '../../../domain/scheduling/time-of-day';
import { ViewOption } from '../../../application/block-editor/view-catalog';
import { EntityId } from '../../../domain/common/values';
import { Block, BlockInput, DayPlan, Slide } from '../../../domain/scheduling/day-plan';
import {
  fillOfBlockAt,
  normalizeTime,
  sortedBlocks,
  spanOfBlock,
} from '../../../application/schedule/schedule-calculations';
import {
  DAY_STRIP_TONES,
  DayStripBlock,
  DayStripSegment,
  DayStripTone,
} from '../../design-system/day-strip/day-strip.component';

export interface SlideRowModel {
  readonly id: EntityId;
  readonly position: number;
  readonly layout: Slide['layout'];
  readonly viewNames: readonly string[];
  readonly sources: readonly string[];
  readonly imageUrl: string | undefined;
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
  previews: ReadonlyMap<EntityId, string> = new Map(),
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
      imageUrl: slide.views.map((view) => previews.get(view.viewId)).find((url) => url !== undefined),
      first: index === 0,
      last: index === slides.length - 1,
    };
  });
}

const MAX_SEGMENTS_PER_BLOCK = 480;

export function toneOfSlide(position: number): DayStripTone {
  return ((position - 1) % DAY_STRIP_TONES) as DayStripTone;
}

export function rotationSegments(
  block: Block,
  span: { readonly startMinutes: number; readonly endMinutes: number },
  slideLabel: (position: number) => string,
): readonly DayStripSegment[] {
  const slideCount = block.slides.length;
  const interval = block.intervalSeconds / 60;
  if (slideCount === 0 || interval <= 0) {
    return [];
  }
  const count = Math.ceil((span.endMinutes - span.startMinutes) / interval);
  if (count > MAX_SEGMENTS_PER_BLOCK) {
    return [];
  }
  return Array.from({ length: count }, (_, index) => {
    const position = (index % slideCount) + 1;
    const startMinutes = span.startMinutes + index * interval;
    return {
      startMinutes,
      endMinutes: Math.min(span.endMinutes, startMinutes + interval),
      tone: toneOfSlide(position),
      label: slideLabel(position),
    };
  });
}

export function buildStrip(
  dayPlan: DayPlan,
  currentBlockId: EntityId | undefined,
  slideLabel: (position: number) => string = String,
): readonly DayStripBlock[] {
  return sortedBlocks(dayPlan.blocks).flatMap((block, index) => {
    const span = spanOfBlock(block);
    const fill = block.id === currentBlockId ? 'night' : fillOfBlockAt(index);
    return span === undefined
      ? []
      : [
          {
            id: block.id,
            label: formatBlockRange(block.start, block.end),
            fill,
            ...span,
            segments: rotationSegments(block, span, slideLabel),
          },
        ];
  });
}

export function blockChanged(block: Block, input: BlockInput): boolean {
  return (
    normalizeTime(block.start) !== normalizeTime(input.start) ||
    normalizeTime(block.end) !== normalizeTime(input.end) ||
    block.intervalSeconds !== input.intervalSeconds ||
    block.rotation !== input.rotation
  );
}
