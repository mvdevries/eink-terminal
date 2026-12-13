import { Injectable, Signal, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { errorMessageKey } from '../errors/error-message-key';
import { Clock, TimerHandle } from '../interfaces/clock';

export type ToastKind = 'success' | 'error';

export type TranslationParameters = Readonly<Record<string, string | number>>;

export interface ToastRequest {
  readonly kind: ToastKind;
  readonly messageKey: string;
  readonly parameters?: TranslationParameters;
  readonly detail?: string;
}

export interface Toast extends ToastRequest {
  readonly id: number;
  readonly durationMs: number;
}

export const SUCCESS_TOAST_DURATION_MS = 4000;
export const ERROR_TOAST_DURATION_MS = 10_000;

interface ToastTimer {
  readonly handle: TimerHandle | undefined;
  readonly startedAt: number;
  readonly remainingMs: number;
}

function durationFor(kind: ToastKind): number {
  return kind === 'error' ? ERROR_TOAST_DURATION_MS : SUCCESS_TOAST_DURATION_MS;
}

function sameParameters(first?: TranslationParameters, second?: TranslationParameters): boolean {
  return JSON.stringify(first ?? {}) === JSON.stringify(second ?? {});
}

function isSameError(toast: Toast, request: ToastRequest): boolean {
  return (
    toast.kind === 'error' &&
    request.kind === 'error' &&
    toast.messageKey === request.messageKey &&
    toast.detail === request.detail &&
    sameParameters(toast.parameters, request.parameters)
  );
}

@Injectable({ providedIn: 'root' })
export class ToastsFeature {
  private readonly clock = inject(Clock);
  private readonly toastsState = signal<readonly Toast[]>([]);
  private readonly timers = new Map<number, ToastTimer>();
  private nextId = 1;

  readonly toasts: Signal<readonly Toast[]> = this.toastsState.asReadonly();

  show(request: ToastRequest): void {
    if (this.toastsState().some((toast) => isSameError(toast, request))) {
      return;
    }
    const toast: Toast = { ...request, id: this.nextId++, durationMs: durationFor(request.kind) };
    this.toastsState.update((toasts) => [...toasts, toast]);
    this.startTimer(toast.id, toast.durationMs);
  }

  showError(error: MgmtError): void {
    this.show({ kind: 'error', messageKey: errorMessageKey(error) });
  }

  pause(id: number): void {
    const timer = this.timers.get(id);
    if (timer?.handle === undefined) {
      return;
    }
    this.clock.cancel(timer.handle);
    const elapsed = this.clock.now() - timer.startedAt;
    this.timers.set(id, {
      handle: undefined,
      startedAt: timer.startedAt,
      remainingMs: Math.max(timer.remainingMs - elapsed, 0),
    });
  }

  resume(id: number): void {
    const timer = this.timers.get(id);
    if (timer === undefined || timer.handle !== undefined) {
      return;
    }
    this.startTimer(id, timer.remainingMs);
  }

  dismiss(id: number): void {
    const timer = this.timers.get(id);
    if (timer?.handle !== undefined) {
      this.clock.cancel(timer.handle);
    }
    this.timers.delete(id);
    this.toastsState.update((toasts) => toasts.filter((toast) => toast.id !== id));
  }

  private startTimer(id: number, delayMs: number): void {
    const handle = this.clock.schedule(() => {
      this.dismiss(id);
    }, delayMs);
    this.timers.set(id, { handle, startedAt: this.clock.now(), remainingMs: delayMs });
  }
}
