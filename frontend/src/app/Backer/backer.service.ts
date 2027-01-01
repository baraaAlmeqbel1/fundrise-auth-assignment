import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Router } from '@angular/router';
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

export interface AppNotification {
  id: number;
  title: string;
  message: string;
  link: string | null;
  isRead: boolean;
  createdAt: string;
}

export interface FollowedCampaign {
  id: number;
  title: string;
  summary: string;
  goal: number;
  raisedAmount: number;
  backersCount: number;
  coverImageUrl: string;
  status: string;
}

export interface RewardTier {
  id: number;
  title: string;
  description: string;
  minAmount: number;
  limit: number | null;
  remainingCount: number | null;
}

export interface CreatePledgeResponse {
  pledgeId: number;
  status: string;
  approvalUrl: string;
}

export interface CaptureResponse {
  orderId: string;
  status: string;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class BackerService {
  private apiUrl = environment.apiUrl;

  unreadCount = signal(0);

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token ?? ''}`
    });
  }

  // Convert the current Backer account to CampaignOwner.
  // IMPORTANT: confirm this route against your actual UsersController/Swagger.
  requestCampaignOwner(): Observable<any> {
    return this.http.post<any>(
      `${this.apiUrl}/users/me/request-campaign-owner`,
      {},
      { headers: this.getHeaders() }
    );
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
      {
        headers: this.getHeaders(),
        responseType: 'blob'
      }
    );
  }

  getNotifications(): Observable<AppNotification[]> {
    return this.http.get<AppNotification[]>(
      `${this.apiUrl}/notifications`,
      { headers: this.getHeaders() }
    );
  }

  getUnreadCount(): Observable<{ unreadCount: number }> {
    return this.http.get<{ unreadCount: number }>(
      `${this.apiUrl}/notifications/unread-count`,
      { headers: this.getHeaders() }
    );
  }

  markAsRead(id: number): Observable<void> {
    return this.http.patch<void>(
      `${this.apiUrl}/notifications/${id}/read`,
      {},
      { headers: this.getHeaders() }
    );
  }

  refreshUnreadCount(): void {
    this.getUnreadCount().subscribe({
      next: response => this.unreadCount.set(response.unreadCount)
    });
  }

  getFollowedCampaigns(): Observable<FollowedCampaign[]> {
    return this.http.get<FollowedCampaign[]>(
      `${this.apiUrl}/campaigns/following`,
      { headers: this.getHeaders() }
    );
  }

  followCampaign(campaignId: number): Observable<unknown> {
    return this.http.post(
      `${this.apiUrl}/campaigns/${campaignId}/follow`,
      {},
      { headers: this.getHeaders() }
    );
  }

  unfollowCampaign(campaignId: number): Observable<unknown> {
    return this.http.delete(
      `${this.apiUrl}/campaigns/${campaignId}/follow`,
      { headers: this.getHeaders() }
    );
  }

  getRewardTiers(campaignId: number): Observable<RewardTier[]> {
    return this.http.get<RewardTier[]>(
      `${this.apiUrl}/campaigns/${campaignId}/tiers`
    );
  }

  createPledge(
    campaignId: number,
    amount: number,
    rewardTierId: number | null
  ): Observable<CreatePledgeResponse> {
    return this.http.post<CreatePledgeResponse>(
      `${this.apiUrl}/campaigns/${campaignId}/pledges`,
      { amount, rewardTierId },
      { headers: this.getHeaders() }
    );
  }

  capturePayment(orderId: string): Observable<CaptureResponse> {
    return this.http.post<CaptureResponse>(
      `${this.apiUrl}/payments/${orderId}/capture`,
      {},
      { headers: this.getHeaders() }
    );
  }

  logout(): void {
    sessionStorage.removeItem('token');
    sessionStorage.removeItem('user');
    this.unreadCount.set(0);
    this.router.navigate(['/login']);
  }
}