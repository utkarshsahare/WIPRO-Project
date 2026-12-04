import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface Booking {
  id: number; eventId: number; eventTitle: string; eventStartDate: string;
  status: string; bookedAt: string; queuePosition?: number;
}

export interface BookingResult {
  success: boolean; message: string; booking?: Booking;
}

@Injectable({ providedIn: 'root' })
export class BookingService {
  constructor(private http: HttpClient) {}

  book(eventId: number) { return this.http.post<BookingResult>(`${environment.apiUrl}/bookings/events/${eventId}`, {}); }
  cancel(bookingId: number) { return this.http.delete<BookingResult>(`${environment.apiUrl}/bookings/${bookingId}`); }
  mine() { return this.http.get<Booking[]>(`${environment.apiUrl}/bookings/mine`); }
  forEvent(eventId: number) { return this.http.get<Booking[]>(`${environment.apiUrl}/bookings/events/${eventId}`); }
  markAttended(bookingId: number) { return this.http.post<BookingResult>(`${environment.apiUrl}/bookings/${bookingId}/attend`, {}); }
}
