import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="card" style="max-width: 420px; margin: 40px auto;">
      <h2>Login</h2>
      <div class="error" *ngIf="error">{{ error }}</div>
      <form (ngSubmit)="submit()">
        <label>Username or Email</label>
        <input [(ngModel)]="username" name="username" required>
        <label>Password</label>
        <input type="password" [(ngModel)]="password" name="password" required>
        <button type="submit" [disabled]="loading">{{ loading ? 'Signing in…' : 'Login' }}</button>
      </form>
      <p class="muted">No account? <a routerLink="/register">Register</a></p>
      <p class="muted">Demo: admin / Admin&#64;123 · organiser / Organiser&#64;123 · participant / Participant&#64;123</p>
    </div>
  `
})
export class LoginComponent {
  username = '';
  password = '';
  error = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.loading = true;
    this.error = '';
    this.auth.login(this.username, this.password).subscribe({
      next: () => this.router.navigate(['/events']),
      error: err => { this.error = err.error ?? 'Login failed'; this.loading = false; }
    });
  }
}
