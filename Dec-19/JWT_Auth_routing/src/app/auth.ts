
import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { tap, switchMap, catchError, throwError } from 'rxjs';

interface LoginResponse {
  accessToken: string;
}

interface UserProfile {
  username: string;
  firstName: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  http = inject(HttpClient);

  platformId = inject(PLATFORM_ID);

  isBrowser = isPlatformBrowser(this.platformId);

  token = signal(
    this.isBrowser
      ? localStorage.getItem('accessToken') ?? ''
      : ''
  );

  role = signal(
    this.isBrowser
      ? localStorage.getItem('role') ?? ''
      : ''
  );

  isLoggedIn = computed(() => this.token() !== '');

  login(username: string, password: string) {

    return this.http.post<LoginResponse>(
      'https://dummyjson.com/auth/login',
      {
        username,
        password
      }
    ).pipe(

      tap(response => {

        if (this.isBrowser) {
          localStorage.setItem('accessToken', response.accessToken);
        }

        this.token.set(response.accessToken);

      }),

      switchMap(() =>
        this.http.get<UserProfile>(
          'https://dummyjson.com/auth/me'
        )
      ),

      tap(user => {

        this.role.set(user.role);

        if (this.isBrowser) {
          localStorage.setItem('role', user.role);
        }

      }),

      catchError(error => {

        this.logout();

        return throwError(() => error);

      })

    );

  }

  logout() {

    if (this.isBrowser) {
      localStorage.removeItem('accessToken');
      localStorage.removeItem('role');
    }

    this.token.set('');
    this.role.set('');

  }

}
