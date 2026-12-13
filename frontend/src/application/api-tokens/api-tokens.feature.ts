import { Injectable, Signal, inject, signal } from '@angular/core';
import { ApiToken, CreatedApiToken } from '../../domain/auth/api-token';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { ApiTokenRepository } from '../../domain/repositories/api-token-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

@Injectable({ providedIn: 'root' })
export class ApiTokensFeature {
  private readonly repository = inject(ApiTokenRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly tokensState = signal<Loadable<readonly ApiToken[]>>(IDLE);
  private readonly createdTokenState = signal<CreatedApiToken | undefined>(undefined);
  private readonly busyState = signal(false);

  readonly tokens: Signal<Loadable<readonly ApiToken[]>> = this.tokensState.asReadonly();
  readonly createdToken: Signal<CreatedApiToken | undefined> = this.createdTokenState.asReadonly();
  readonly busy: Signal<boolean> = this.busyState.asReadonly();

  async load(): Promise<void> {
    this.tokensState.set({ status: 'loading' });
    const result = await this.repository.list();
    if (!result.ok) {
      this.tokensState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.tokensState.set({ status: 'loaded', value: result.value });
  }

  async create(name: string): Promise<boolean> {
    const result = await this.perform(() => this.repository.create(name));
    if (!result.ok) {
      return false;
    }
    this.createdTokenState.set(result.value);
    await this.load();
    return true;
  }

  async revoke(id: EntityId): Promise<boolean> {
    const result = await this.perform(() => this.repository.revoke(id));
    if (!result.ok) {
      return false;
    }
    await this.load();
    return true;
  }

  forgetCreatedToken(): void {
    this.createdTokenState.set(undefined);
  }

  private async perform<Value>(operation: () => Promise<Result<Value>>): Promise<Result<Value>> {
    this.busyState.set(true);
    const result = await operation();
    this.busyState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
    }
    return result;
  }
}
