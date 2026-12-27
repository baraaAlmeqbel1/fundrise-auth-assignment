
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { environment } from '../../../environments/environment';

interface Campaign {
  id: number;
  title?: string;
  name?: string;
  summary?: string;
  description?: string;
  status?: string;
  categoryName?: string;
  category?: string;
  ownerId?: number;
  ownerName?: string;
  campaignOwnerName?: string;
  goal?: number;
  goalAmount?: number;
  targetAmount?: number;
  raisedAmount?: number;
  endDate?: string;
  submittedAt?: string;
  launchedAt?: string;
  createdAt?: string;
  decisionReason?: string;
  [key: string]: any;
}

@Component({
  selector: 'app-campaigns-management',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './campaigns-management.html',
  styleUrl: './campaigns-management.scss'
})
export class CampaignsManagement implements OnInit {
  campaigns: Campaign[] = [];

  loading = false;
  actionLoadingId: number | null = null;

  errorMessage = '';
  successMessage = '';

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadPendingCampaigns();
  }

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return token
      ? new HttpHeaders({
          Authorization: `Bearer ${token}`
        })
      : new HttpHeaders();
  }

  // Load campaigns waiting for admin review
  loadPendingCampaigns(): void {
    this.loading = true;
    this.errorMessage = '';

    const url = `${environment.apiUrl}/admin/campaigns/pending`;

    console.log('Loading pending campaigns...');
    console.log('API URL:', url);
    console.log('Token exists:', !!sessionStorage.getItem('token'));

    this.http
      .get<Campaign[]>(url, {
        headers: this.getHeaders()
      })
      .subscribe({
        next: (response) => {
          console.log('Pending campaigns response:', response);

          this.campaigns = Array.isArray(response) ? response : [];
          this.loading = false;

          this.cdr.detectChanges();

          console.log('Campaigns array:', this.campaigns);
          console.log('Loading:', this.loading);
          console.log('Campaign count:', this.campaigns.length);
        },

        error: (error) => {
          console.error('Pending campaigns HTTP error:', error);
          console.error('Status:', error.status);
          console.error('Backend error body:', error.error);

          this.errorMessage =
            error.error?.detail ??
            error.error?.message ??
            error.error?.title ??
            `Failed to load campaigns. HTTP ${error.status}`;

          this.loading = false;
          this.cdr.detectChanges();
        }
      });
  }

  // Approve a campaign
  approveCampaign(campaign: Campaign): void {
    const confirmed = window.confirm(
      `Are you sure you want to approve "${this.getCampaignTitle(campaign)}"?`
    );

    if (!confirmed) {
      return;
    }

    this.executeAction(
      campaign,
      'approve',
      'Campaign approved successfully.'
    );
  }

  // Reject a campaign and send the required reason

rejectCampaign(campaign: Campaign): void {
  const reason = window.prompt(
    `Enter the reason for rejecting "${this.getCampaignTitle(campaign)}":`
  );

  if (reason === null) return;

  if (!reason.trim()) {
    window.alert('Please enter a rejection reason.');
    return;
  }

  this.actionLoadingId = campaign.id;
  this.errorMessage = '';
  this.successMessage = '';

  const url =
    `${environment.apiUrl}/admin/campaigns/${campaign.id}/reject`;

  console.log('Rejecting campaign:', campaign.id);
  console.log('Reject URL:', url);

  this.http
    .post(url, { reason: reason.trim() }, {
      headers: this.getHeaders()
    })
    .subscribe({
      next: (response) => {
        console.log('Reject response:', response);

        this.successMessage = 'Campaign rejected successfully.';
        this.actionLoadingId = null;

        this.cdr.detectChanges();

        this.loadPendingCampaigns();
      },
      error: (error) => {
        console.error('Reject failed:', error);

        this.errorMessage =
          error.error?.detail ??
          error.error?.message ??
          error.error?.title ??
          `Failed to reject campaign. HTTP ${error.status}`;

        this.actionLoadingId = null;
        this.cdr.detectChanges();
      },
      complete: () => {
        console.log('Reject request completed.');
      }
    });
}

  // Cancel a campaign
  cancelCampaign(campaign: Campaign): void {
    const confirmed = window.confirm(
      `Are you sure you want to cancel "${this.getCampaignTitle(campaign)}"?`
    );

    if (!confirmed) {
      return;
    }

    this.executeAction(
      campaign,
      'cancel',
      'Campaign cancelled successfully.'
    );
  }

  // Execute actions that do not require a request body
  private executeAction(
    campaign: Campaign,
    action: 'approve' | 'cancel',
    message: string
  ): void {
    this.actionLoadingId = campaign.id;
    this.errorMessage = '';
    this.successMessage = '';

    const url =
      `${environment.apiUrl}/admin/campaigns/` +
      `${campaign.id}/${action}`;

    this.http
      .post(url, null, {
        headers: this.getHeaders()
      })
      .subscribe({
        next: (response) => {
          console.log(`Campaign ${action} response:`, response);

          this.successMessage = message;
          this.actionLoadingId = null;

          this.cdr.detectChanges();
          this.loadPendingCampaigns();
        },

        error: (error) => {
          console.error(`Campaign ${action} error:`, error);
          console.error('HTTP status:', error.status);
          console.error('Backend response:', error.error);

          this.errorMessage =
            error.error?.detail ??
            error.error?.message ??
            error.error?.title ??
            `Failed to ${action} campaign. HTTP ${error.status}`;

          this.actionLoadingId = null;
          this.cdr.detectChanges();
        }
      });
  }

  // Display campaign title
  getCampaignTitle(campaign: Campaign): string {
    return campaign.title ?? campaign.name ?? `Campaign #${campaign.id}`;
  }

  // Display owner name
  getOwnerName(campaign: Campaign): string {
    return campaign.ownerName ??
      campaign.campaignOwnerName ??
      'Not available';
  }

  // Display category
  getCategoryName(campaign: Campaign): string {
    return campaign.categoryName ??
      campaign.category ??
      'Not available';
  }

  // Support the goal field returned by the API
  getGoalAmount(campaign: Campaign): number | null {
    const amount =
      campaign.goal ??
      campaign.goalAmount ??
      campaign.targetAmount;

    return typeof amount === 'number' ? amount : null;
  }

  // Format dates
  formatDate(date: string | undefined): string {
    if (!date) {
      return 'Not available';
    }

    const parsedDate = new Date(date);

    if (Number.isNaN(parsedDate.getTime())) {
      return date;
    }

    return parsedDate.toLocaleDateString('en-GB');
  }
}