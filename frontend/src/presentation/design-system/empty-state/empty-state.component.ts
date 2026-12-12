import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'eink-empty-state',
  templateUrl: './empty-state.component.html',
  styleUrl: './empty-state.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmptyStateComponent {
  readonly heading = input.required<string>();
  readonly description = input<string>();
}
