import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-day-plans',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './day-plans.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DayPlansComponent {}
