import { ChangeDetectionStrategy, Component, input } from '@angular/core';

export type PillVariant = 'default' | 'ok' | 'pending' | 'slow' | 'inverse' | 'error' | 'live';

@Component({
  selector: 'eink-pill',
  templateUrl: './pill.component.html',
  styleUrl: './pill.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PillComponent {
  readonly variant = input<PillVariant>('default');
}
