import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface DashboardSummary {
  totalEvents: number; publishedEvents: number; totalBookings: number;
  totalUsers: number; totalParticipants: number; totalOrganisers: number;
}

export interface AttendanceRow {
  eventId: number; title: string; status: string;
  capacity: number; confirmed: number; waitlisted: number; cancelled: number; attended: number;
}

@Injectable({ providedIn: 'root' })
export class DashboardService {
  constructor(private http: HttpClient) {}

  summary() { return this.http.get<DashboardSummary>(`${environment.apiUrl}/dashboard/summary`); }
  attendance(eventId?: number) {
    let params = new HttpParams();
    if (eventId) params = params.set('eventId', eventId);
    return this.http.get<AttendanceRow[]>(`${environment.apiUrl}/dashboard/attendance`, { params });
  }
}
