import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';
import { ThemeChoice } from '../../application/interfaces/theme-provider';

type ColorScheme = Exclude<ThemeChoice, 'system'>;

const COLOR_SCHEMES: readonly ColorScheme[] = ['light', 'dark'];

function browserColorMedia(scheme: ColorScheme, choice: ThemeChoice): string {
  if (choice === 'system') {
    return `(prefers-color-scheme: ${scheme})`;
  }
  return choice === scheme ? 'all' : 'not all';
}

@Injectable({ providedIn: 'root' })
export class DocumentTheme {
  private readonly document = inject(DOCUMENT);

  apply(choice: ThemeChoice): void {
    this.applyPageTheme(choice);
    this.applyBrowserColor(choice);
  }

  private applyPageTheme(choice: ThemeChoice): void {
    const root = this.document.documentElement;
    if (choice === 'system') {
      root.removeAttribute('data-theme');
    } else {
      root.setAttribute('data-theme', choice);
    }
  }

  private applyBrowserColor(choice: ThemeChoice): void {
    for (const scheme of COLOR_SCHEMES) {
      this.document
        .querySelector(`meta[name="theme-color"][data-theme-color="${scheme}"]`)
        ?.setAttribute('media', browserColorMedia(scheme, choice));
    }
  }
}
