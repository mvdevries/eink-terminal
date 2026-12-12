import { Clock, TimerHandle } from '../../application/interfaces/clock';

interface ScheduledTimer {
  readonly handle: TimerHandle;
  readonly dueAt: number;
  readonly callback: () => void;
}

export class FakeClock extends Clock {
  private currentTime: number;
  private nextId = 1;
  private timers: ScheduledTimer[] = [];

  constructor(startAt = 1_790_000_000_000) {
    super();
    this.currentTime = startAt;
  }

  now(): number {
    return this.currentTime;
  }

  schedule(callback: () => void, delayMs: number): TimerHandle {
    const handle = { id: this.nextId++ };
    this.timers.push({ handle, dueAt: this.currentTime + delayMs, callback });
    return handle;
  }

  cancel(handle: TimerHandle): void {
    this.timers = this.timers.filter((timer) => timer.handle.id !== handle.id);
  }

  pendingTimerCount(): number {
    return this.timers.length;
  }

  advanceBy(milliseconds: number): void {
    const target = this.currentTime + milliseconds;
    let due = this.nextDueTimer(target);
    while (due !== undefined) {
      this.timers = this.timers.filter((timer) => timer !== due);
      this.currentTime = due.dueAt;
      due.callback();
      due = this.nextDueTimer(target);
    }
    this.currentTime = target;
  }

  private nextDueTimer(target: number): ScheduledTimer | undefined {
    return this.timers
      .filter((timer) => timer.dueAt <= target)
      .reduce<ScheduledTimer | undefined>(
        (earliest, timer) => (earliest === undefined || timer.dueAt < earliest.dueAt ? timer : earliest),
        undefined,
      );
  }
}
