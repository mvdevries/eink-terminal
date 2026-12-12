import { Injectable, Signal, computed, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { Block, BlockInput, DayPlan } from '../../domain/scheduling/day-plan';
import { IDLE, Loadable } from '../loadable';
import { BlockValidation, isValidBlock, validateBlock } from '../schedule/schedule-calculations';
import { ToastsFeature } from '../toasts/toasts.feature';

export type SlideMove = 'earlier' | 'later';

const INVALID_BLOCK_ERROR: MgmtError = { kind: 'invalid', code: 'block.invalid_time_range' };
const NO_BLOCK_ERROR: MgmtError = { kind: 'notFound', code: 'notFound' };

@Injectable({ providedIn: 'root' })
export class BlockEditorFeature {
  private readonly repository = inject(ScheduleRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly dayPlanState = signal<Loadable<DayPlan>>(IDLE);
  private readonly blockIdState = signal<EntityId | undefined>(undefined);
  private readonly busyState = signal(false);
  private readonly errorState = signal<MgmtError | undefined>(undefined);

  readonly dayPlan: Signal<Loadable<DayPlan>> = this.dayPlanState.asReadonly();
  readonly busy: Signal<boolean> = this.busyState.asReadonly();
  readonly error: Signal<MgmtError | undefined> = this.errorState.asReadonly();

  readonly block: Signal<Block | undefined> = computed(() => {
    const dayPlan = this.dayPlanState();
    const blockId = this.blockIdState();
    return dayPlan.status === 'loaded'
      ? dayPlan.value.blocks.find((block) => block.id === blockId)
      : undefined;
  });

  readonly otherBlocks: Signal<readonly Block[]> = computed(() => {
    const dayPlan = this.dayPlanState();
    const blockId = this.blockIdState();
    return dayPlan.status === 'loaded' ? dayPlan.value.blocks.filter((block) => block.id !== blockId) : [];
  });

  async load(dayPlanId: EntityId, blockId: EntityId | undefined): Promise<void> {
    this.blockIdState.set(blockId);
    this.errorState.set(undefined);
    if (this.dayPlanState().status !== 'loaded') {
      this.dayPlanState.set({ status: 'loading' });
    }
    const result = await this.repository.getDayPlan(dayPlanId);
    this.dayPlanState.set(
      result.ok ? { status: 'loaded', value: result.value } : { status: 'failed', error: result.error },
    );
  }

  validate(input: BlockInput): BlockValidation {
    return validateBlock(input, this.otherBlocks());
  }

  clearError(): void {
    this.errorState.set(undefined);
  }

  async saveBlock(input: BlockInput): Promise<EntityId | undefined> {
    const dayPlan = this.loadedDayPlan();
    if (dayPlan === undefined) {
      return undefined;
    }
    if (!isValidBlock(this.validate(input))) {
      this.errorState.set(INVALID_BLOCK_ERROR);
      return undefined;
    }
    const blockId = this.blockIdState();
    const updated = await this.run(() =>
      blockId === undefined
        ? this.repository.addBlock(dayPlan.id, input)
        : this.repository.updateBlock(dayPlan.id, blockId, input),
    );
    if (updated === undefined) {
      return undefined;
    }
    this.toasts.show({ kind: 'success', messageKey: 'scheduling.block.toasts.saved' });
    return blockId ?? this.newBlockId(dayPlan, updated);
  }

  async deleteBlock(): Promise<boolean> {
    const dayPlan = this.loadedDayPlan();
    const blockId = this.blockIdState();
    if (dayPlan === undefined || blockId === undefined) {
      this.errorState.set(NO_BLOCK_ERROR);
      return false;
    }
    const updated = await this.run(() => this.repository.deleteBlock(dayPlan.id, blockId));
    if (updated === undefined) {
      return false;
    }
    this.toasts.show({ kind: 'success', messageKey: 'scheduling.block.toasts.deleted' });
    return true;
  }

  async deleteSlide(slideId: EntityId): Promise<boolean> {
    const dayPlan = this.loadedDayPlan();
    const blockId = this.blockIdState();
    if (dayPlan === undefined || blockId === undefined) {
      return false;
    }
    const updated = await this.run(() => this.repository.deleteSlide(dayPlan.id, blockId, slideId));
    return updated !== undefined;
  }

  async moveSlide(slideId: EntityId, move: SlideMove): Promise<boolean> {
    const dayPlan = this.loadedDayPlan();
    const block = this.block();
    if (dayPlan === undefined || block === undefined) {
      return false;
    }
    const ids = [...block.slides]
      .sort((first, second) => first.order - second.order)
      .map((slide) => slide.id);
    const index = ids.indexOf(slideId);
    const swapWith = ids[move === 'earlier' ? index - 1 : index + 1];
    if (index < 0 || swapWith === undefined) {
      return false;
    }
    const reordered = ids.map((id) => (id === slideId ? swapWith : id === swapWith ? slideId : id));
    const updated = await this.run(() => this.repository.reorderSlides(dayPlan.id, block.id, reordered));
    return updated !== undefined;
  }

  private loadedDayPlan(): DayPlan | undefined {
    const dayPlan = this.dayPlanState();
    return dayPlan.status === 'loaded' ? dayPlan.value : undefined;
  }

  private newBlockId(before: DayPlan, after: DayPlan): EntityId | undefined {
    const known = new Set(before.blocks.map((block) => block.id));
    return after.blocks.find((block) => !known.has(block.id))?.id;
  }

  private async run(action: () => Promise<Result<DayPlan>>): Promise<DayPlan | undefined> {
    if (this.busyState()) {
      return undefined;
    }
    this.busyState.set(true);
    this.errorState.set(undefined);
    const result = await action();
    this.busyState.set(false);
    if (!result.ok) {
      this.errorState.set(result.error);
      return undefined;
    }
    this.dayPlanState.set({ status: 'loaded', value: result.value });
    return result.value;
  }
}
