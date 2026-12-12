import { Injectable, Signal, inject, signal } from '@angular/core';
import { AuthStatus, Credentials, PasswordChange } from '../../domain/auth/auth-status';
import { MgmtError } from '../../domain/common/mgmt-error';
import { notImplemented } from '../../domain/not-implemented';
import { AuthRepository } from '../../domain/repositories/auth-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class AuthFeature {
  private readonly repository = inject(AuthRepository);
  private readonly statusState = signal<Loadable<AuthStatus>>(IDLE);
  private readonly busyState = signal(false);
  private readonly errorState = signal<MgmtError | undefined>(undefined);

  readonly status: Signal<Loadable<AuthStatus>> = this.statusState.asReadonly();
  readonly busy: Signal<boolean> = this.busyState.asReadonly();
  readonly error: Signal<MgmtError | undefined> = this.errorState.asReadonly();

  loadStatus(): Promise<void> {
    return notImplemented('AuthFeature.loadStatus', this.repository);
  }

  setUp(credentials: Credentials): Promise<boolean> {
    return notImplemented('AuthFeature.setUp', credentials);
  }

  signIn(credentials: Credentials): Promise<boolean> {
    return notImplemented('AuthFeature.signIn', credentials);
  }

  signOut(): Promise<void> {
    return notImplemented('AuthFeature.signOut');
  }

  changePassword(change: PasswordChange): Promise<boolean> {
    return notImplemented('AuthFeature.changePassword', change);
  }
}
