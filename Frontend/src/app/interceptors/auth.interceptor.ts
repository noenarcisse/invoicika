import { Injectable } from '@angular/core';
import { HttpErrorResponse, HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, finalize, shareReplay, switchMap } from 'rxjs/operators';
import { AuthService } from 'src/app/services/auth.service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private refreshToken$?: Observable<string>;

  constructor(private authService: AuthService) {}

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    if (this.isAuthRequest(req.url)) {
      return next.handle(this.withToken(req));
    }

    const send = (token: string | null) =>
      next.handle(this.withToken(req, token)).pipe(
        catchError((error: HttpErrorResponse) => {
          if (error.status !== 401) {
            return throwError(() => error);
          }
          return this.refresh().pipe(
            switchMap((newToken) => next.handle(this.withToken(req, newToken))),
            catchError((refreshError) => {
              this.authService.logout();
              return throwError(() => refreshError);
            })
          );
        })
      );

    if (this.authService.isTokenExpiringSoon()) {
      return this.refresh().pipe(
        switchMap(() => send(this.authService.getToken())),
        catchError(() => send(this.authService.getToken()))
      );
    }

    return send(this.authService.getToken());
  }

  private isAuthRequest(url: string): boolean {
    return url.includes('/auth/');
  }

  private withToken(req: HttpRequest<any>, token?: string | null): HttpRequest<any> {
    const value = token !== undefined ? token : this.authService.getToken();
    return value
      ? req.clone({ headers: req.headers.set('Authorization', `Bearer ${value}`) })
      : req;
  }

  private refresh(): Observable<string> {
    this.refreshToken$ ??= this.authService.refreshToken().pipe(
      shareReplay(1),
      finalize(() => (this.refreshToken$ = undefined))
    );
    return this.refreshToken$;
  }
}
