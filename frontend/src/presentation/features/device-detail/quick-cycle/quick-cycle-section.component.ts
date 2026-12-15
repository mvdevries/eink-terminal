import { CdkDrag, CdkDragDrop, CdkDropList } from '@angular/cdk/drag-drop';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  untracked,
} from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { ViewCatalog, ViewOption } from '../../../../application/block-editor/view-catalog';
import { QuickCycleFeature } from '../../../../application/quick-cycle/quick-cycle.feature';
import {
  QUICK_CYCLE_MAX_TIMEOUT_SECONDS,
  QUICK_CYCLE_MAX_VIEWS,
  QUICK_CYCLE_MIN_TIMEOUT_SECONDS,
} from '../../../../domain/quick-cycle/quick-cycle';
import { ButtonComponent } from '../../../design-system/button/button.component';
import { ChoiceComponent } from '../../../design-system/choice/choice.component';
import { FieldComponent } from '../../../design-system/field/field.component';
import { PanelComponent } from '../../../design-system/panel/panel.component';
import { SectionComponent } from '../../../design-system/section/section.component';
import {
  QuickCycleRow,
  addableViewChoices,
  parseTimeoutSeconds,
  quickCycleRows,
} from './quick-cycle.view-model';
import { DragHandleComponent } from '../../../design-system/drag-handle/drag-handle.component';

@Component({
  selector: 'eink-quick-cycle-section',
  imports: [
    DragHandleComponent,
    TranslocoDirective,
    CdkDropList,
    CdkDrag,
    ButtonComponent,
    ChoiceComponent,
    FieldComponent,
    PanelComponent,
    SectionComponent,
  ],
  templateUrl: './quick-cycle-section.component.html',
  styleUrl: './quick-cycle-section.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class QuickCycleSectionComponent {
  private readonly feature = inject(QuickCycleFeature);
  private readonly catalog = inject(ViewCatalog);

  readonly deviceId = input.required<string>();

  protected readonly saved = this.feature.saved;
  protected readonly draft = this.feature.draft;
  protected readonly saving = this.feature.saving;
  protected readonly canSave = this.feature.canSave;
  protected readonly full = this.feature.full;
  protected readonly maxViews = QUICK_CYCLE_MAX_VIEWS;
  protected readonly minTimeout = QUICK_CYCLE_MIN_TIMEOUT_SECONDS;
  protected readonly maxTimeout = QUICK_CYCLE_MAX_TIMEOUT_SECONDS;
  protected readonly timeoutRange = { min: this.minTimeout, max: this.maxTimeout };

  protected readonly options = computed<readonly ViewOption[]>(() => {
    const state = this.catalog.options();
    return state.status === 'loaded' ? state.value : [];
  });

  protected readonly rows = computed<readonly QuickCycleRow[]>(() =>
    quickCycleRows(this.draft().viewIds, this.options()),
  );

  protected readonly choices = computed(() => addableViewChoices(this.options(), this.draft().viewIds));

  protected readonly addDisabled = computed(() => this.full() || this.choices().length === 0);

  protected readonly addHintKey = computed(() => {
    if (this.full()) {
      return 'devices.quickCycle.fullHint';
    }
    return this.choices().length === 0 ? 'devices.quickCycle.noChoices' : undefined;
  });

  protected readonly timeoutErrorKey = computed(() =>
    this.feature.timeoutError() === undefined ? undefined : 'devices.quickCycle.timeoutOutOfRange',
  );

  constructor() {
    effect(() => {
      const deviceId = this.deviceId();
      untracked(() => void this.open(deviceId));
    });
  }

  protected setEnabled(enabled: boolean): void {
    this.feature.setEnabled(enabled);
  }

  protected addView(event: Event): void {
    const target = event.target;
    if (!(target instanceof HTMLSelectElement)) {
      return;
    }
    const viewId = target.value;
    target.value = '';
    if (viewId !== '' && this.feature.canAddView(viewId)) {
      this.feature.addView(viewId);
    }
  }

  protected removeView(row: QuickCycleRow): void {
    this.feature.removeViewAt(row.index);
  }

  protected dropView(event: CdkDragDrop<readonly QuickCycleRow[]>): void {
    if (event.previousIndex !== event.currentIndex) {
      this.feature.moveView(event.previousIndex, event.currentIndex);
    }
  }

  protected updateTimeout(event: Event): void {
    if (event.target instanceof HTMLInputElement) {
      this.feature.setTimeoutSeconds(parseTimeoutSeconds(event.target.value));
    }
  }

  protected save(event: Event): void {
    event.preventDefault();
    void this.feature.save();
  }

  protected retry(): void {
    void this.open(this.deviceId());
  }

  private async open(deviceId: string): Promise<void> {
    await Promise.all([this.feature.load(deviceId), this.catalog.load()]);
  }
}
