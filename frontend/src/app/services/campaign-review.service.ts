import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface CampaignReview {
  id: number;
  ownerId: number;
  ownerName: string;
  title: string;
  summary: string;
  goal: number;
  durationDays: number;
  rewardTiersCount: number;
  status: string;
  submittedAt: string | null;
  launchedAt: string | null;
  endDate: string | null;
  decisionReason: string | null;
}

@Injectable({ providedIn: 'root' })
export class CampaignReviewService {
  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  getPending(): Observable<CampaignReview[]> {
    return this.http.get<CampaignReview[]>(
      `${environment.apiUrl}/admin/campaigns/pending`,
      { headers: this.getHeaders() }
    );
  }

  approve(campaignId: number): Observable<CampaignReview> {
    return this.http.post<CampaignReview>(
      `${environment.apiUrl}/admin/campaigns/${campaignId}/approve`,
      {},
      { headers: this.getHeaders() }
    );
  }

  reject(campaignId: number, reason: string): Observable<CampaignReview> {
    return this.http.post<CampaignReview>(
      `${environment.apiUrl}/admin/campaigns/${campaignId}/reject`,
      { reason },
      { headers: this.getHeaders() }
    );
  }
}