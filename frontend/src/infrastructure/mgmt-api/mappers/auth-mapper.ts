import { AuthStatus } from '../../../domain/auth/auth-status';
import { AuthStatusResponse } from '../generated/models/auth-status-response';

export function toAuthStatus(response: AuthStatusResponse): AuthStatus {
  return {
    setupRequired: response.setupRequired,
    authenticated: response.authenticated,
    username: response.username,
    name: response.name ?? response.username,
  };
}
