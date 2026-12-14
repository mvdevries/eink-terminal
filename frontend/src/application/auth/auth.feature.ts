import { Injectable, Signal, inject, signal } from '@angular/core';
import { AuthStatus, Credentials, OwnerSetup, PasswordChange } from '../../domain/auth/auth-status';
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

  setUp(owner: OwnerSetup): Promise<boolean> {
    return this.perform(
      () => this.repository.setUp(owner),
      () => {
        this.authenticatedAs(owner.username, owner.name);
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
        this.authenticatedAs(credentials.username, credentials.username);
        void this.refreshStatus();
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
        value: { setupRequired: false, authenticated: false, username: null, name: null },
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

  async rename(name: string): Promise<boolean> {
    this.busyState.set(true);
    const result = await this.repository.rename(name);
    this.busyState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return false;
    }
    this.statusState.set({ status: 'loaded', value: result.value });
    this.toasts.show({ kind: 'success', messageKey: 'settings.profile.saved' });
    return true;
  }

  private async refreshStatus(): Promise<void> {
    const result = await this.repository.getStatus();
    if (result.ok) {
      this.statusState.set({ status: 'loaded', value: result.value });
    }
  }

  private authenticatedAs(username: string, name: string): void {
    this.statusState.set({
      status: 'loaded',
      value: { setupRequired: false, authenticated: true, username, name },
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
