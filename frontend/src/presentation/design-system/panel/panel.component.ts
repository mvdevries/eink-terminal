import { ChangeDetectionStrategy, Component, input } from '@angular/core';

export type PanelVariant = 'plain' | 'sunken' | 'add';

@Component({
  selector: 'eink-panel',
  templateUrl: './panel.component.html',
  styleUrl: './panel.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PanelComponent {
  readonly variant = input<PanelVariant>('plain');
}
