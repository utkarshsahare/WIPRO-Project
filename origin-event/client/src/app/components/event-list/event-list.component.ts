import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { EventService, EventItem, Category } from '../../services/event.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-event-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="row" style="margin-bottom: 16px;">
      <h2 style="flex:1">Upcoming Events</h2>
      <input style="max-width: 220px; margin: 0;" placeholder="Search events…" [(ngModel)]="search" (keyup.enter)="load()">
      <select style="max-width: 200px; margin: 0;" [(ngModel)]="categoryId" (change)="load()">
        <option [ngValue]="undefined">All categories</option>
        <option *ngFor="let c of categories" [ngValue]="c.id">{{ c.name }}</option>
      </select>
      <button (click)="load()">Search</button>
    </div>

    <p class="muted" *ngIf="!events.length">No published events right now.</p>
    <div class="grid">
      <div class="card" *ngFor="let e of events">
        <span class="badge" [ngClass]="'badge-' + e.status">{{ e.status }}</span>
        <h3>{{ e.title }}</h3>
        <p class="muted">{{ e.categoryName }} · {{ e.startDate | date:'mediumDate' }}</p>
        <p *ngIf="e.venue">{{ e.isOnline ? 'Online + ' + e.venue : e.venue }}</p>
        <p *ngIf="e.isOnline && !e.venue">Online event</p>
        <p>
          <strong>{{ e.confirmedCount }}</strong> / {{ e.capacity }} seats filled
          <span *ngIf="e.waitlistedCount" class="muted">(+{{ e.waitlistedCount }} waitlisted)</span>
        </p>
        <a [routerLink]="['/events', e.id]">Details →</a>
      </div>
    </div>
  `
})
export class EventListComponent implements OnInit {
  events: EventItem[] = [];
  categories: Category[] = [];
  search = '';
  categoryId?: number;

  constructor(private eventsSvc: EventService, public auth: AuthService) {}

  ngOnInit(): void {
    this.load();
    this.eventsSvc.categories().subscribe(c => this.categories = c);
  }

  load(): void {
    this.eventsSvc.getPublished(this.search || undefined, this.categoryId)
      .subscribe(e => this.events = e);
  }
}
