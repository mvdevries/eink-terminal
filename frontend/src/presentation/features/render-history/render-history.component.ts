import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-render-history',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './render-history.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RenderHistoryComponent {}
