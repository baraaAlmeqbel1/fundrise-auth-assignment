import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export const backerGuard: CanActivateFn = () => {
  const router = inject(Router);

  const token = sessionStorage.getItem('token');
  const userJson = sessionStorage.getItem('user');

  if (!token || !userJson) {
    return router.createUrlTree(['/login']);
  }

  const user = JSON.parse(userJson);

   if (user.role === 'Admin') {
    return router.createUrlTree(['/admin/dashboard']);
  }

  if (user.role !== 'Backer') {
    return router.createUrlTree(['/']);
  }

  return true;
};