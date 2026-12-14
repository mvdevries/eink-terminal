import { AuthStatus, Credentials, OwnerSetup, PasswordChange } from '../auth/auth-status';
import { Result } from '../common/result';

export abstract class AuthRepository {
  abstract getStatus(): Promise<Result<AuthStatus>>;
  abstract setUp(setup: OwnerSetup): Promise<Result<void>>;
  abstract signIn(credentials: Credentials): Promise<Result<void>>;
  abstract signOut(): Promise<Result<void>>;
  abstract changePassword(change: PasswordChange): Promise<Result<void>>;
  abstract rename(name: string): Promise<Result<AuthStatus>>;
}
