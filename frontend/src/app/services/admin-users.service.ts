import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface AdminUser {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  role: string;
  photoUrl: string | null;
  isActive: boolean;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class AdminUsersService {
  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  getUsers(search?: string): Observable<AdminUser[]> {
    let params = new HttpParams();
    if (search && search.trim()) {
      params = params.set('search', search.trim());
    }
    return this.http.get<AdminUser[]>(`${environment.apiUrl}/admin/users`, {
      headers: this.getHeaders(),
      params,
    });
  }

  changeRole(userId: number, roleName: string): Observable<any> {
    return this.http.put(
      `${environment.apiUrl}/admin/users/${userId}/role`,
      { roleName },
      { headers: this.getHeaders() }
    );
  }

  deactivateUser(userId: number): Observable<any> {
    return this.http.patch(
      `${environment.apiUrl}/admin/users/${userId}/deactivate`,
      {},
      { headers: this.getHeaders() }
    );
  }
}