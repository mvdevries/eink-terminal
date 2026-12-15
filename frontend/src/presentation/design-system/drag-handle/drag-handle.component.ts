import { CdkDragHandle } from '@angular/cdk/drag-drop';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'eink-drag-handle',
  imports: [CdkDragHandle],
  templateUrl: './drag-handle.component.html',
  styleUrl: './drag-handle.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DragHandleComponent {
  readonly label = input.required<string>();
}
