import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { EventService, Category, EventItem } from '../../services/event.service';

@Component({
  selector: 'app-event-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card" style="max-width: 560px;">
      <h2>{{ isEdit ? 'Edit Event' : 'Create Event' }}</h2>
      <div class="error" *ngIf="error">{{ error }}</div>
      <form (ngSubmit)="save()">
        <label>Title</label>
        <input [(ngModel)]="model.title" name="title" required maxlength="150">
        <label>Description</label>
        <textarea rows="3" [(ngModel)]="model.description" name="description"></textarea>
        <label>Category</label>
        <select [(ngModel)]="model.categoryId" name="categoryId" required>
          <option *ngFor="let c of categories" [ngValue]="c.id">{{ c.name }}</option>
        </select>
        <label>Start</label>
        <input type="datetime-local" [(ngModel)]="model.startDate" name="startDate" required>
        <label>End</label>
        <input type="datetime-local" [(ngModel)]="model.endDate" name="endDate" required>
        <label><input type="checkbox" style="width:auto" [(ngModel)]="model.isOnline" name="isOnline"> Online event</label>
        <label *ngIf="!model.isOnline">Venue</label>
        <input *ngIf="!model.isOnline" [(ngModel)]="model.venue" name="venue">
        <label *ngIf="model.isOnline">Online Link</label>
        <input *ngIf="model.isOnline" [(ngModel)]="model.onlineLink" name="onlineLink">
        <label>Capacity</label>
        <input type="number" min="1" [(ngModel)]="model.capacity" name="capacity" required>
        <label>Waitlist Capacity</label>
        <input type="number" min="0" [(ngModel)]="model.waitlistCapacity" name="waitlistCapacity" required>
        <button type="submit" [disabled]="saving">{{ saving ? 'Saving…' : 'Save' }}</button>
        <button type="button" class="secondary" (click)="router.navigate(['/manage'])">Cancel</button>
      </form>
    </div>
  `
})
export class EventFormComponent implements OnInit {
  categories: Category[] = [];
  isEdit = false;
  saving = false;
  error = '';
  private eventId?: number;

  model = {
    title: '', description: '', categoryId: 1,
    startDate: '', endDate: '',
    venue: '', isOnline: false, onlineLink: '',
    capacity: 100, waitlistCapacity: 20
  };

  constructor(
    private eventsSvc: EventService, private route: ActivatedRoute, public router: Router) {}

  ngOnInit(): void {
    this.eventsSvc.categories().subscribe(c => {
      this.categories = c;
      if (c.length) this.model.categoryId = c[0].id;
    });
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit = true;
      this.eventId = Number(id);
      this.eventsSvc.get(this.eventId).subscribe((e: EventItem) => {
        this.model = {
          title: e.title, description: e.description ?? '', categoryId: e.categoryId,
          startDate: this.toLocal(e.startDate), endDate: this.toLocal(e.endDate),
          venue: e.venue ?? '', isOnline: e.isOnline, onlineLink: e.onlineLink ?? '',
          capacity: e.capacity, waitlistCapacity: e.waitlistCapacity
        };
      });
    }
  }

  save(): void {
    this.saving = true; this.error = '';
    const payload = {
      ...this.model,
      startDate: new Date(this.model.startDate).toISOString(),
      endDate: new Date(this.model.endDate).toISOString()
    };
    const req = this.isEdit
      ? this.eventsSvc.update(this.eventId!, payload)
      : this.eventsSvc.create(payload);
    req.subscribe({
      next: () => this.router.navigate(['/manage']),
      error: err => { this.error = err.error?.title ?? 'Save failed — check all required fields.'; this.saving = false; }
    });
  }

  private toLocal(iso: string): string {
    const d = new Date(iso);
    const pad = (n: number) => String(n).padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
  }
}
