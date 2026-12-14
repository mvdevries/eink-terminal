import { Injectable, inject } from '@angular/core';
import { AuthStatus, Credentials, OwnerSetup, PasswordChange } from '../../domain/auth/auth-status';
import { Result } from '../../domain/common/result';
import { AuthRepository } from '../../domain/repositories/auth-repository';
import { Api } from './generated/api';
import { changePassword } from './generated/fn/auth/change-password';
import { getAuthStatus } from './generated/fn/auth/get-auth-status';
import { login } from './generated/fn/auth/login';
import { logout } from './generated/fn/auth/logout';
import { setup } from './generated/fn/auth/setup';
import { updateProfile } from './generated/fn/auth/update-profile';
import { toAuthStatus } from './mappers/auth-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtAuthRepository extends AuthRepository {
  private readonly api = inject(Api);

  getStatus(): Promise<Result<AuthStatus>> {
    return toResult(async () => toAuthStatus(await this.api.invoke(getAuthStatus)));
  }

  setUp(owner: OwnerSetup): Promise<Result<void>> {
    const body = { username: owner.username, password: owner.password, name: owner.name };
    return toResult(() => this.api.invoke(setup, { body }));
  }

  signIn(credentials: Credentials): Promise<Result<void>> {
    const body = { username: credentials.username, password: credentials.password };
    return toResult(() => this.api.invoke(login, { body }));
  }

  signOut(): Promise<Result<void>> {
    return toResult(() => this.api.invoke(logout));
  }

  rename(name: string): Promise<Result<AuthStatus>> {
    return toResult(async () => toAuthStatus(await this.api.invoke(updateProfile, { body: { name } })));
  }

  changePassword(change: PasswordChange): Promise<Result<void>> {
    const body = { currentPassword: change.currentPassword, newPassword: change.newPassword };
    return toResult(() => this.api.invoke(changePassword, { body }));
  }
}
