import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class AdminGuard implements CanActivate {
  constructor(private router: Router) {}

  canActivate(): boolean {
    const token = sessionStorage.getItem('token');
    const userJson = sessionStorage.getItem('user');

    if (!token || !userJson) {
      this.router.navigate(['/login']);
      return false;
    }

    try {
      const user = JSON.parse(userJson);
      if (user.role === 'Admin') {
        return true;
      }
      this.router.navigate(['/']);
      return false;
    } catch {
      this.router.navigate(['/login']);
      return false;
    }
  }
}