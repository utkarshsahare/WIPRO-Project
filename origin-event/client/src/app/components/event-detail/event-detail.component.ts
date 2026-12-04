import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { EventService, EventItem } from '../../services/event.service';
import { BookingService } from '../../services/booking.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-event-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="card" *ngIf="event">
      <span class="badge" [ngClass]="'badge-' + event.status">{{ event.status }}</span>
      <h2>{{ event.title }}</h2>
      <p class="muted">
        {{ event.categoryName }} · {{ event.startDate | date:'medium' }} — {{ event.endDate | date:'medium' }}
      </p>
      <p *ngIf="event.description">{{ event.description }}</p>
      <p><strong>Location:</strong> {{ event.isOnline ? 'Online' : 'In person' }}
        <span *ngIf="event.venue"> · {{ event.venue }}</span>
        <a *ngIf="event.isOnline && event.onlineLink" [href]="event.onlineLink" target="_blank">Join link</a></p>
      <p><strong>Capacity:</strong> {{ event.confirmedCount }}/{{ event.capacity }} confirmed,
        {{ event.waitlistedCount }} on waitlist</p>
      <p class="muted">Organised by {{ event.organiserName }}</p>

      <div class="error" *ngIf="error">{{ error }}</div>
      <div class="success" *ngIf="message">{{ message }}</div>

      <button *ngIf="canBook" [disabled]="booking"
              (click)="book()">
        {{ event.confirmedCount >= event.capacity ? 'Join Waitlist' : 'Book Now' }}
      </button>
      <p class="muted" *ngIf="!auth.isLoggedIn()">
        <a routerLink="/login">Login</a> to book this event.
      </p>
    </div>
  `
})
export class EventDetailComponent implements OnInit {
  event?: EventItem;
  error = '';
  message = '';
  booking = false;

  constructor(
    private route: ActivatedRoute, private router: Router,
    private eventsSvc: EventService, private bookings: BookingService, public auth: AuthService) {}

  get canBook(): boolean {
    return this.auth.isLoggedIn() && this.event?.status === 'Published'
      && !this.auth.hasRole('Admin');
  }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.eventsSvc.get(id).subscribe(e => this.event = e);
  }

  book(): void {
    if (!this.event) return;
    this.booking = true; this.error = ''; this.message = '';
    this.bookings.book(this.event.id).subscribe({
      next: res => {
        this.message = res.message;
        this.booking = false;
        setTimeout(() => this.router.navigate(['/my-bookings']), 1200);
      },
      error: err => { this.error = err.error?.message ?? 'Booking failed'; this.booking = false; }
    });
  }
}
