import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { ScheduleBlockFill } from '../schedule-block/schedule-block.component';

export interface DayStripBlock {
  readonly id: string;
  readonly label: string;
  readonly startMinutes: number;
  readonly endMinutes: number;
  readonly fill: ScheduleBlockFill;
}

export const MINUTES_PER_DAY = 1440;

export const DAY_STRIP_MARKERS: readonly string[] = ['00', '06', '12', '18', '24'];

@Component({
  selector: 'eink-day-strip',
  templateUrl: './day-strip.component.html',
  styleUrl: './day-strip.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DayStripComponent {
  readonly blocks = input<readonly DayStripBlock[]>([]);
  readonly nowMinutes = input<number>();

  protected readonly markers = DAY_STRIP_MARKERS;
  protected readonly minutesPerDay = MINUTES_PER_DAY;
}
