import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Category {
  id: number;
  name: string;
}

@Injectable({ providedIn: 'root' })
export class CategoriesService {
  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(`${environment.apiUrl}/categories`);
  }

  create(name: string): Observable<Category> {
    return this.http.post<Category>(
      `${environment.apiUrl}/categories`,
      { name },
      { headers: this.getHeaders() }
    );
  }

  update(id: number, name: string): Observable<Category> {
    return this.http.put<Category>(
      `${environment.apiUrl}/categories/${id}`,
      { name },
      { headers: this.getHeaders() }
    );
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(
      `${environment.apiUrl}/categories/${id}`,
      { headers: this.getHeaders() }
    );
  }
}