import { Component, OnInit, ChangeDetectorRef, NgZone } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CampaignReviewService, CampaignReview } from '../../../services/campaign-review.service';

@Component({
  selector: 'app-admin-reviews',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-reviews.html',
  styleUrl: './admin-reviews.scss',
})
export class AdminReviews implements OnInit {
  campaigns: CampaignReview[] = [];
  loading = true;
  errorMessage = '';
  successMessage = '';

  rejectingId: number | null = null;
  rejectReason = '';

  constructor(
    private reviewService: CampaignReviewService,
    private cdr: ChangeDetectorRef,
    private ngZone: NgZone
  ) {}

  ngOnInit(): void {
    this.loadPending();
  }

  loadPending(): void {
    this.loading = true;
    this.errorMessage = '';

    this.reviewService.getPending().subscribe({
      next: (data) => {
        this.ngZone.run(() => {
          this.campaigns = data;
          this.loading = false;
          this.cdr.detectChanges();
        });
      },
      error: (err) => {
        this.ngZone.run(() => {
          this.loading = false;
          this.errorMessage = `Failed to load pending campaigns (HTTP ${err.status}).`;
          this.cdr.detectChanges();
        });
      },
    });
  }

  approve(campaign: CampaignReview): void {
    if (!confirm(`Approve "${campaign.title}"?`)) return;

    this.successMessage = '';
    this.errorMessage = '';

    this.reviewService.approve(campaign.id).subscribe({
      next: () => {
        this.successMessage = `Campaign "${campaign.title}" approved and is now Live.`;
        this.loadPending();
      },
      error: (err) => {
        this.errorMessage = `Failed to approve campaign (HTTP ${err.status}).`;
      },
    });
  }

  startReject(campaign: CampaignReview): void {
    this.rejectingId = campaign.id;
    this.rejectReason = '';
  }

  cancelReject(): void {
    this.rejectingId = null;
    this.rejectReason = '';
  }

  confirmReject(campaignId: number): void {
    const reason = this.rejectReason.trim();
    if (!reason) {
      this.errorMessage = 'A rejection reason is required.';
      return;
    }

    this.successMessage = '';
    this.errorMessage = '';

    this.reviewService.reject(campaignId, reason).subscribe({
      next: () => {
        this.successMessage = 'Campaign rejected.';
        this.rejectingId = null;
        this.rejectReason = '';
        this.loadPending();
      },
      error: (err) => {
        this.errorMessage = `Failed to reject campaign (HTTP ${err.status}).`;
      },
    });
  }
}