import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { DayPlansFeature } from '../../../application/day-plans/day-plans.feature';
import { ScheduleFeature } from '../../../application/schedule/schedule.feature';
import { EntityId } from '../../../domain/common/values';
import { WEEKDAYS, Weekday } from '../../../domain/scheduling/schedule';
import { ButtonComponent } from '../../design-system/button/button.component';
import { DayStripComponent } from '../../design-system/day-strip/day-strip.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageComponent } from '../../design-system/page/page.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { TableColumn, TableComponent } from '../../design-system/table/table.component';
import { blockLink, scheduleLink } from '../schedule/schedule-links';
import { DayPlanRow, buildDayPlanRows, isAssigned } from './day-plans.view-model';
import { PluralKeyPipe } from '../../i18n/plural-key.pipe';

export type NameEditing = { readonly kind: 'create' } | { readonly kind: 'rename'; readonly id: EntityId };

@Component({
  selector: 'eink-day-plans',
  imports: [
    PluralKeyPipe,
    TranslocoDirective,
    PageComponent,
    TableComponent,
    DayStripComponent,
    ButtonComponent,
    FieldComponent,
    PanelComponent,
    EmptyStateComponent,
  ],
  templateUrl: './day-plans.component.html',
  styleUrl: './day-plans.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DayPlansComponent implements OnInit {
  private readonly schedule = inject(ScheduleFeature);
  private readonly feature = inject(DayPlansFeature);
  private readonly router = inject(Router);

  readonly deviceId = input.required<string>();

  protected readonly scheduleLink = computed(() => scheduleLink(this.deviceId()));

  protected readonly overview = this.schedule.overview;
  protected readonly saving = this.schedule.saving;
  protected readonly dirty = this.schedule.dirty;
  protected readonly busy = this.feature.busy;
  protected readonly nameError = this.feature.nameError;
  protected readonly weekdays = WEEKDAYS;
  protected readonly editing = signal<NameEditing | undefined>(undefined);
  protected readonly nameDraft = signal('');
  protected readonly rows = computed(() => {
    const overview = this.overview();
    return overview.status === 'loaded'
      ? buildDayPlanRows(overview.value.dayPlans, this.schedule.assignments())
      : [];
  });

  protected columns(translate: (key: string) => string): readonly TableColumn[] {
    return [
      { id: 'plan', label: translate('scheduling.dayPlans.plan') },
      { id: 'strip', label: translate('scheduling.dayPlans.dayRange'), card: 'wide' },
      ...WEEKDAYS.map((weekday) => ({
        id: weekday,
        label: translate(`common.weekdays.${weekday}`),
        align: 'center' as const,
        card: 'inline' as const,
      })),
      { id: 'actions', label: translate('scheduling.dayPlans.actions'), align: 'end', card: 'actions' },
    ];
  }

  ngOnInit(): void {
    void this.schedule.open(this.deviceId());
  }

  protected retry(): void {
    void this.schedule.open(this.deviceId());
  }

  protected isAssigned(weekday: Weekday, dayPlanId: EntityId): boolean {
    return isAssigned(this.schedule.assignments(), weekday, dayPlanId);
  }

  protected assign(weekday: Weekday, dayPlanId: EntityId, event: Event): void {
    const accepted = this.schedule.toggleDayPlan(weekday, dayPlanId);
    const target = event.target;
    if (!accepted && target instanceof HTMLInputElement) {
      target.checked = false;
    }
  }

  protected saveAssignments(): void {
    void this.schedule.saveAssignments();
  }

  protected startCreate(): void {
    this.feature.clearNameError();
    this.nameDraft.set('');
    this.editing.set({ kind: 'create' });
  }

  protected openEditor(row: DayPlanRow): Promise<boolean> {
    return this.router.navigate([blockLink(this.deviceId(), row.editBlockId)], {
      queryParams: { dayPlanId: row.id },
    });
  }

  protected startRename(row: DayPlanRow): void {
    this.feature.clearNameError();
    this.nameDraft.set(row.name);
    this.editing.set({ kind: 'rename', id: row.id });
  }

  protected cancelEditing(): void {
    this.feature.clearNameError();
    this.editing.set(undefined);
  }

  protected updateName(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.nameDraft.set(target.value);
    }
  }

  protected async submitName(): Promise<void> {
    const editing = this.editing();
    if (editing === undefined) {
      return;
    }
    const done =
      editing.kind === 'create'
        ? (await this.feature.create(this.nameDraft())) !== undefined
        : await this.feature.rename(editing.id, this.nameDraft());
    if (done) {
      this.editing.set(undefined);
    }
  }

  protected async remove(row: DayPlanRow): Promise<void> {
    await this.feature.remove(row.id);
  }
}
