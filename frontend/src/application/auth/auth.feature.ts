import { Injectable, Signal, inject, signal } from '@angular/core';
import { AuthStatus, Credentials, PasswordChange } from '../../domain/auth/auth-status';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result } from '../../domain/common/result';
import { AuthRepository } from '../../domain/repositories/auth-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';
import { isInvalidCredentials, signInErrorKey } from './auth-error-keys';

@Injectable({ providedIn: 'root' })
export class AuthFeature {
  private readonly repository = inject(AuthRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly statusState = signal<Loadable<AuthStatus>>(IDLE);
  private readonly busyState = signal(false);
  private readonly errorState = signal<MgmtError | undefined>(undefined);

  readonly status: Signal<Loadable<AuthStatus>> = this.statusState.asReadonly();
  readonly busy: Signal<boolean> = this.busyState.asReadonly();
  readonly error: Signal<MgmtError | undefined> = this.errorState.asReadonly();

  async loadStatus(): Promise<void> {
    this.statusState.set({ status: 'loading' });
    const result = await this.repository.getStatus();
    if (!result.ok) {
      this.statusState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.statusState.set({ status: 'loaded', value: result.value });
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
      (error) => {
        this.toasts.showError(error);
      },
    );
  }

  signIn(credentials: Credentials): Promise<boolean> {
    return this.perform(
      () => this.repository.signIn(credentials),
      () => {
        this.authenticatedAs(credentials.username);
      },
      (error) => {
        this.toasts.show({ kind: 'error', messageKey: signInErrorKey(error) });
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
      (error) => {
        this.showPasswordChangeFailure(error);
      },
    );
  }

  private authenticatedAs(username: string): void {
    this.statusState.set({
      status: 'loaded',
      value: { setupRequired: false, authenticated: true, username },
    });
  }

  private showPasswordChangeFailure(error: MgmtError): void {
    if (isInvalidCredentials(error)) {
      this.errorState.set(error);
      return;
    }
    this.toasts.showError(error);
  }

  private async perform(
    operation: () => Promise<Result<void>>,
    onSuccess: () => void,
    onFailure: (error: MgmtError) => void,
  ): Promise<boolean> {
    this.busyState.set(true);
    this.errorState.set(undefined);
    const result = await operation();
    this.busyState.set(false);
    if (!result.ok) {
      onFailure(result.error);
      return false;
    }
    onSuccess();
    return true;
  }
}
