import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';import { CommonModule, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CampaignService } from '../../services/campaign.service';
import {
  CampaignListItemDto,
  CampaignSortBy,
  CategoryDto,
} from '../../models/campaign.model';

@Component({
  selector: 'app-compaigns',
  standalone: true,
  imports: [CommonModule, FormsModule, DecimalPipe, RouterLink],
  templateUrl: './compaigns.html',
})
export class Compaigns implements OnInit {
  private campaignService = inject(CampaignService);
  private cdr = inject(ChangeDetectorRef);

  campaigns: CampaignListItemDto[] = [];
  categories: CategoryDto[] = [];

  search = '';
  categoryId: number | null = null;
  status: 'Live' | 'Successful' | 'Failed' | '' = '';
  endingSoon = false;
  sortBy: CampaignSortBy = 'newest';

  page = 1;
  pageSize = 9;
  totalCount = 0;

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadCategories();
    this.loadCampaigns();
  }

 loadCategories(): void {
  this.campaignService.getCategories().subscribe({
    next: (data) => {
      this.categories = data;
      this.cdr.detectChanges();
    },
    error: () => {},
  });
}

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
        sortBy: this.sortBy,
      })
     .subscribe({
  next: (res) => {
    this.campaigns = res.items ?? [];
    this.totalCount = res.totalCount ?? 0;
    this.loading = false;
    this.cdr.detectChanges();
  },
  error: () => {
    this.errorMessage = 'Unable to load campaigns at the moment. Please try again.';
    this.loading = false;
    this.cdr.detectChanges();
  },
});
  }

  onFilterChange(): void {
    this.page = 1;
    this.loadCampaigns();
  }

  resetFilters(): void {
    this.search = '';
    this.categoryId = null;
    this.status = '';
    this.endingSoon = false;
    this.sortBy = 'newest';
    this.page = 1;
    this.loadCampaigns();
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  goToPage(nextPage: number): void {
    if (nextPage < 1 || nextPage > this.totalPages || nextPage === this.page) return;
    this.page = nextPage;
    this.loadCampaigns();
  }

  getProgress(campaign: CampaignListItemDto): number {
    if (campaign.goal <= 0) return 0;
    return Math.min(100, Math.round((campaign.raisedAmount / campaign.goal) * 100));
  }

 getDaysLeft(campaign: CampaignListItemDto): number {
  if (campaign.endDate) {
    const endMs = new Date(campaign.endDate).getTime();
    if (!Number.isNaN(endMs)) {
      return Math.max(0, Math.ceil((endMs - Date.now()) / (1000 * 60 * 60 * 24)));
    }
  }

  if (!campaign.createdAt || !campaign.durationDays) return 0;
  const createdMs = new Date(campaign.createdAt).getTime();
  if (Number.isNaN(createdMs)) return 0;

  const endMs = createdMs + campaign.durationDays * 24 * 60 * 60 * 1000;
  return Math.max(0, Math.ceil((endMs - Date.now()) / (1000 * 60 * 60 * 24)));
}
 readonly fallbackImage =
  'data:image/svg+xml,%3Csvg xmlns=%22http://www.w3.org/2000/svg%22 width=%22400%22 height=%22240%22%3E%3Crect width=%22100%25%22 height=%22100%25%22 fill=%22%23e9ecef%22/%3E%3Ctext x=%2250%25%22 y=%2250%25%22 dominant-baseline=%22middle%22 text-anchor=%22middle%22 fill=%22%236c757d%22 font-family=%22sans-serif%22 font-size=%2216%22%3ENo Image%3C/text%3E%3C/svg%3E';

onImgError(event: Event): void {
  const img = event.target as HTMLImageElement;
  if (img.src !== this.fallbackImage) {
    img.src = this.fallbackImage;
  }
}
}