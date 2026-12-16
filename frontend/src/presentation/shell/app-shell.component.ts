import { ChangeDetectionStrategy, Component, ElementRef, computed, inject, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { filter, map } from 'rxjs';
import { AuthFeature } from '../../application/auth/auth.feature';
import { NavComponent, NavItem } from '../design-system/nav/nav.component';
import { LocalizedText } from '../i18n/localized-text.service';
import { BreakpointService } from '../layout/breakpoint.service';
import { isBareUrl } from './shell-routes';

@Component({
  selector: 'eink-app-shell',
  imports: [TranslocoDirective, NavComponent],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[attr.data-layout]': 'layout()', '[attr.data-window-class]': 'windowClass()' },
})
export class AppShellComponent {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthFeature);
  private readonly localized = inject(LocalizedText);
  private readonly content = viewChild.required<ElementRef<HTMLElement>>('content');

  private readonly breakpoints = inject(BreakpointService);

  protected readonly layout = this.breakpoints.layout;

  protected readonly windowClass = this.breakpoints.windowClass;

  private readonly url = toSignal(
    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      map((event) => event.urlAfterRedirects),
    ),
    { initialValue: this.router.url },
  );

  protected readonly showsNavigation = computed(() => !isBareUrl(this.url()));

  protected readonly username = computed(() => {
    const status = this.auth.status();
    return status.status === 'loaded' ? (status.value.name ?? status.value.username ?? undefined) : undefined;
  });

  protected readonly items = computed<readonly NavItem[]>(() => [
    { id: 'overview', label: this.localized.translate('shell.navigation.overview'), route: '/overview' },
    { id: 'apps', label: this.localized.translate('shell.navigation.apps'), route: '/apps' },
    {
      id: 'history',
      label: this.localized.translate('shell.navigation.history'),
      shortLabel: this.localized.translate('shell.navigation.historyShort'),
      route: '/history',
    },
  ]);

  protected readonly footerItems = computed<readonly NavItem[]>(() => [
    { id: 'settings', label: this.localized.translate('shell.navigation.settings'), route: '/settings' },
  ]);

  protected focusContent(): void {
    this.content().nativeElement.focus();
  }

  protected async signOut(): Promise<void> {
    await this.auth.signOut();
    if (this.isSignedOut()) {
      await this.router.navigate(['/sign-in']);
    }
  }

  private isSignedOut(): boolean {
    const status = this.auth.status();
    return status.status === 'loaded' && !status.value.authenticated;
  }
}
