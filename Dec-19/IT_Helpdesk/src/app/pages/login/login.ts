
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  username = '';
  password = '';
  errorMessage = '';

  constructor(
    private auth: AuthService,
    private router: Router
  ) {}

  login(): void {

    const success = this.auth.login(
      this.username,
      this.password
    );

    if (success) {
      this.router.navigate(['/dashboard']);
    } else {
      this.errorMessage = 'Invalid username or password';
    }
  }

  demoUser(): void {
    this.username = 'emilys';
    this.password = 'emilyspass';
    this.login();
  }

  demoAdmin(): void {
    this.username = 'demo-admin';
    this.password = 'adminpass';
    this.login();
  }
}
