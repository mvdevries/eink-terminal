import { BreakpointObserver } from '@angular/cdk/layout';
import { Injectable, Signal, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';

export type WindowClass = 'compact' | 'medium' | 'expanded';

export type Layout = 'wide' | 'narrow';

export const MEDIUM_MIN_WIDTH = 600;

export const EXPANDED_MIN_WIDTH = 840;

export type MediaMatches = Readonly<Record<string, boolean>>;

export const MEDIUM_QUERY = `(min-width: ${String(MEDIUM_MIN_WIDTH)}px)`;

export const EXPANDED_QUERY = `(min-width: ${String(EXPANDED_MIN_WIDTH)}px)`;

export function windowClassFromMatches(matches: MediaMatches): WindowClass {
  if (matches[EXPANDED_QUERY] === true) {
    return 'expanded';
  }
  return matches[MEDIUM_QUERY] === true ? 'medium' : 'compact';
}

export function layoutOfWindowClass(windowClass: WindowClass): Layout {
  return windowClass === 'expanded' ? 'wide' : 'narrow';
}

@Injectable({ providedIn: 'root' })
export class BreakpointService {
  private readonly observer = inject(BreakpointObserver);

  private readonly matches: Signal<MediaMatches> = toSignal(
    this.observer.observe([MEDIUM_QUERY, EXPANDED_QUERY]).pipe(map((state) => state.breakpoints)),
    {
      initialValue: {
        [MEDIUM_QUERY]: this.observer.isMatched(MEDIUM_QUERY),
        [EXPANDED_QUERY]: this.observer.isMatched(EXPANDED_QUERY),
      },
    },
  );

  readonly windowClass: Signal<WindowClass> = computed(() => windowClassFromMatches(this.matches()));

  readonly layout: Signal<Layout> = computed(() => layoutOfWindowClass(this.windowClass()));
}
