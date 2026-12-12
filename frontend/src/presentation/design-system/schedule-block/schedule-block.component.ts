import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

export type ScheduleBlockFill = 'morning' | 'focus' | 'evening' | 'night';

@Component({
  selector: 'eink-schedule-block',
  templateUrl: './schedule-block.component.html',
  styleUrl: './schedule-block.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduleBlockComponent {
  readonly label = input.required<string>();
  readonly summary = input<string>();
  readonly fill = input<ScheduleBlockFill>('focus');
  readonly selected = input(false);
  readonly activated = output();
}
