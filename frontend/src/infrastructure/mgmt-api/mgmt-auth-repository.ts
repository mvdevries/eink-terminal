import { Injectable, inject } from '@angular/core';
import { AuthStatus, Credentials, PasswordChange } from '../../domain/auth/auth-status';
import { Result } from '../../domain/common/result';
import { notImplemented } from '../../domain/not-implemented';
import { AuthRepository } from '../../domain/repositories/auth-repository';
import { Api } from './generated/api';

@Injectable()
export class MgmtAuthRepository extends AuthRepository {
  private readonly api = inject(Api);

  getStatus(): Promise<Result<AuthStatus>> {
    return notImplemented('MgmtAuthRepository.getStatus', this.api);
  }

  setUp(credentials: Credentials): Promise<Result<void>> {
    return notImplemented('MgmtAuthRepository.setUp', this.api, credentials);
  }

  signIn(credentials: Credentials): Promise<Result<void>> {
    return notImplemented('MgmtAuthRepository.signIn', this.api, credentials);
  }

  signOut(): Promise<Result<void>> {
    return notImplemented('MgmtAuthRepository.signOut', this.api);
  }

  changePassword(change: PasswordChange): Promise<Result<void>> {
    return notImplemented('MgmtAuthRepository.changePassword', this.api, change);
  }
}
