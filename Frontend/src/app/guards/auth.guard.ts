import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root',
})
export class AuthGuard implements CanActivate {
  constructor(private authService: AuthService, private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/login']);
      return false;
    }

    const roles = route.data['roles'] as string[] | undefined;
    const role = this.authService.getUserInfo().role;
    if (roles?.length && (!role || !roles.includes(role))) {
      this.router.navigate(['/dashboard']);
      return false;
    }

    return true;
  }
}
