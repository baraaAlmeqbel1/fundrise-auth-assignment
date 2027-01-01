import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import {
  CommonModule,
  DecimalPipe
} from '@angular/common';

import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { CampaignService } from '../../services/campaign.service';

import {
  CampaignListItemDto,
  CampaignSortBy,
  CategoryDto
} from '../../models/campaign.model';

@Component({
  selector: 'app-compaigns',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    DecimalPipe,
    RouterLink
  ],
  templateUrl: './compaigns.html',
  styleUrl: './compaigns.scss'
})
export class Compaigns implements OnInit {

  private campaignService = inject(CampaignService);
  private cdr = inject(ChangeDetectorRef);

  // Campaign data
  campaigns: CampaignListItemDto[] = [];
  categories: CategoryDto[] = [];

  // Search and filters
  search = '';
  categoryId: number | null = null;

  status: 'Live' | 'Successful' | 'Failed' | '' = '';

  endingSoon = false;
  sortBy: CampaignSortBy = 'newest';

  // Pagination
  page = 1;
  pageSize = 9;
  totalCount = 0;

  // Loading and errors
  loading = false;
  errorMessage = '';

  // Campaign IDs whose images failed to load
  imageFailedIds = new Set<number>();

  ngOnInit(): void {
    this.loadCategories();
    this.loadCampaigns();
  }

  // Load available categories
  loadCategories(): void {
    this.campaignService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.cdr.detectChanges();
      },
      error: () => {
        // Categories are optional for displaying campaigns.
      }
    });
  }

  // Load campaigns from the API
  loadCampaigns(): void {
    this.loading = true;
    this.errorMessage = '';

    this.campaignService
      .getPublicCampaigns({
        page: this.page,
        pageSize: this.pageSize,
        search: this.search,
        categoryId: this.categoryId,
        status: this.status,
        endingSoon: this.endingSoon,
        sortBy: this.sortBy
      })
      .subscribe({
        next: (res) => {
          this.campaigns = res.items ?? [];
          this.totalCount = res.totalCount ?? 0;
          this.loading = false;

          this.cdr.detectChanges();
        },
        error: () => {
          this.errorMessage =
            'Unable to load campaigns at the moment. Please try again.';

          this.loading = false;

          this.cdr.detectChanges();
        }
      });
  }

  // Apply search and filters
  onFilterChange(): void {
    this.page = 1;
    this.loadCampaigns();
  }

  // Reset all filters
  resetFilters(): void {
    this.search = '';
    this.categoryId = null;
    this.status = '';
    this.endingSoon = false;
    this.sortBy = 'newest';
    this.page = 1;

    this.loadCampaigns();
  }

  // Calculate total pages
  get totalPages(): number {
    return Math.max(
      1,
      Math.ceil(this.totalCount / this.pageSize)
    );
  }

  // Navigate between pages
  goToPage(nextPage: number): void {
    if (
      nextPage < 1 ||
      nextPage > this.totalPages ||
      nextPage === this.page
    ) {
      return;
    }

    this.page = nextPage;
    this.loadCampaigns();
  }

  // Calculate campaign funding progress
  getProgress(campaign: CampaignListItemDto): number {
    if (campaign.goal <= 0) {
      return 0;
    }

    return Math.min(
      100,
      Math.round(
        (campaign.raisedAmount / campaign.goal) * 100
      )
    );
  }

  // Calculate remaining campaign days
  getDaysLeft(campaign: CampaignListItemDto): number {
    if (campaign.endDate) {
      const endMs = new Date(campaign.endDate).getTime();

      if (!Number.isNaN(endMs)) {
        return Math.max(
          0,
          Math.ceil(
            (endMs - Date.now()) /
            (1000 * 60 * 60 * 24)
          )
        );
      }
    }

    if (!campaign.createdAt || !campaign.durationDays) {
      return 0;
    }

    const createdMs = new Date(campaign.createdAt).getTime();

    if (Number.isNaN(createdMs)) {
      return 0;
    }

    const endMs =
      createdMs +
      campaign.durationDays * 24 * 60 * 60 * 1000;

    return Math.max(
      0,
      Math.ceil(
        (endMs - Date.now()) /
        (1000 * 60 * 60 * 24)
      )
    );
  }

  // Show the fallback design when an image fails to load
  onImgError(campaignId: number): void {
    this.imageFailedIds.add(campaignId);
    this.cdr.detectChanges();
  }
}