import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { AuthStatus } from '../../domain/auth/auth-status';
import { AuthFeature } from '../../application/auth/auth.feature';
import { Loadable } from '../../application/loadable';
import { LocalizedText } from '../i18n/localized-text.service';
import { BreakpointService } from '../layout/breakpoint.service';
import { AppShellComponent } from './app-shell.component';

interface SignOutHandle {
  signOut(): Promise<void>;
}

describe('AppShellComponent sign out', () => {
  const authenticated: Loadable<AuthStatus> = {
    status: 'loaded',
    value: { setupRequired: false, authenticated: true, username: 'owner', name: 'owner' },
  };
  const signedOut: Loadable<AuthStatus> = {
    status: 'loaded',
    value: { setupRequired: false, authenticated: false, username: null, name: null },
  };

  function createShell(statusAfterSignOut: Loadable<AuthStatus>) {
    const status = signal(authenticated);
    const navigate = vi.fn().mockResolvedValue(true);
    const auth = {
      status: status.asReadonly(),
      signOut: vi.fn().mockImplementation(() => {
        status.set(statusAfterSignOut);
        return Promise.resolve();
      }),
    };
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthFeature, useValue: auth },
        {
          provide: Router,
          useValue: {
            events: { pipe: () => ({ subscribe: () => ({ unsubscribe: () => undefined }) }) },
            url: '/overview',
            navigate,
          },
        },
        { provide: LocalizedText, useValue: { translate: (key: string) => key } },
        { provide: BreakpointService, useValue: { layout: signal('wide'), windowClass: signal('expanded') } },
      ],
    });
    const shell = TestBed.runInInjectionContext(() => new AppShellComponent());
    return { shell: shell as unknown as SignOutHandle, navigate };
  }

  it('given a successful sign out when signing out then it navigates to the sign-in page', async () => {
    const { shell, navigate } = createShell(signedOut);

    await shell.signOut();

    expect(navigate).toHaveBeenCalledWith(['/sign-in']);
  });

  it('given a failed sign out when signing out then it stays on the current page', async () => {
    const { shell, navigate } = createShell(authenticated);

    await shell.signOut();

    expect(navigate).not.toHaveBeenCalled();
  });
});
