import { Component, OnInit } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from './services/auth.service';
import { NotificationService } from './services/notification.service';
import { interval, switchMap } from 'rxjs';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, CommonModule],
  template: `
    <nav>
      <span class="brand">Origin Event</span>
      <a routerLink="/events" routerLinkActive="active">Browse Events</a>
      <a *ngIf="auth.isLoggedIn()" routerLink="/my-bookings" routerLinkActive="active">My Bookings</a>
      <a *ngIf="auth.hasRole('Organiser') || auth.hasRole('Admin')" routerLink="/manage" routerLinkActive="active">Manage Events</a>
      <a *ngIf="auth.hasRole('Admin')" routerLink="/admin" routerLinkActive="active">Admin</a>
      <span class="spacer"></span>
      <a *ngIf="auth.isLoggedIn()" routerLink="/profile" routerLinkActive="active">
        {{ auth.currentUser()?.fullName }}
        <span *ngIf="unread > 0" class="badge badge-Waitlisted">{{ unread }}</span>
      </a>
      <a *ngIf="!auth.isLoggedIn()" routerLink="/login">Login</a>
      <a *ngIf="!auth.isLoggedIn()" routerLink="/register">Register</a>
      <button *ngIf="auth.isLoggedIn()" class="secondary" (click)="logout()">Logout</button>
    </nav>
    <div class="container">
      <router-outlet></router-outlet>
    </div>
  `
})
export class AppComponent implements OnInit {
  unread = 0;

  constructor(public auth: AuthService, private notifications: NotificationService) {}

  ngOnInit(): void {
    if (this.auth.isLoggedIn()) {
      interval(30000).pipe(switchMap(() => this.notifications.unreadCount()))
        .subscribe(n => this.unread = n);
      this.notifications.unreadCount().subscribe(n => this.unread = n);
    }
  }

  logout(): void {
    this.auth.logout();
  }
}
