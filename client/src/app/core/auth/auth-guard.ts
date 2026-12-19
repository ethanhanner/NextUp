import { inject } from '@angular/core';
import { CanActivateFn, CanMatchFn, Router } from '@angular/router';
import { AuthService } from './auth-service';

export const authenticatedMatchGuard: CanMatchFn = () => {
  const authService = inject(AuthService);
  return authService.isLoggedIn();
}

export const authGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isLoggedIn()) return true;

  return router.createUrlTree(['/login']);
};
