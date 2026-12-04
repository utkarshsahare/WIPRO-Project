import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface AppNotification {
  id: number; type: string; title: string; message: string;
  eventId?: number; isRead: boolean; createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  constructor(private http: HttpClient) {}

  get() { return this.http.get<AppNotification[]>(`${environment.apiUrl}/notifications`); }
  unreadCount() { return this.http.get<number>(`${environment.apiUrl}/notifications/unread-count`); }
  markAllRead() { return this.http.post(`${environment.apiUrl}/notifications/mark-all-read`, {}); }
}
