import { Component, OnInit, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BackerService, FollowedCampaign } from '../backer.service';

@Component({
  selector: 'app-following',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  templateUrl: './following.html',
  styleUrl: './following.scss',
})
export class Following implements OnInit {
  campaigns = signal<FollowedCampaign[]>([]);
  loading = signal(true);
  errorMessage = signal('');

  constructor(private backerService: BackerService) {}

  ngOnInit(): void {
    this.loadCampaigns();
  }

  loadCampaigns(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.backerService.getFollowedCampaigns().subscribe({
      next: (data) => {
        this.campaigns.set(data);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);

        if (error.status === 401) {
          this.errorMessage.set('Your session has expired. Please log in again.');
        } else {
          this.errorMessage.set('Could not load followed campaigns. Please try again.');
        }
      },
    });
  }

  unfollow(campaign: FollowedCampaign): void {
    this.backerService.unfollowCampaign(campaign.id).subscribe({
      next: () => {
        this.campaigns.update((list) =>
          list.filter((c) => c.id !== campaign.id)
        );
      },
    });
  }

  getProgress(campaign: FollowedCampaign): number {
    if (campaign.goal <= 0) {
      return 0;
    }

    return Math.min(100, Math.round((campaign.raisedAmount / campaign.goal) * 100));
  }
}