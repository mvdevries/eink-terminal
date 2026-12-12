import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { DayPlansFeature } from '../../../application/day-plans/day-plans.feature';
import { ScheduleFeature } from '../../../application/schedule/schedule.feature';
import { schedulingErrorKey } from '../../../application/schedule/scheduling-error';
import { EntityId } from '../../../domain/common/values';
import { WEEKDAYS, Weekday } from '../../../domain/scheduling/schedule';
import { ButtonComponent } from '../../design-system/button/button.component';
import { DayStripComponent } from '../../design-system/day-strip/day-strip.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { TableColumn, TableComponent } from '../../design-system/table/table.component';
import { DayPlanRow, buildDayPlanRows, isAssigned } from './day-plans.view-model';

export type NameEditing = { readonly kind: 'create' } | { readonly kind: 'rename'; readonly id: EntityId };

@Component({
  selector: 'eink-day-plans',
  imports: [
    TranslocoDirective,
    RouterLink,
    PageHeaderComponent,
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

  protected readonly overview = this.schedule.overview;
  protected readonly saving = this.schedule.saving;
  protected readonly dirty = this.schedule.dirty;
  protected readonly busy = this.feature.busy;
  protected readonly actionError = computed(() => this.feature.error() ?? this.schedule.actionError());
  protected readonly errorKey = schedulingErrorKey;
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
      { id: 'strip', label: translate('scheduling.dayPlans.dayRange') },
      ...WEEKDAYS.map((weekday) => ({ id: weekday, label: translate(`common.weekdays.${weekday}`) })),
      { id: 'actions', label: translate('scheduling.dayPlans.actions') },
    ];
  }

  ngOnInit(): void {
    void this.schedule.open();
  }

  protected retry(): void {
    void this.schedule.open();
  }

  protected isAssigned(weekday: Weekday, dayPlanId: EntityId): boolean {
    return isAssigned(this.schedule.assignments(), weekday, dayPlanId);
  }

  protected assign(weekday: Weekday, dayPlanId: EntityId): void {
    this.schedule.assignDayPlan(weekday, dayPlanId);
  }

  protected saveAssignments(): void {
    void this.schedule.saveAssignments();
  }

  protected startCreate(): void {
    this.feature.clearError();
    this.nameDraft.set('');
    this.editing.set({ kind: 'create' });
  }

  protected startRename(row: DayPlanRow): void {
    this.feature.clearError();
    this.nameDraft.set(row.name);
    this.editing.set({ kind: 'rename', id: row.id });
  }

  protected cancelEditing(): void {
    this.feature.clearError();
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
