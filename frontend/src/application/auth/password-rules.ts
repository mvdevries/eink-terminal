export const MINIMUM_PASSWORD_LENGTH = 12;

export type PasswordIssue = 'tooShort' | 'mismatch';

export function passwordIssue(password: string, repeat: string): PasswordIssue | undefined {
  if (password.length < MINIMUM_PASSWORD_LENGTH) {
    return 'tooShort';
  }
  if (password !== repeat) {
    return 'mismatch';
  }
  return undefined;
}
