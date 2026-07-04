import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    // Check permissions if specified on the route
    const requiredPermission = route.data['permission'] as string;
    if (requiredPermission && !authService.hasPermission(requiredPermission)) {
      router.navigate(['/dashboard']); // Redirect if permission is missing
      return false;
    }

    // Check specific role if specified
    const requiredRole = route.data['role'] as string;
    if (requiredRole && !authService.hasRole(requiredRole as any)) {
      router.navigate(['/dashboard']); // Redirect if role doesn't match
      return false;
    }

    return true;
  }

  // Not logged in, redirect to login page
  router.navigate(['/auth/login'], { queryParams: { returnUrl: state.url } });
  return false;
};
