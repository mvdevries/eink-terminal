import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-add-slide',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './add-slide.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AddSlideComponent {
  readonly blockId = input<string>();
}
