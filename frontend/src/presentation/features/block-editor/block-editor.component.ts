import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
  untracked,
} from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { CdkDrag, CdkDragDrop, CdkDropList } from '@angular/cdk/drag-drop';
import { BlockEditorFeature } from '../../../application/block-editor/block-editor.feature';
import { ViewCatalog } from '../../../application/block-editor/view-catalog';
import { ViewPreviews } from '../../../application/block-editor/view-previews';
import { ScheduleFeature } from '../../../application/schedule/schedule.feature';
import {
  BlockValidation,
  intervalMinutesOfBlock,
  normalizeTime,
} from '../../../application/schedule/schedule-calculations';
import { EntityId } from '../../../domain/common/values';
import { Block, BlockInput, Rotation } from '../../../domain/scheduling/day-plan';
import { ButtonComponent } from '../../design-system/button/button.component';
import { DayStripComponent } from '../../design-system/day-strip/day-strip.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageComponent } from '../../design-system/page/page.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { SlideRowComponent } from '../../design-system/slide-row/slide-row.component';
import {
  DEFAULT_BLOCK_END,
  DEFAULT_BLOCK_START,
  DEFAULT_INTERVAL_MINUTES,
  NEW_BLOCK_SEGMENT,
  SlideRowModel,
  blockChanged,
  buildSlideRows,
  buildStrip,
  intervalChoices,
  toneOfSlide,
} from './block-editor.view-model';
import { LocalizedText } from '../../i18n/localized-text.service';
import { addSlideLink, blockLink, scheduleLink } from '../schedule/schedule-links';
import { DragHandleComponent } from '../../design-system/drag-handle/drag-handle.component';

const SECONDS_PER_MINUTE = 60;

@Component({
  selector: 'eink-block-editor',
  imports: [
    DragHandleComponent,
    TranslocoDirective,
    PageComponent,
    ButtonComponent,
    DayStripComponent,
    EmptyStateComponent,
    FieldComponent,
    SectionComponent,
    SlideRowComponent,
    CdkDropList,
    CdkDrag,
  ],
  templateUrl: './block-editor.component.html',
  styleUrl: './block-editor.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BlockEditorComponent {
  private readonly feature = inject(BlockEditorFeature);
  private readonly schedule = inject(ScheduleFeature);
  private readonly localized = inject(LocalizedText);
  private readonly catalog = inject(ViewCatalog);
  private readonly previews = inject(ViewPreviews);
  private readonly router = inject(Router);
  private initializedFor: string | undefined;

  readonly deviceId = input.required<string>();
  readonly blockId = input.required<string>();
  readonly dayPlanId = input<string>();

  protected readonly scheduleLink = computed(() => scheduleLink(this.deviceId()));
  protected readonly addSlideLink = computed(() => addSlideLink(this.deviceId(), this.blockId()));

  protected readonly dayPlan = this.feature.dayPlan;
  protected readonly busy = this.feature.busy;
  protected readonly unresolved = signal(false);
  protected readonly submitted = signal(false);
  protected readonly start = signal(DEFAULT_BLOCK_START);
  protected readonly end = signal(DEFAULT_BLOCK_END);
  protected readonly intervalMinutes = signal(DEFAULT_INTERVAL_MINUTES);
  protected readonly rotation = signal<Rotation>('sequence');
  protected readonly isNew = computed(() => this.blockId() === NEW_BLOCK_SEGMENT);
  protected readonly block = this.feature.block;
  protected readonly resolvedDayPlanId = computed(() => {
    const dayPlan = this.dayPlan();
    return dayPlan.status === 'loaded' ? dayPlan.value.id : this.dayPlanId();
  });
  protected readonly intervals = computed(() => intervalChoices(this.intervalMinutes()));
  protected readonly blockInput = computed<BlockInput>(() => ({
    start: this.start(),
    end: this.end(),
    intervalSeconds: this.intervalMinutes() * SECONDS_PER_MINUTE,
    rotation: this.rotation(),
  }));
  protected readonly changed = computed(() => {
    const block = this.block();
    return this.isNew() || (block !== undefined && blockChanged(block, this.blockInput()));
  });
  protected readonly validation = computed<BlockValidation>(() =>
    this.submitted() ? this.feature.validate(this.blockInput()) : {},
  );
  protected readonly slideRows = computed(() => {
    const options = this.catalog.options();
    return buildSlideRows(
      this.block(),
      options.status === 'loaded' ? options.value : [],
      this.previews.byViewId(),
    );
  });
  protected readonly toneOfSlide = toneOfSlide;
  protected readonly strip = computed(() => {
    const dayPlan = this.dayPlan();
    return dayPlan.status === 'loaded'
      ? buildStrip(dayPlan.value, this.block()?.id, (position) =>
          this.localized.translate('scheduling.block.slideAlt', { position }),
        )
      : [];
  });
  protected readonly cycleMinutes = computed(() => {
    const block = this.block();
    return block === undefined ? 0 : block.slides.length * intervalMinutesOfBlock(block);
  });

  constructor() {
    effect(() => {
      const options = this.catalog.options();
      if (options.status === 'loaded') {
        void this.previews.load(options.value);
      }
    });
    effect(() => {
      const blockId = this.blockId();
      const dayPlanId = this.dayPlanId();
      untracked(() => void this.initialise(blockId, dayPlanId));
    });
    effect(() => {
      const block = this.block();
      untracked(() => {
        this.fillDraftFrom(block);
      });
    });
  }

  protected retry(): void {
    void this.initialise(this.blockId(), this.dayPlanId());
  }

  protected updateStart(event: Event): void {
    this.start.set(this.valueOf(event));
  }

  protected updateEnd(event: Event): void {
    this.end.set(this.valueOf(event));
  }

  protected updateInterval(event: Event): void {
    this.intervalMinutes.set(Number(this.valueOf(event)));
  }

  protected updateRotation(event: Event): void {
    this.rotation.set(this.valueOf(event) === 'shuffle' ? 'shuffle' : 'sequence');
  }

  protected async save(): Promise<void> {
    this.submitted.set(true);
    const savedId = await this.feature.saveBlock(this.blockInput());
    const dayPlanId = this.resolvedDayPlanId();
    if (savedId !== undefined && this.isNew() && dayPlanId !== undefined) {
      await this.router.navigate([blockLink(this.deviceId(), savedId)], {
        queryParams: { dayPlanId },
        replaceUrl: true,
      });
    }
  }

  protected async deleteBlock(): Promise<void> {
    if (await this.feature.deleteBlock()) {
      await this.router.navigateByUrl(this.scheduleLink());
    }
  }

  protected removeSlide(row: SlideRowModel): void {
    void this.feature.deleteSlide(row.id);
  }

  protected dropSlide(event: CdkDragDrop<readonly SlideRowModel[]>): void {
    const row = this.slideRows()[event.previousIndex];
    if (row !== undefined && event.previousIndex !== event.currentIndex) {
      void this.feature.moveSlideTo(row.id, event.currentIndex);
    }
  }

  private valueOf(event: Event): string {
    const target = event.target;
    return target instanceof HTMLInputElement || target instanceof HTMLSelectElement ? target.value : '';
  }

  private async initialise(blockId: string, dayPlanId: string | undefined): Promise<void> {
    this.unresolved.set(false);
    this.submitted.set(false);
    if (blockId === NEW_BLOCK_SEGMENT) {
      this.resetDraft();
    }
    void this.catalog.load();
    const resolved = dayPlanId ?? (await this.findDayPlanOf(blockId));
    if (resolved === undefined) {
      this.unresolved.set(true);
      return;
    }
    await this.feature.load(resolved, blockId === NEW_BLOCK_SEGMENT ? undefined : blockId);
  }

  private async findDayPlanOf(blockId: EntityId): Promise<EntityId | undefined> {
    await this.schedule.open(this.deviceId());
    return this.schedule.dayPlanOfBlock(blockId)?.id;
  }

  private fillDraftFrom(block: Block | undefined): void {
    if (block === undefined || block.id === this.initializedFor) {
      return;
    }
    this.initializedFor = block.id;
    this.start.set(normalizeTime(block.start));
    this.end.set(normalizeTime(block.end));
    this.intervalMinutes.set(intervalMinutesOfBlock(block));
    this.rotation.set(block.rotation);
  }

  private resetDraft(): void {
    this.initializedFor = undefined;
    this.start.set(DEFAULT_BLOCK_START);
    this.end.set(DEFAULT_BLOCK_END);
    this.intervalMinutes.set(DEFAULT_INTERVAL_MINUTES);
    this.rotation.set('sequence');
  }
}
