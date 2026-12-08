import { EventEmitter, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private apiUrl = environment.apiUrl + 'auth';
  userInfoUpdated = new EventEmitter<void>();

  constructor(private http: HttpClient, private router: Router) {}

  login(username: string, password: string): Observable<any> {
    return this.http
      .post<any>(`${this.apiUrl}/login`, { username, password })
      .pipe(
        tap((response) => {
          if (response && response.token) {
            localStorage.setItem('token', response.token);
            this.userInfoUpdated.emit();
          }
        })
      );
  }

  signup(username: string, emailAddress: string, password: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/signup`, { username, emailAddress, password });
  }

  logout(): void {
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }

  isAuthenticated(): boolean {
    const token = localStorage.getItem('token');
    if (!token) {
      return false;
    }
    try {
      const decodedToken: any = jwtDecode(token);
      return !!decodedToken?.exp && decodedToken.exp * 1000 > Date.now();
    } catch (error) {
      return false;
    }
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  refreshToken(): Observable<string> {
    return this.http
      .post<any>(`${this.apiUrl}/refresh`, {})
      .pipe(
        tap((response) => {
          if (response && response.token) {
            localStorage.setItem('token', response.token);
          }
        }),
        map((response) => response.token)
      );
  }

  isTokenExpiringSoon(thresholdMs = 5 * 60 * 1000): boolean {
    const token = this.getToken();
    if (!token) {
      return false;
    }
    try {
      const decodedToken: any = jwtDecode(token);
      return !!decodedToken?.exp && decodedToken.exp * 1000 - Date.now() < thresholdMs;
    } catch (error) {
      return false;
    }
  }

  getUserInfo(): {
    username: string | null;
    userId: string | null;
    role: string | null;
    expiration: number | null;
  } {
    const token = this.getToken();
    if (token) {
      try {
        const decodedToken: any = jwtDecode(token);
        return {
          username: decodedToken?.unique_name || null,
          userId: decodedToken?.nameid || null,
          role: decodedToken?.role || null,
          expiration: decodedToken?.exp || null
        };
      } catch (error) {
        console.error('Error decoding token:', error);
        return {
          username: null,
          userId: null,
          role: null,
          expiration: null
        };
      }
    }
    return {
      username: null,
      userId: null,
      role: null,
      expiration: null
    };
  }

  private refreshUserInfo(): void {
    const userInfo = this.getUserInfo();
  }
}
