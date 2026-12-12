import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-block-editor',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './block-editor.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BlockEditorComponent {
  readonly blockId = input<string>();
}
