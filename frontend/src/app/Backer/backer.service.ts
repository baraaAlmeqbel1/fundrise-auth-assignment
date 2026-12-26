import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface MyPledge {
  id: number;
  campaignId: number;
  campaignTitle: string;
  amount: number;
  rewardTierId: number | null;
  rewardTitle: string | null;
  status: string;
  createdAt: string;
  paidAt: string | null;
}

@Injectable({ providedIn: 'root' })
export class BackerService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  getMyPledges(): Observable<MyPledge[]> {
    return this.http.get<MyPledge[]>(
      `${this.apiUrl}/pledges/my`,
      { headers: this.getHeaders() }
    );
  }
    downloadReceipt(pledgeId: number): Observable<Blob> {
    return this.http.get(
      `${this.apiUrl}/pledges/${pledgeId}/receipt`,
      { headers: this.getHeaders(), responseType: 'blob' }
    );
  }
}