export interface AuthStatus {
  readonly setupRequired: boolean;
  readonly authenticated: boolean;
  readonly username: string | null;
  readonly name: string | null;
}

export interface Credentials {
  readonly username: string;
  readonly password: string;
}

export interface OwnerSetup extends Credentials {
  readonly name: string;
}

export interface PasswordChange {
  readonly currentPassword: string;
  readonly newPassword: string;
}
