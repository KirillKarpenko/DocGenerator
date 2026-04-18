import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { LoginModel, RegisterModel, UserDto, Role } from '../models/models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private baseUrl = environment.apiUrl;
  private tokenKey = 'dg_token';
  private userKey = 'dg_user';

  currentUser$ = new BehaviorSubject<UserDto | null>(this.getStoredUser());

  constructor(private http: HttpClient) {}

  login(model: LoginModel): Observable<string> {
    // API returns a plain JWT string (text/plain), not JSON
    return this.http
      .post(`${this.baseUrl}/api/Account/Login`, model, { responseType: 'text' })
      .pipe(
        tap((token: string) => {
          localStorage.setItem(this.tokenKey, token);
          const user = this.decodeUserFromToken(token);
          if (user) {
            localStorage.setItem(this.userKey, JSON.stringify(user));
            this.currentUser$.next(user);
          }
        })
      );
  }

  register(model: RegisterModel): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/Account/Register`, model);
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
    this.currentUser$.next(null);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) return false;
    // Also check token expiry
    try {
      const payload = this.parseJwtPayload(token);
      if (payload?.['exp'] && payload['exp'] * 1000 < Date.now()) {
        this.logout();
        return false;
      }
    } catch { /* ignore decode errors */ }
    return true;
  }

  /**
   * Decodes the JWT payload and maps standard .NET claims to UserDto.
   * Common claim keys from ASP.NET Core identity:
   *   sub              → id
   *   unique_name      → username
   *   email            → email
   *   http://schemas.microsoft.com/ws/2008/06/identity/claims/role → role
   */
  private decodeUserFromToken(token: string): UserDto | null {
    try {
      const payload = this.parseJwtPayload(token);
      const roleRaw: string =
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
        payload['role'] ??
        '0';
      const role: Role = roleRaw === 'Admin' || roleRaw === '1' ? Role.Admin : Role.User;

      return {
        id:       payload['sub']         ?? '',
        username: payload['unique_name'] ?? payload['name'] ?? '',
        email:    payload['email']       ?? '',
        role,
      };
    } catch {
      return null;
    }
  }

  private parseJwtPayload(token: string): Record<string, any> {
    const base64Url = token.split('.')[1];
    const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
    const json = decodeURIComponent(
      atob(base64)
        .split('')
        .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
        .join('')
    );
    return JSON.parse(json);
  }

  private getStoredUser(): UserDto | null {
    const raw = localStorage.getItem(this.userKey);
    return raw ? JSON.parse(raw) : null;
  }
}
