import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from './api.config';
import { AuthResponse, LoginRequest, RegisterRequest } from './models';

const STORAGE_KEY = 'jobtrack.session';

// Handles login, register and logout, and remembers the JWT in localStorage.
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  // A signal: any template that reads it updates automatically when it changes
  private readonly session = signal<AuthResponse | null>(readStoredSession());

  readonly currentUser = this.session.asReadonly();

  isLoggedIn(): boolean {
    const session = this.session();
    return session !== null && new Date(session.expiresAt).getTime() > Date.now();
  }

  get token(): string | null {
    return this.isLoggedIn() ? this.session()!.token : null;
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${API_BASE_URL}/auth/login`, request)
      .pipe(tap((response) => this.saveSession(response)));
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${API_BASE_URL}/auth/register`, request)
      .pipe(tap((response) => this.saveSession(response)));
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
    this.router.navigate(['/login']);
  }

  // Called after the profile is saved, so the header shows the new name
  updateFullName(fullName: string): void {
    const session = this.session();
    if (session) {
      this.saveSession({ ...session, fullName });
    }
  }

  private saveSession(session: AuthResponse): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    this.session.set(session);
  }
}

function readStoredSession(): AuthResponse | null {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? (JSON.parse(raw) as AuthResponse) : null;
  } catch {
    return null;
  }
}
