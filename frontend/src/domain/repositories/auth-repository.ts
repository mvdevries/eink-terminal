import { AuthStatus, Credentials, PasswordChange } from '../auth/auth-status';
import { Result } from '../common/result';

export abstract class AuthRepository {
  abstract getStatus(): Promise<Result<AuthStatus>>;
  abstract setUp(credentials: Credentials): Promise<Result<void>>;
  abstract signIn(credentials: Credentials): Promise<Result<void>>;
  abstract signOut(): Promise<Result<void>>;
  abstract changePassword(change: PasswordChange): Promise<Result<void>>;
}
