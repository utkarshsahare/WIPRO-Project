import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { NotificationService, AppNotification } from '../../services/notification.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card" style="max-width: 480px;">
      <h2>My Profile</h2>
      <div class="success" *ngIf="message">{{ message }}</div>
      <div class="error" *ngIf="error">{{ error }}</div>
      <form (ngSubmit)="save()">
        <label>Full Name</label>
        <input [(ngModel)]="fullName" name="fullName">
        <label>Email</label>
        <input type="email" [(ngModel)]="email" name="email">
        <label>New Password (optional)</label>
        <input type="password" [(ngModel)]="newPassword" name="newPassword">
        <label>Current Password (required to change password)</label>
        <input type="password" [(ngModel)]="currentPassword" name="currentPassword">
        <button type="submit">Save</button>
      </form>
    </div>

    <div class="card">
      <div class="row">
        <h2 style="flex:1">Notifications</h2>
        <button class="secondary" (click)="markAllRead()">Mark all read</button>
      </div>
      <p class="muted" *ngIf="!notifications.length">No notifications yet.</p>
      <div *ngFor="let n of notifications" class="card" [style.opacity]="n.isRead ? 0.6 : 1">
        <strong>{{ n.title }}</strong>
        <p>{{ n.message }}</p>
        <span class="muted">{{ n.createdAt | date:'medium' }}</span>
      </div>
    </div>
  `
})
export class ProfileComponent {
  fullName = ''; email = ''; newPassword = ''; currentPassword = '';
  message = ''; error = '';
  notifications: AppNotification[] = [];

  constructor(private auth: AuthService, private notificationsSvc: NotificationService) {
    const u = this.auth.currentUser();
    this.fullName = u?.fullName ?? '';
  }

  ngOnInit(): void {
    this.notificationsSvc.get().subscribe(n => this.notifications = n);
  }

  save(): void {
    this.message = ''; this.error = '';
    this.auth.updateProfile({
      fullName: this.fullName, email: this.email,
      newPassword: this.newPassword || undefined,
      currentPassword: this.currentPassword || undefined
    }).subscribe({
      next: () => { this.message = 'Profile updated.'; this.newPassword = ''; this.currentPassword = ''; },
      error: err => this.error = Array.isArray(err.error) ? err.error.join(', ') : (err.error ?? 'Update failed')
    });
  }

  markAllRead(): void {
    this.notificationsSvc.markAllRead().subscribe(() =>
      this.notifications = this.notifications.map(n => ({ ...n, isRead: true })));
  }
}
