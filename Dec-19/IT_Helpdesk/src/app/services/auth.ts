
import { Injectable, signal } from '@angular/core';

export interface User {
  username: string;
  role: 'admin' | 'user';
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  currentUser = signal<User | null>(
    this.getSavedUser()
  );

  private getSavedUser(): User | null {
    const saved = localStorage.getItem('helpdeskUser');
    return saved ? JSON.parse(saved) : null;
  }

  login(username: string, password: string): boolean {

    if (username === 'demo-admin' && password === 'adminpass') {
      const user: User = {
        username: 'demo-admin',
        role: 'admin'
      };

      this.setUser(user);
      return true;
    }

    if (username === 'emilys' && password === 'emilyspass') {
      const user: User = {
        username: 'emilys',
        role: 'user'
      };

      this.setUser(user);
      return true;
    }

    return false;
  }

  private setUser(user: User): void {
    localStorage.setItem('helpdeskUser', JSON.stringify(user));
    this.currentUser.set(user);
  }

  logout(): void {
    localStorage.removeItem('helpdeskUser');
    this.currentUser.set(null);
  }

  isLoggedIn(): boolean {
    return this.currentUser() !== null;
  }

  isAdmin(): boolean {
    return this.currentUser()?.role === 'admin';
  }
}
