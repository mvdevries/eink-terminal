import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { Block, BlockInput, DayPlan, SlideInput } from '../../domain/scheduling/day-plan';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class BlockEditorFeature {
  private readonly repository = inject(ScheduleRepository);
  private readonly dayPlanState = signal<Loadable<DayPlan>>(IDLE);
  private readonly blockState = signal<Block | undefined>(undefined);

  readonly dayPlan: Signal<Loadable<DayPlan>> = this.dayPlanState.asReadonly();
  readonly block: Signal<Block | undefined> = this.blockState.asReadonly();

  load(dayPlanId: EntityId, blockId: EntityId | undefined): Promise<void> {
    return notImplemented('BlockEditorFeature.load', dayPlanId, blockId, this.repository);
  }

  saveBlock(block: BlockInput): Promise<boolean> {
    return notImplemented('BlockEditorFeature.saveBlock', block);
  }

  deleteBlock(): Promise<boolean> {
    return notImplemented('BlockEditorFeature.deleteBlock');
  }

  addSlide(slide: SlideInput): Promise<boolean> {
    return notImplemented('BlockEditorFeature.addSlide', slide);
  }

  updateSlide(slideId: EntityId, slide: SlideInput): Promise<boolean> {
    return notImplemented('BlockEditorFeature.updateSlide', slideId, slide);
  }

  deleteSlide(slideId: EntityId): Promise<boolean> {
    return notImplemented('BlockEditorFeature.deleteSlide', slideId);
  }

  reorderSlides(slideIds: readonly EntityId[]): Promise<boolean> {
    return notImplemented('BlockEditorFeature.reorderSlides', slideIds);
  }
}
