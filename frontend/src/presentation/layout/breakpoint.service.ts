import { BreakpointObserver } from '@angular/cdk/layout';
import { Injectable, Signal, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';

export type Layout = 'wide' | 'narrow';

export const NARROW_BREAKPOINT_WIDTH = 768;

export type MediaMatches = Readonly<Record<string, boolean>>;

export const WIDE_QUERY = `(min-width: ${String(NARROW_BREAKPOINT_WIDTH)}px)`;

export function layoutFromMatches(matches: MediaMatches): Layout {
  return matches[WIDE_QUERY] === true ? 'wide' : 'narrow';
}

@Injectable({ providedIn: 'root' })
export class BreakpointService {
  private readonly observer = inject(BreakpointObserver);

  private readonly matches: Signal<MediaMatches> = toSignal(
    this.observer.observe([WIDE_QUERY]).pipe(map((state) => state.breakpoints)),
    { initialValue: { [WIDE_QUERY]: this.observer.isMatched(WIDE_QUERY) } },
  );

  readonly layout: Signal<Layout> = computed(() => layoutFromMatches(this.matches()));
}
