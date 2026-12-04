import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BookingService, Booking } from '../../services/booking.service';

@Component({
  selector: 'app-my-bookings',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <h2>My Bookings</h2>
    <div class="error" *ngIf="error">{{ error }}</div>
    <p class="muted" *ngIf="!bookings.length">You have no bookings yet.
      <a routerLink="/events">Browse events</a>.</p>
    <table *ngIf="bookings.length">
      <thead><tr>
        <th>Event</th><th>Date</th><th>Status</th><th>Booked</th><th></th>
      </tr></thead>
      <tbody>
        <tr *ngFor="let b of bookings">
          <td><a [routerLink]="['/events', b.eventId]">{{ b.eventTitle }}</a></td>
          <td>{{ b.eventStartDate | date:'mediumDate' }}</td>
          <td>
            <span class="badge" [ngClass]="'badge-' + b.status">{{ b.status }}</span>
            <span *ngIf="b.queuePosition" class="muted"> #{{ b.queuePosition }}</span>
          </td>
          <td>{{ b.bookedAt | date:'mediumDate' }}</td>
          <td>
            <button *ngIf="b.status === 'Confirmed' || b.status === 'Waitlisted'"
                    class="danger" (click)="cancel(b)">Cancel</button>
          </td>
        </tr>
      </tbody>
    </table>
  `
})
export class MyBookingsComponent implements OnInit {
  bookings: Booking[] = [];
  error = '';

  constructor(private bookingsSvc: BookingService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.bookingsSvc.mine().subscribe(b => this.bookings = b);
  }

  cancel(b: Booking): void {
    if (!confirm(`Cancel your registration for "${b.eventTitle}"?`)) return;
    this.bookingsSvc.cancel(b.id).subscribe({
      next: () => this.load(),
      error: err => this.error = err.error?.message ?? 'Cancel failed'
    });
  }
}
