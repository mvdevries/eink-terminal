import { AuthStatus, Credentials, PasswordChange } from '../../domain/auth/auth-status';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result, failure, success } from '../../domain/common/result';
import { AuthRepository } from '../../domain/repositories/auth-repository';

export class FakeAuthRepository extends AuthRepository {
  status: AuthStatus = { setupRequired: true, authenticated: false, username: null };
  failure: MgmtError | undefined = undefined;
  readonly setUpCalls: Credentials[] = [];
  readonly signInCalls: Credentials[] = [];
  readonly passwordChanges: PasswordChange[] = [];
  signOutCalls = 0;

  getStatus(): Promise<Result<AuthStatus>> {
    return Promise.resolve(this.failure ? failure(this.failure) : success(this.status));
  }

  setUp(credentials: Credentials): Promise<Result<void>> {
    this.setUpCalls.push(credentials);
    return Promise.resolve(this.outcome());
  }

  signIn(credentials: Credentials): Promise<Result<void>> {
    this.signInCalls.push(credentials);
    return Promise.resolve(this.outcome());
  }

  signOut(): Promise<Result<void>> {
    this.signOutCalls += 1;
    return Promise.resolve(this.outcome());
  }

  changePassword(change: PasswordChange): Promise<Result<void>> {
    this.passwordChanges.push(change);
    return Promise.resolve(this.outcome());
  }

  private outcome(): Result<void> {
    return this.failure ? failure(this.failure) : success(undefined);
  }
}
