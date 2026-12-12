import { Injectable, Signal, inject, signal } from '@angular/core';
import { AuthStatus, Credentials, PasswordChange } from '../../domain/auth/auth-status';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result } from '../../domain/common/result';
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

  async loadStatus(): Promise<void> {
    this.statusState.set({ status: 'loading' });
    const result = await this.repository.getStatus();
    this.statusState.set(
      result.ok ? { status: 'loaded', value: result.value } : { status: 'failed', error: result.error },
    );
  }

  clearError(): void {
    this.errorState.set(undefined);
  }

  setUp(credentials: Credentials): Promise<boolean> {
    return this.perform(
      () => this.repository.setUp(credentials),
      () => {
        this.authenticatedAs(credentials.username);
      },
    );
  }

  signIn(credentials: Credentials): Promise<boolean> {
    return this.perform(
      () => this.repository.signIn(credentials),
      () => {
        this.authenticatedAs(credentials.username);
      },
    );
  }

  async signOut(): Promise<void> {
    const result = await this.repository.signOut();
    if (result.ok) {
      this.statusState.set({
        status: 'loaded',
        value: { setupRequired: false, authenticated: false, username: null },
      });
    }
  }

  changePassword(change: PasswordChange): Promise<boolean> {
    return this.perform(
      () => this.repository.changePassword(change),
      () => undefined,
    );
  }

  private authenticatedAs(username: string): void {
    this.statusState.set({
      status: 'loaded',
      value: { setupRequired: false, authenticated: true, username },
    });
  }

  private async perform(operation: () => Promise<Result<void>>, onSuccess: () => void): Promise<boolean> {
    this.busyState.set(true);
    this.errorState.set(undefined);
    const result = await operation();
    this.busyState.set(false);
    if (!result.ok) {
      this.errorState.set(result.error);
      return false;
    }
    onSuccess();
    return true;
  }
}
