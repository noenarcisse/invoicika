import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root',
})
export class UserEditGuard implements CanActivate {
  constructor(private authService: AuthService, private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/login']);
      return false;
    }

    const { role, userId } = this.authService.getUserInfo();
    const targetUserId = route.paramMap.get('userId');
    if (role === 'Admin' || userId === targetUserId) {
      return true;
    }

    this.router.navigate(['/dashboard']);
    return false;
  }
}
