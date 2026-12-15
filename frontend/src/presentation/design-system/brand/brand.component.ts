import { ChangeDetectionStrategy, Component, input } from '@angular/core';

export type BrandSize = 'nav' | 'display';

@Component({
  selector: 'eink-brand',
  templateUrl: './brand.component.html',
  styleUrl: './brand.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[attr.data-size]': 'size()' },
})
export class BrandComponent {
  readonly primary = input.required<string>();
  readonly secondary = input<string>();
  readonly size = input<BrandSize>('nav');
}
