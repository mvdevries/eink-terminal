import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { ScheduleBlockFill } from '../schedule-block/schedule-block.component';

export type DayStripTone = 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11;

export const DAY_STRIP_TONES = 12;

export interface DayStripSegment {
  readonly startMinutes: number;
  readonly endMinutes: number;
  readonly tone: DayStripTone;
  readonly label: string;
}

export interface DayStripBlock {
  readonly id: string;
  readonly label: string;
  readonly startMinutes: number;
  readonly endMinutes: number;
  readonly fill: ScheduleBlockFill;
  readonly segments?: readonly DayStripSegment[];
}

export type DayStripSize = 'compact' | 'tall';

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
  readonly size = input<DayStripSize>('compact');

  protected readonly markers = DAY_STRIP_MARKERS;
  protected readonly minutesPerDay = MINUTES_PER_DAY;
}
