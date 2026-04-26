import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { jwtDecode } from 'jwt-decode';

// Interfaces simples
export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  userId: number;
  email: string;
}

export interface User {
  id: number;
  email: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly API_URL = 'http://localhost:5555/api';
  private readonly TOKEN_KEY = 'auth_token';
  
  // Signal pour l'utilisateur connecté
  private currentUserSignal = signal<User | null>(null);
  public currentUser = this.currentUserSignal.asReadonly();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    this.initAuth();
  }

  // Initialisation au démarrage
  private initAuth(): void {
    const token = this.getToken();
    if (token) {
      this.setUserFromToken(token);
    }
  }

  // Décoder le token et mettre à jour l'utilisateur
  private setUserFromToken(token: string): void {
    try {
      const decoded: any = jwtDecode(token);
      
      const user: User = {
        id: decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
        email: decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
        role: decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
      };
      
      this.currentUserSignal.set(user);
    } catch (error) {
      console.error('Erreur décodage token:', error);
      this.logout();
    }
  }

  // Connexion
  login(credentials: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.API_URL}/auth/login`, credentials)
      .pipe(
        tap(response => {
          localStorage.setItem(this.TOKEN_KEY, response.token);
          this.setUserFromToken(response.token);
        })
      );
  }

  // Inscription
  register(userData: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.API_URL}/auth/register`, userData)
      .pipe(
        tap(response => {
          localStorage.setItem(this.TOKEN_KEY, response.token);
          this.setUserFromToken(response.token);
        })
      );
  }

  // Déconnexion
  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    this.currentUserSignal.set(null);
    this.router.navigate(['/login']);
  }

  // Vérifier si authentifié
  isAuthenticated(): boolean {
    return !!this.currentUserSignal();
  }

  // Récupérer le token
  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getUserId() : User | null {
    return this.currentUserSignal();
  }

  // Récupérer le rôle
  getUserRole(): string | null {
    return this.currentUserSignal()?.role || null;
  }
}