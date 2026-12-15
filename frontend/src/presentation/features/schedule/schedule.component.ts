import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input } from '@angular/core';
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
  buildHourLabels,
  buildPlanChips,
  nowLinePercent,
  nowTimeLabel,
} from './schedule.view-model';
import { PluralKeyPipe } from '../../i18n/plural-key.pipe';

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

  protected openBlock(dayPlanId: EntityId, blockId: EntityId): void {
    void this.router.navigate([blockLink(this.deviceId(), blockId)], { queryParams: { dayPlanId } });
  }
}
