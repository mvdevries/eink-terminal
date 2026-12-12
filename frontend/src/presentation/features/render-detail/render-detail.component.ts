import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-render-detail',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './render-detail.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RenderDetailComponent {
  readonly renderId = input<string>();
}
