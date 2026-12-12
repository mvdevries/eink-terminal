import { Injectable } from '@angular/core';
import { Clock, TimerHandle } from '../../application/interfaces/clock';

@Injectable()
export class SystemClock extends Clock {
  now(): number {
    return Date.now();
  }

  schedule(callback: () => void, delayMs: number): TimerHandle {
    return { id: setTimeout(callback, delayMs) };
  }

  cancel(handle: TimerHandle): void {
    clearTimeout(handle.id);
  }
}
