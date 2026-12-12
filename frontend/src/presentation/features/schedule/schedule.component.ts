import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-schedule',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './schedule.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduleComponent {}
