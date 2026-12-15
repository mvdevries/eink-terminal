import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { DevicePreviewComponent } from '../device-preview/device-preview.component';
import { PillComponent } from '../pill/pill.component';
import { ButtonComponent } from '../button/button.component';

@Component({
  selector: 'eink-slide-row',
  imports: [DevicePreviewComponent, PillComponent, ButtonComponent],
  templateUrl: './slide-row.component.html',
  styleUrl: './slide-row.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SlideRowComponent {
  readonly position = input.required<number>();
  readonly title = input.required<string>();
  readonly sources = input<string>();
  readonly layoutLabel = input<string>();
  readonly imageUrl = input<string>();
  readonly imageAlt = input.required<string>();
  readonly selected = input(false);
  readonly tone = input<number>();
  readonly removeLabel = input.required<string>();
  readonly opened = output();
  readonly removed = output();

  protected readonly positionLabel = computed(() => String(this.position()).padStart(2, '0'));

  protected readonly fillOfTone = computed(() => {
    const tone = this.tone();
    return tone === undefined ? null : tone + 1;
  });
}
