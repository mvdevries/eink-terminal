import { ChangeDetectionStrategy, Component, OnInit, computed, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { schedulingErrorKey } from '../../../application/schedule/scheduling-error';
import { ScheduleFeature } from '../../../application/schedule/schedule.feature';
import { EntityId } from '../../../domain/common/values';
import { ButtonComponent } from '../../design-system/button/button.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { ScheduleBlockComponent } from '../../design-system/schedule-block/schedule-block.component';
import { buildDayColumns, buildHourLabels, buildPlanChips } from './schedule.view-model';

@Component({
  selector: 'eink-schedule',
  imports: [
    TranslocoDirective,
    RouterLink,
    PageHeaderComponent,
    ScheduleBlockComponent,
    ButtonComponent,
    EmptyStateComponent,
    PillComponent,
  ],
  templateUrl: './schedule.component.html',
  styleUrl: './schedule.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduleComponent implements OnInit {
  private readonly feature = inject(ScheduleFeature);
  private readonly router = inject(Router);

  protected readonly overview = this.feature.overview;
  protected readonly errorKey = schedulingErrorKey;
  protected readonly hourLabels = buildHourLabels();
  protected readonly columns = computed(() => {
    const overview = this.overview();
    return overview.status === 'loaded'
      ? buildDayColumns(overview.value.dayPlans, this.feature.assignments(), this.feature.now())
      : [];
  });
  protected readonly planChips = computed(() => {
    const overview = this.overview();
    return overview.status === 'loaded'
      ? buildPlanChips(overview.value.dayPlans, this.feature.assignments())
      : [];
  });

  ngOnInit(): void {
    void this.feature.open();
  }

  protected retry(): void {
    void this.feature.open();
  }

  protected openBlock(dayPlanId: EntityId, blockId: EntityId): void {
    void this.router.navigate(['/schedule/blocks', blockId], { queryParams: { dayPlanId } });
  }
}
