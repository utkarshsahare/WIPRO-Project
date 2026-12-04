import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { EventService, EventItem } from '../../services/event.service';
import { BookingService, Booking } from '../../services/booking.service';
import { DashboardService, AttendanceRow } from '../../services/dashboard.service';

@Component({
  selector: 'app-organiser-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="row">
      <h2 style="flex:1">My Events</h2>
      <a routerLink="/manage/new"><button>Create Event</button></a>
    </div>

    <div class="row" style="margin-bottom: 12px;">
      <select style="max-width: 180px; margin: 0;" [(ngModel)]="status" (change)="load()">
        <option value="">All statuses</option>
        <option>Draft</option><option>Published</option><option>Cancelled</option><option>Completed</option>
      </select>
    </div>

    <table>
      <thead><tr>
        <th>Title</th><th>Status</th><th>Seats</th><th>Actions</th>
      </tr></thead>
      <tbody>
        <tr *ngFor="let e of events">
          <td>{{ e.title }}<br><span class="muted">{{ e.startDate | date:'mediumDate' }}</span></td>
          <td><span class="badge" [ngClass]="'badge-' + e.status">{{ e.status }}</span></td>
          <td>{{ e.confirmedCount }}/{{ e.capacity }}
            <span *ngIf="e.waitlistedCount" class="muted">(+{{ e.waitlistedCount }} WL)</span></td>
          <td class="row">
            <a [routerLink]="['/manage', e.id, 'edit']"><button class="secondary">Edit</button></a>
            <button *ngIf="e.status === 'Draft'" (click)="publish(e)">Publish</button>
            <button *ngIf="e.status !== 'Cancelled'" class="danger" (click)="cancelEvent(e)">Cancel Event</button>
            <button class="secondary" (click)="viewBookings(e)">Bookings</button>
          </td>
        </tr>
      </tbody>
    </table>

    <div class="card" *ngIf="selectedEvent">
      <div class="row">
        <h3 style="flex:1">Registrations: {{ selectedEvent.title }}</h3>
        <button class="secondary" (click)="selectedEvent = undefined">Close</button>
      </div>
      <table>
        <thead><tr><th>#</th><th>Status</th><th>Booked At</th><th></th></tr></thead>
        <tbody>
          <tr *ngFor="let b of eventBookings">
            <td>{{ b.id }}</td>
            <td><span class="badge" [ngClass]="'badge-' + b.status">{{ b.status }}</span></td>
            <td>{{ b.bookedAt | date:'medium' }}</td>
            <td>
              <button *ngIf="b.status === 'Confirmed'" (click)="attend(b)">Mark Attended</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="card" *ngIf="attendance.length">
      <h3>Attendance Report</h3>
      <table>
        <thead><tr>
          <th>Event</th><th>Capacity</th><th>Confirmed</th><th>Waitlisted</th><th>Cancelled</th><th>Attended</th>
        </tr></thead>
        <tbody>
          <tr *ngFor="let r of attendance">
            <td>{{ r.title }}</td><td>{{ r.capacity }}</td><td>{{ r.confirmed }}</td>
            <td>{{ r.waitlisted }}</td><td>{{ r.cancelled }}</td><td>{{ r.attended }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  `
})
export class OrganiserDashboardComponent implements OnInit {
  events: EventItem[] = [];
  attendance: AttendanceRow[] = [];
  eventBookings: Booking[] = [];
  selectedEvent?: EventItem;
  status = '';

  constructor(
    private eventsSvc: EventService, private bookingsSvc: BookingService,
    private dashboardSvc: DashboardService) {}

  ngOnInit(): void {
    this.load();
    this.dashboardSvc.attendance().subscribe(a => this.attendance = a);
  }

  load(): void {
    this.eventsSvc.getAll(this.status || undefined).subscribe(e => this.events = e);
  }

  publish(e: EventItem): void {
    this.eventsSvc.publish(e.id).subscribe(() => this.load());
  }

  cancelEvent(e: EventItem): void {
    if (!confirm(`Cancel event "${e.title}"? All confirmed participants will be notified.`)) return;
    this.eventsSvc.cancel(e.id).subscribe(() => this.load());
  }

  viewBookings(e: EventItem): void {
    this.selectedEvent = e;
    this.bookingsSvc.forEvent(e.id).subscribe(b => this.eventBookings = b);
  }

  attend(b: Booking): void {
    this.bookingsSvc.markAttended(b.id).subscribe(() => this.selectedEvent && this.viewBookings(this.selectedEvent!));
  }
}
