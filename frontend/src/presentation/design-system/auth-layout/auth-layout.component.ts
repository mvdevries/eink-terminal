import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { BrandComponent } from '../brand/brand.component';
import { DevicePreviewComponent } from '../device-preview/device-preview.component';

@Component({
  selector: 'eink-auth-layout',
  imports: [BrandComponent, DevicePreviewComponent],
  templateUrl: './auth-layout.component.html',
  styleUrl: './auth-layout.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuthLayoutComponent {
  readonly title = input.required<string>();
  readonly brandPrimary = input.required<string>();
  readonly brandSecondary = input<string>();
  readonly tagline = input.required<string>();
  readonly previewAlt = input.required<string>();
  readonly images = input<readonly string[]>([]);
}
