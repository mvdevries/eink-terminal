import { AuthStatus, Credentials, OwnerSetup, PasswordChange } from '../../domain/auth/auth-status';
import { MgmtError } from '../../domain/common/mgmt-error';
import { Result, failure, success } from '../../domain/common/result';
import { AuthRepository } from '../../domain/repositories/auth-repository';

export class FakeAuthRepository extends AuthRepository {
  status: AuthStatus = { setupRequired: true, authenticated: false, username: null, name: null };
  failure: MgmtError | undefined = undefined;
  readonly setUpCalls: OwnerSetup[] = [];
  readonly renames: string[] = [];
  readonly signInCalls: Credentials[] = [];
  readonly passwordChanges: PasswordChange[] = [];
  signOutCalls = 0;

  getStatus(): Promise<Result<AuthStatus>> {
    return Promise.resolve(this.failure ? failure(this.failure) : success(this.status));
  }

  setUp(owner: OwnerSetup): Promise<Result<void>> {
    this.setUpCalls.push(owner);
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

  rename(name: string): Promise<Result<AuthStatus>> {
    this.renames.push(name);
    const renamed: AuthStatus = { ...this.status, name };
    return Promise.resolve(this.failure ? failure(this.failure) : success(renamed));
  }

  private outcome(): Result<void> {
    return this.failure ? failure(this.failure) : success(undefined);
  }
}
