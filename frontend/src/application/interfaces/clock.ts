export interface TimerHandle {
  readonly id: number;
}

export abstract class Clock {
  abstract now(): number;
  abstract schedule(callback: () => void, delayMs: number): TimerHandle;
  abstract cancel(handle: TimerHandle): void;
}
