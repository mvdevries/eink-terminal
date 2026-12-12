import { Injectable, Signal, inject, signal } from '@angular/core';
import { ApiToken, CreatedApiToken } from '../../domain/auth/api-token';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { ApiTokenRepository } from '../../domain/repositories/api-token-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class ApiTokensFeature {
  private readonly repository = inject(ApiTokenRepository);
  private readonly tokensState = signal<Loadable<readonly ApiToken[]>>(IDLE);
  private readonly createdTokenState = signal<CreatedApiToken | undefined>(undefined);

  readonly tokens: Signal<Loadable<readonly ApiToken[]>> = this.tokensState.asReadonly();
  readonly createdToken: Signal<CreatedApiToken | undefined> = this.createdTokenState.asReadonly();

  load(): Promise<void> {
    return notImplemented('ApiTokensFeature.load', this.repository);
  }

  create(name: string): Promise<boolean> {
    return notImplemented('ApiTokensFeature.create', name);
  }

  revoke(id: EntityId): Promise<boolean> {
    return notImplemented('ApiTokensFeature.revoke', id);
  }

  forgetCreatedToken(): void {
    this.createdTokenState.set(undefined);
  }
}
