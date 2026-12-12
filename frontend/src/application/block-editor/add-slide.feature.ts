import { Injectable, Signal, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId, JsonValue } from '../../domain/common/values';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { Layout, SlideInput, SlideViewInput, ViewPosition } from '../../domain/scheduling/day-plan';
import { ToastsFeature } from '../toasts/toasts.feature';
import { ViewOption } from './view-catalog';

export interface SlidePlacement {
  readonly viewId: EntityId | undefined;
  readonly settings: Readonly<Record<string, string>>;
}

export interface SlideDraft {
  readonly layout: Layout;
  readonly placements: Readonly<Partial<Record<ViewPosition, SlidePlacement>>>;
}

const MISSING_VIEW_ERROR: MgmtError = { kind: 'invalid', code: 'view_required' };

export function positionsOf(layout: Layout): readonly ViewPosition[] {
  return layout === 'full' ? ['full'] : ['left', 'right'];
}

export function templateOf(layout: Layout): 'full' | 'half' {
  return layout === 'full' ? 'full' : 'half';
}

export function viewsForLayout(options: readonly ViewOption[], layout: Layout): readonly ViewOption[] {
  return options.filter((option) => option.template === templateOf(layout));
}

function settingValue(option: ViewOption, key: string, text: string): JsonValue {
  const type = option.settingsSchema.find((field) => field.key === key)?.type;
  if (type === 'number') {
    return Number(text);
  }
  return type === 'boolean' ? text === 'true' : text;
}

export function settingsOf(
  option: ViewOption | undefined,
  values: Readonly<Record<string, string>>,
): JsonValue | null {
  if (option === undefined) {
    return null;
  }
  const filled = Object.entries(values).filter(([, text]) => text.trim() !== '');
  if (filled.length === 0) {
    return null;
  }
  return Object.fromEntries(filled.map(([key, text]) => [key, settingValue(option, key, text.trim())]));
}

export function slideInputOf(draft: SlideDraft, options: readonly ViewOption[]): SlideInput | undefined {
  const views: SlideViewInput[] = [];
  for (const position of positionsOf(draft.layout)) {
    const placement = draft.placements[position];
    const option = options.find((candidate) => candidate.viewId === placement?.viewId);
    if (placement === undefined || option === undefined) {
      return undefined;
    }
    views.push({ position, viewId: option.viewId, settings: settingsOf(option, placement.settings) });
  }
  return { layout: draft.layout, views };
}

@Injectable({ providedIn: 'root' })
export class AddSlideFeature {
  private readonly repository = inject(ScheduleRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly busyState = signal(false);
  private readonly errorState = signal<MgmtError | undefined>(undefined);

  readonly busy: Signal<boolean> = this.busyState.asReadonly();
  readonly error: Signal<MgmtError | undefined> = this.errorState.asReadonly();

  clearError(): void {
    this.errorState.set(undefined);
  }

  async add(
    dayPlanId: EntityId,
    blockId: EntityId,
    draft: SlideDraft,
    options: readonly ViewOption[],
  ): Promise<boolean> {
    const input = slideInputOf(draft, options);
    if (input === undefined) {
      this.errorState.set(MISSING_VIEW_ERROR);
      return false;
    }
    if (this.busyState()) {
      return false;
    }
    this.busyState.set(true);
    this.errorState.set(undefined);
    const result = await this.repository.addSlide(dayPlanId, blockId, input);
    this.busyState.set(false);
    if (!result.ok) {
      this.errorState.set(result.error);
      return false;
    }
    this.toasts.show({ kind: 'success', messageKey: 'scheduling.addSlide.toasts.added' });
    return true;
  }
}
