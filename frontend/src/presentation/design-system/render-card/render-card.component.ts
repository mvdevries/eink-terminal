import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { DevicePreviewComponent, DevicePreviewLayout } from '../device-preview/device-preview.component';
import { PillComponent, PillVariant } from '../pill/pill.component';

@Component({
  selector: 'eink-render-card',
  imports: [DevicePreviewComponent, PillComponent],
  templateUrl: './render-card.component.html',
  styleUrl: './render-card.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RenderCardComponent {
  readonly imageUrl = input<string>();
  readonly imageAlt = input.required<string>();
  readonly layout = input<DevicePreviewLayout>('full');
  readonly timeLabel = input.required<string>();
  readonly statusLabel = input<string>();
  readonly statusVariant = input<PillVariant>('default');
  readonly title = input.required<string>();
  readonly meta = input<string>();
  readonly selected = input(false);
  readonly opened = output();
}
