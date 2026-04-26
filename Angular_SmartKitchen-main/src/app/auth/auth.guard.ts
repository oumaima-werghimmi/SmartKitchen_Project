import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // Vérifier si l'utilisateur est authentifié
  if (authService.isAuthenticated()) {
    const user = authService.currentUser();
    
    // Si l'utilisateur essaie d'aller vers login/register mais qu'il est déjà connecté
    if (state.url === '/login' || state.url === '/register') {
      // Rediriger vers le dashboard approprié selon son rôle
      if (user?.role === 'ADMIN') {
        router.navigate(['/admin/dashboard']);
      } else {
        router.navigate(['/user/dashboard']);
      }
      return false;
    }
    
    // Vérification des rôles pour les routes protégées
    if (state.url.startsWith('/admin')) {
      if (user?.role === 'ADMIN') {
        return true;
      } else {
        router.navigate(['/user/dashboard']);
        return false;
      }
    }
    
    if (state.url.startsWith('/user')) {
      if (user?.role === 'USER' || user?.role === 'ADMIN') {
        return true;
      } else {
        router.navigate(['/login']);
        return false;
      }
    }
    
    return true;
  }

  // Si l'utilisateur n'est pas authentifié et essaie d'accéder à une route protégée
  if (state.url !== '/login' && state.url !== '/register') {
    router.navigate(['/login'], { 
      queryParams: { returnUrl: state.url }
    });
    return false;
  }

  // Autoriser l'accès aux pages publiques (login, register)
  return true;
};