import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest, User, RefreshTokenRequest } from '../models/auth.model';
import { TokenStorageService } from './token-storage.service';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly API_URL = environment.apiUrl;
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(
    private http: HttpClient,
    private tokenStorage: TokenStorageService
  ) {
    this.initializeAuth();
  }

  private initializeAuth(): void {
    // On app init, if we have a refresh token but no access token,
    // attempt silent renew
    const refreshToken = this.tokenStorage.getRefreshToken();
    if (refreshToken && !this.tokenStorage.getAccessToken()) {
      this.refreshToken().subscribe({
        error: () => {
          // Refresh failed, clear everything
          this.clearAuthData();
        }
      });
    }
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.API_URL}/auth/login`, request)
      .pipe(
        tap(response => {
          this.storeAuthData(response);
        })
      );
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.API_URL}/auth/register`, request);
    // Note: Registration no longer automatically logs the user in
    // User must explicitly login after registration
  }

  refreshToken(): Observable<AuthResponse> {
    const refreshToken = this.tokenStorage.getRefreshToken();
    if (!refreshToken) {
      throw new Error('No refresh token available');
    }

    const request: RefreshTokenRequest = { refreshToken };
    return this.http.post<AuthResponse>(`${this.API_URL}/auth/refresh`, request)
      .pipe(
        tap(response => {
          this.storeAuthData(response);
        })
      );
  }

  logout(): void {
    const refreshToken = this.tokenStorage.getRefreshToken();
    
    // Call revoke endpoint if refresh token exists
    if (refreshToken) {
      this.http.post(`${this.API_URL}/auth/revoke`, { refreshToken })
        .subscribe({
          error: (err) => console.error('Error revoking token:', err)
        });
    }

    this.clearAuthData();
  }

  private storeAuthData(response: AuthResponse): void {
    // Access token in memory (cleared on page refresh)
    this.tokenStorage.setAccessToken(response.token);
    
    // Refresh token in localStorage (persists across page refreshes)
    this.tokenStorage.setRefreshToken(response.refreshToken);
    
    // User data in sessionStorage (cleared when browser closes)
    sessionStorage.setItem('user', JSON.stringify(response.user));
    this.currentUserSubject.next(response.user);
  }

  private clearAuthData(): void {
    this.tokenStorage.clearAll();
    sessionStorage.removeItem('user');
    this.currentUserSubject.next(null);
  }

  getToken(): string | null {
    return this.tokenStorage.getAccessToken();
  }

  getRefreshToken(): string | null {
    return this.tokenStorage.getRefreshToken();
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }
}

