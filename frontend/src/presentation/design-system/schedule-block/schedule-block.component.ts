import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

export type ScheduleBlockFill = 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 'night';

@Component({
  selector: 'eink-schedule-block',
  templateUrl: './schedule-block.component.html',
  styleUrl: './schedule-block.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduleBlockComponent {
  readonly label = input.required<string>();
  readonly name = input<string>();
  readonly summary = input<string>();
  readonly fill = input<ScheduleBlockFill>(1);
  readonly selected = input(false);
  readonly activated = output();
}
