import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface AdminUser {
  id: string; username: string; email: string; fullName: string; roles: string[];
}

@Injectable({ providedIn: 'root' })
export class AdminService {
  constructor(private http: HttpClient) {}

  users() { return this.http.get<AdminUser[]>(`${environment.apiUrl}/admin/users`); }
  setRoles(userId: string, roles: string[]) {
    return this.http.post(`${environment.apiUrl}/admin/users/${userId}/roles`, roles);
  }
  toggleLock(userId: string) {
    return this.http.post(`${environment.apiUrl}/admin/users/${userId}/toggle-lock`, {});
  }
}
