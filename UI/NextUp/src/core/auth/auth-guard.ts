import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from '../../features/account/account-service';
import { ToastService } from '../notifications/toast-service';

export const authGuard: CanActivateFn = () => {
  const accountService = inject(AccountService);
  const toastService = inject(ToastService);
  const router = inject(Router);

  if (accountService.currentUser()) return true;
  else {
    toastService.error('Please login to continue.');
    return router.createUrlTree(['/login']);
  }
};
