import { Injectable, Signal, inject, signal } from '@angular/core';
import { ApiToken, CreatedApiToken } from '../../domain/auth/api-token';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { ApiTokenRepository } from '../../domain/repositories/api-token-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class ApiTokensFeature {
  private readonly repository = inject(ApiTokenRepository);
  private readonly tokensState = signal<Loadable<readonly ApiToken[]>>(IDLE);
  private readonly createdTokenState = signal<CreatedApiToken | undefined>(undefined);
  private readonly busyState = signal(false);
  private readonly errorState = signal<MgmtError | undefined>(undefined);

  readonly tokens: Signal<Loadable<readonly ApiToken[]>> = this.tokensState.asReadonly();
  readonly createdToken: Signal<CreatedApiToken | undefined> = this.createdTokenState.asReadonly();
  readonly busy: Signal<boolean> = this.busyState.asReadonly();
  readonly error: Signal<MgmtError | undefined> = this.errorState.asReadonly();

  async load(): Promise<void> {
    this.tokensState.set({ status: 'loading' });
    const result = await this.repository.list();
    this.tokensState.set(
      result.ok ? { status: 'loaded', value: result.value } : { status: 'failed', error: result.error },
    );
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

  clearError(): void {
    this.errorState.set(undefined);
  }

  private async perform<Value>(operation: () => Promise<Result<Value>>): Promise<Result<Value>> {
    this.busyState.set(true);
    this.errorState.set(undefined);
    const result = await operation();
    this.busyState.set(false);
    if (!result.ok) {
      this.errorState.set(result.error);
    }
    return result;
  }
}
