import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Router } from '@angular/router';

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

@Injectable({ providedIn: 'root' })
export class BackerService {
  private apiUrl = environment.apiUrl;
  unreadCount = signal(0);

  constructor(private http: HttpClient, private router: Router) {}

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
      next: (response) => this.unreadCount.set(response.unreadCount),
    });
  }

    getFollowedCampaigns(): Observable<FollowedCampaign[]> {
    return this.http.get<FollowedCampaign[]>(
      `${this.apiUrl}/campaigns/following`,
      { headers: this.getHeaders() }
    );
  }

  unfollowCampaign(campaignId: number): Observable<unknown> {
    return this.http.delete(
      `${this.apiUrl}/campaigns/${campaignId}/follow`,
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