import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';

export interface AuthResponse {
  token: string;
  username: string;
  fullName: string;
  roles: string[];
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private tokenKey = 'ems_token';
  currentUser = signal<AuthResponse | null>(this.load());

  constructor(private http: HttpClient, private router: Router) {}

  register(data: { fullName: string; username: string; email: string; password: string }) {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/auth/register`, data)
      .pipe(tap(res => this.setSession(res)));
  }

  login(username: string, password: string) {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/auth/login`, { username, password })
      .pipe(tap(res => this.setSession(res)));
  }

  updateProfile(data: { fullName?: string; email?: string; newPassword?: string; currentPassword?: string }) {
    return this.http.put<AuthResponse>(`${environment.apiUrl}/auth/profile`, data)
      .pipe(tap(res => this.setSession(res)));
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean { return !!this.getToken(); }
  getToken(): string | null { return localStorage.getItem(this.tokenKey); }
  hasRole(role: string): boolean { return this.currentUser()?.roles?.includes(role) ?? false; }

  private setSession(res: AuthResponse): void {
    localStorage.setItem(this.tokenKey, res.token);
    this.currentUser.set(res);
  }

  private load(): AuthResponse | null {
    const t = localStorage.getItem(this.tokenKey);
    return t ? { token: t, username: '', fullName: '', roles: [] } : null;
  }
}
