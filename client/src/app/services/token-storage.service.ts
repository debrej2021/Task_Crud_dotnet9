import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TokenStorageService {
  private accessToken: string | null = null;
  private readonly REFRESH_TOKEN_KEY = 'refreshToken'; // Only refresh token in localStorage

  constructor() {
    // On app init, check if we have a refresh token but no access token
    // This handles page refresh scenarios
  }

  // Access Token (in memory only - cleared on page refresh)
  setAccessToken(token: string): void {
    this.accessToken = token;
  }

  getAccessToken(): string | null {
    return this.accessToken;
  }

  clearAccessToken(): void {
    this.accessToken = null;
  }

  // Refresh Token (in localStorage for persistence across page refreshes)
  // Using httpOnly cookie would be better, but requires backend changes
  setRefreshToken(token: string): void {
    localStorage.setItem(this.REFRESH_TOKEN_KEY, token);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.REFRESH_TOKEN_KEY);
  }

  clearRefreshToken(): void {
    localStorage.removeItem(this.REFRESH_TOKEN_KEY);
  }

  // Clear all tokens
  clearAll(): void {
    this.clearAccessToken();
    this.clearRefreshToken();
  }

  // Check if we have valid tokens
  hasTokens(): boolean {
    return !!this.accessToken || !!this.getRefreshToken();
  }
}


