import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService, AdminUser } from '../../services/admin.service';
import { DashboardService, DashboardSummary, AttendanceRow } from '../../services/dashboard.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <h2>Admin Dashboard</h2>

    <div class="grid" *ngIf="summary">
      <div class="card"><div class="stat">{{ summary.totalEvents }}</div>Total Events</div>
      <div class="card"><div class="stat">{{ summary.publishedEvents }}</div>Published</div>
      <div class="card"><div class="stat">{{ summary.totalBookings }}</div>Confirmed Bookings</div>
      <div class="card"><div class="stat">{{ summary.totalUsers }}</div>Users</div>
      <div class="card"><div class="stat">{{ summary.totalParticipants }}</div>Participants</div>
      <div class="card"><div class="stat">{{ summary.totalOrganisers }}</div>Organisers</div>
    </div>

    <div class="card">
      <h3>Attendance Report (all events)</h3>
      <table>
        <thead><tr>
          <th>Event</th><th>Status</th><th>Capacity</th><th>Confirmed</th><th>Waitlisted</th><th>Attended</th>
        </tr></thead>
        <tbody>
          <tr *ngFor="let r of attendance">
            <td>{{ r.title }}</td>
            <td><span class="badge" [ngClass]="'badge-' + r.status">{{ r.status }}</span></td>
            <td>{{ r.capacity }}</td><td>{{ r.confirmed }}</td>
            <td>{{ r.waitlisted }}</td><td>{{ r.attended }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="card">
      <h3>User & Role Management</h3>
      <table>
        <thead><tr><th>Username</th><th>Name</th><th>Email</th><th>Roles</th><th></th></tr></thead>
        <tbody>
          <tr *ngFor="let u of users">
            <td>{{ u.username }}</td><td>{{ u.fullName }}</td><td>{{ u.email }}</td>
            <td>
              <label *ngFor="let r of allRoles" style="font-weight:400; margin-right:10px;">
                <input type="checkbox" style="width:auto" [checked]="u.roles.includes(r)"
                       (change)="toggleRole(u, r)"> {{ r }}
              </label>
            </td>
            <td><button class="secondary" (click)="lock(u)">Lock / Unlock</button></td>
          </tr>
        </tbody>
      </table>
    </div>
  `
})
export class AdminDashboardComponent implements OnInit {
  summary?: DashboardSummary;
  attendance: AttendanceRow[] = [];
  users: AdminUser[] = [];
  allRoles = ['Admin', 'Organiser', 'Participant'];

  constructor(private admin: AdminService, private dashboard: DashboardService) {}

  ngOnInit(): void {
    this.dashboard.summary().subscribe(s => this.summary = s);
    this.dashboard.attendance().subscribe(a => this.attendance = a);
    this.loadUsers();
  }

  loadUsers(): void {
    this.admin.users().subscribe(u => this.users = u);
  }

  toggleRole(u: AdminUser, role: string): void {
    const roles = u.roles.includes(role)
      ? u.roles.filter(r => r !== role)
      : [...u.roles, role];
    this.admin.setRoles(u.id, roles).subscribe(() => this.loadUsers());
  }

  lock(u: AdminUser): void {
    this.admin.toggleLock(u.id).subscribe();
  }
}
