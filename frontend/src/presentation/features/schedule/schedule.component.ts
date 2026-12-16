import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { ScheduleFeature } from '../../../application/schedule/schedule.feature';
import { EntityId } from '../../../domain/common/values';
import { ButtonComponent } from '../../design-system/button/button.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { PageComponent } from '../../design-system/page/page.component';
import { ScheduleBlockComponent } from '../../design-system/schedule-block/schedule-block.component';
import { blockLink, dayPlansLink, deviceLink } from './schedule-links';
import {
  buildDayColumns,
  buildDayTabs,
  firstVisibleDayIndex,
  todayColumnIndex,
  visibleDayCount,
  buildHourLabels,
  buildPlanChips,
  nowLinePercent,
  nowTimeLabel,
} from './schedule.view-model';
import { PluralKeyPipe } from '../../i18n/plural-key.pipe';
import { BreakpointService } from '../../layout/breakpoint.service';

@Component({
  selector: 'eink-schedule',
  imports: [
    PluralKeyPipe,
    TranslocoDirective,
    RouterLink,
    PageComponent,
    ScheduleBlockComponent,
    ButtonComponent,
    EmptyStateComponent,
  ],
  templateUrl: './schedule.component.html',
  styleUrl: './schedule.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduleComponent implements OnInit {
  private readonly feature = inject(ScheduleFeature);
  private readonly router = inject(Router);
  private readonly windowClass = inject(BreakpointService).windowClass;

  readonly deviceId = input.required<string>();

  protected readonly dayPlansLink = computed(() => dayPlansLink(this.deviceId()));
  protected readonly deviceLink = computed(() => deviceLink(this.deviceId()));

  protected readonly overview = this.feature.overview;
  protected readonly hourLabels = buildHourLabels();
  protected readonly nowPercent = computed(() => nowLinePercent(this.feature.now()));
  protected readonly nowTime = computed(() => nowTimeLabel(this.feature.now()));
  protected readonly columns = computed(() => {
    const overview = this.overview();
    return overview.status === 'loaded'
      ? buildDayColumns(overview.value.dayPlans, this.feature.assignments(), this.feature.now())
      : [];
  });
  private readonly selectedDayIndex = signal<number | undefined>(undefined);
  protected readonly visibleDays = computed(() => visibleDayCount(this.windowClass()));
  private readonly firstVisibleDay = computed(() =>
    firstVisibleDayIndex(this.selectedDayIndex() ?? todayColumnIndex(this.columns()), this.visibleDays()),
  );
  protected readonly visibleColumns = computed(() =>
    this.columns().slice(this.firstVisibleDay(), this.firstVisibleDay() + this.visibleDays()),
  );
  protected readonly dayTabs = computed(() =>
    buildDayTabs(this.columns(), this.firstVisibleDay(), this.visibleDays()),
  );
  protected readonly showsDayTabs = computed(() => this.visibleDays() < this.columns().length);
  protected readonly planChips = computed(() => {
    const overview = this.overview();
    return overview.status === 'loaded'
      ? buildPlanChips(overview.value.dayPlans, this.feature.assignments())
      : [];
  });

  ngOnInit(): void {
    void this.feature.open(this.deviceId());
  }

  protected retry(): void {
    void this.feature.open(this.deviceId());
  }

  protected selectDay(index: number): void {
    this.selectedDayIndex.set(index);
  }

  protected openBlock(dayPlanId: EntityId, blockId: EntityId): void {
    void this.router.navigate([blockLink(this.deviceId(), blockId)], { queryParams: { dayPlanId } });
  }
}
