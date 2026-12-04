import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="card" style="max-width: 420px; margin: 40px auto;">
      <h2>Register as Participant</h2>
      <div class="error" *ngIf="error">{{ error }}</div>
      <form (ngSubmit)="submit()">
        <label>Full Name</label>
        <input [(ngModel)]="fullName" name="fullName" required>
        <label>Username</label>
        <input [(ngModel)]="username" name="username" required>
        <label>Email</label>
        <input type="email" [(ngModel)]="email" name="email" required>
        <label>Password (min 6 chars)</label>
        <input type="password" [(ngModel)]="password" name="password" required>
        <button type="submit" [disabled]="loading">{{ loading ? 'Creating…' : 'Register' }}</button>
      </form>
      <p class="muted">Already registered? <a routerLink="/login">Login</a></p>
    </div>
  `
})
export class RegisterComponent {
  fullName = ''; username = ''; email = ''; password = '';
  error = ''; loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.loading = true;
    this.error = '';
    this.auth.register({ fullName: this.fullName, username: this.username, email: this.email, password: this.password })
      .subscribe({
        next: () => this.router.navigate(['/events']),
        error: err => {
          this.error = Array.isArray(err.error) ? err.error.join(', ') : (err.error ?? 'Registration failed');
          this.loading = false;
        }
      });
  }
}
