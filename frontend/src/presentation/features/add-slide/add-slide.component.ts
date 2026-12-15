import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import {
  AddSlideFeature,
  SlideDraft,
  positionsOf,
  slideInputOf,
  templateOf,
} from '../../../application/block-editor/add-slide.feature';
import { ViewCatalog, ViewOption, appValueOf } from '../../../application/block-editor/view-catalog';
import { SettingField } from '../../../domain/apps/app';
import { EntityId } from '../../../domain/common/values';
import { Layout, ViewPosition } from '../../../domain/scheduling/day-plan';
import { ButtonComponent } from '../../design-system/button/button.component';
import { ChoiceComponent } from '../../design-system/choice/choice.component';
import { DevicePreviewComponent } from '../../design-system/device-preview/device-preview.component';
import { PageComponent } from '../../design-system/page/page.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { blockLink, scheduleLink } from '../schedule/schedule-links';

export interface PositionChoices {
  readonly position: ViewPosition;
  readonly selected: ViewOption | undefined;
  readonly available: readonly ViewOption[];
  readonly unavailable: readonly ViewOption[];
  readonly settings: Readonly<Record<string, string>>;
}

const INITIAL_DRAFT: SlideDraft = { layout: 'full', placements: {} };

@Component({
  selector: 'eink-add-slide',
  imports: [
    TranslocoDirective,
    ButtonComponent,
    ChoiceComponent,
    DevicePreviewComponent,
    PageComponent,
    EmptyStateComponent,
    FieldComponent,
  ],
  templateUrl: './add-slide.component.html',
  styleUrl: './add-slide.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AddSlideComponent implements OnInit {
  private readonly feature = inject(AddSlideFeature);
  private readonly catalog = inject(ViewCatalog);
  private readonly router = inject(Router);

  readonly deviceId = input.required<string>();
  readonly blockId = input.required<string>();
  readonly dayPlanId = input<string>();

  protected readonly options = this.catalog.options;
  protected readonly busy = this.feature.busy;
  protected readonly viewRequired = this.feature.viewRequired;
  protected readonly draft = signal<SlideDraft>(INITIAL_DRAFT);
  protected readonly layouts: readonly Layout[] = ['full', 'split'];
  protected readonly scheduleLink = computed(() => scheduleLink(this.deviceId()));
  protected readonly backLink = computed(() => blockLink(this.deviceId(), this.blockId()));
  protected readonly backQuery = computed(() => ({ dayPlanId: this.dayPlanId() }));
  protected readonly choices = computed<readonly PositionChoices[]>(() => {
    const options = this.options();
    const all = options.status === 'loaded' ? options.value : [];
    const draft = this.draft();
    const template = templateOf(draft.layout);
    return positionsOf(draft.layout).map((position) => {
      const placement = draft.placements[position];
      return {
        position,
        selected: all.find((option) => option.viewId === placement?.viewId),
        available: all.filter((option) => option.template === template),
        unavailable: all.filter((option) => option.template !== template),
        settings: placement?.settings ?? {},
      };
    });
  });
  protected readonly canAdd = computed(() => {
    const options = this.options();
    return (
      this.dayPlanId() !== undefined &&
      options.status === 'loaded' &&
      slideInputOf(this.draft(), options.value) !== undefined
    );
  });

  ngOnInit(): void {
    void this.catalog.load();
  }

  protected retry(): void {
    void this.catalog.load();
  }

  protected selectLayout(layout: Layout): void {
    this.draft.set({ layout, placements: {} });
  }

  protected selectView(position: ViewPosition, viewId: EntityId): void {
    this.draft.update((draft) => ({
      ...draft,
      placements: { ...draft.placements, [position]: { viewId, settings: {} } },
    }));
  }

  protected updateSetting(position: ViewPosition, field: SettingField, event: Event): void {
    const target = event.target;
    if (!(target instanceof HTMLInputElement || target instanceof HTMLSelectElement)) {
      return;
    }
    this.draft.update((draft) => {
      const placement = draft.placements[position];
      return placement === undefined
        ? draft
        : {
            ...draft,
            placements: {
              ...draft.placements,
              [position]: { ...placement, settings: { ...placement.settings, [field.key]: target.value } },
            },
          };
    });
  }

  protected appValue(option: ViewOption, field: SettingField): string | undefined {
    return appValueOf(option, field);
  }

  protected settingHelp(
    translate: (key: string, params?: object) => string,
    option: ViewOption,
    field: SettingField,
  ): string {
    const value = appValueOf(option, field);
    return value === undefined
      ? translate('scheduling.addSlide.settingHelp')
      : translate('scheduling.addSlide.settingHelpWithValue', { value });
  }

  protected appDefaultLabel(
    translate: (key: string, params?: object) => string,
    option: ViewOption,
    field: SettingField,
  ): string {
    const value = appValueOf(option, field);
    return value === undefined
      ? translate('scheduling.addSlide.appDefault')
      : translate('scheduling.addSlide.appDefaultWithValue', { value });
  }

  protected inputTypeOf(field: SettingField): string {
    return field.type === 'number' ? 'number' : 'text';
  }

  protected async add(): Promise<void> {
    const options = this.options();
    const dayPlanId = this.dayPlanId();
    if (options.status !== 'loaded' || dayPlanId === undefined) {
      return;
    }
    const added = await this.feature.add(dayPlanId, this.blockId(), this.draft(), options.value);
    if (added) {
      await this.router.navigate([this.backLink()], { queryParams: this.backQuery() });
    }
  }
}
