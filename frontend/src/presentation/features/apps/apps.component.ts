import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-apps',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './apps.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppsComponent {}
