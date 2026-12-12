import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'eink-section',
  templateUrl: './section.component.html',
  styleUrl: './section.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SectionComponent {
  readonly heading = input.required<string>();
  readonly meta = input<string>();
}
