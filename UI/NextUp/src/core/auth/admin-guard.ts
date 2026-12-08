import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from '../../features/account/account-service';
import { ToastService } from '../notifications/toast-service';

export const adminGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AccountService);
  const toast = inject(ToastService);
  const router = inject(Router);

  if (accountService.isAdmin() || accountService.isModerator()) {
      return true;
  } else {
    toast.error('You are not authorized to access this page.');
    return router.createUrlTree(['/']);
  }
};
