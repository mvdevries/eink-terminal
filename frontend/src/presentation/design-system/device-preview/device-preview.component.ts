import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

export type DevicePreviewLayout = 'full' | 'half' | 'split';

@Component({
  selector: 'eink-device-preview',
  templateUrl: './device-preview.component.html',
  styleUrl: './device-preview.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DevicePreviewComponent {
  readonly layout = input<DevicePreviewLayout>('full');
  readonly imageUrl = input<string>();
  readonly alt = input.required<string>();
  readonly hero = input(false);

  protected readonly backgroundImage = computed(() => {
    const url = this.imageUrl();
    return url === undefined ? null : `url("${url.replaceAll('"', '%22')}")`;
  });
}
