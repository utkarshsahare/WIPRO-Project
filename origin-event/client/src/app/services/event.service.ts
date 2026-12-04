import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface Category { id: number; name: string; description?: string; }

export interface EventItem {
  id: number; title: string; description?: string;
  categoryId: number; categoryName?: string;
  startDate: string; endDate: string;
  venue?: string; isOnline: boolean; onlineLink?: string;
  capacity: number; waitlistCapacity: number; status: string;
  organiserName?: string; confirmedCount: number; waitlistedCount: number;
  publishedAt?: string;
}

export interface EventCreate {
  title: string; description?: string; categoryId: number;
  startDate: string; endDate: string;
  venue?: string; isOnline: boolean; onlineLink?: string;
  capacity: number; waitlistCapacity: number;
}

@Injectable({ providedIn: 'root' })
export class EventService {
  constructor(private http: HttpClient) {}

  getPublished(search?: string, categoryId?: number) {
    let params = new HttpParams();
    if (search) params = params.set('search', search);
    if (categoryId) params = params.set('categoryId', categoryId);
    return this.http.get<EventItem[]>(`${environment.apiUrl}/events`, { params });
  }

  getAll(status?: string, search?: string) {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    if (search) params = params.set('search', search);
    return this.http.get<EventItem[]>(`${environment.apiUrl}/events/all`, { params });
  }

  get(id: number) { return this.http.get<EventItem>(`${environment.apiUrl}/events/${id}`); }
  categories() { return this.http.get<Category[]>(`${environment.apiUrl}/events/categories`); }

  create(data: EventCreate) { return this.http.post<EventItem>(`${environment.apiUrl}/events`, data); }
  update(id: number, data: Partial<EventCreate>) { return this.http.put<EventItem>(`${environment.apiUrl}/events/${id}`, data); }
  publish(id: number) { return this.http.post(`${environment.apiUrl}/events/${id}/publish`, {}); }
  cancel(id: number) { return this.http.post(`${environment.apiUrl}/events/${id}/cancel`, {}); }
  delete(id: number) { return this.http.delete(`${environment.apiUrl}/events/${id}`); }
}
