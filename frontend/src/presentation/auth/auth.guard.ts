import { inject } from '@angular/core';
import { CanActivateChildFn, Router, UrlTree } from '@angular/router';
import { AuthStatus } from '../../domain/auth/auth-status';
import { AuthFeature } from '../../application/auth/auth.feature';

export const authGuard: CanActivateChildFn = async (): Promise<boolean | UrlTree> => {
  const auth = inject(AuthFeature);
  const router = inject(Router);

  if (!isAuthenticated(auth)) {
    await auth.loadStatus();
  }

  const state = auth.status();
  if (state.status !== 'loaded') {
    return true;
  }
  return destinationFor(state.value, router);
};

function isAuthenticated(auth: AuthFeature): boolean {
  const state = auth.status();
  return state.status === 'loaded' && state.value.authenticated;
}

function destinationFor(status: AuthStatus, router: Router): boolean | UrlTree {
  if (status.setupRequired) {
    return router.parseUrl('/setup');
  }
  return status.authenticated ? true : router.parseUrl('/sign-in');
}
