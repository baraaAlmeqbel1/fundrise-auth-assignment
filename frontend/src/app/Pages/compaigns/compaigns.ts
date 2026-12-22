import { Component, OnInit, inject } from '@angular/core';
import { CommonModule, DecimalPipe } from '@angular/common';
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
      next: (data) => (this.categories = data),
      error: () => {
        // يمكن الإبقاء على القائمة فارغة دون تعطيل عرض الحملات
      },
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
        },
        error: () => {
          this.errorMessage = 'تعذر تحميل الحملات حالياً. حاولي مرة أخرى.';
          this.loading = false;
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

  getDaysLeft(endDate: string): number {
    const diffMs = new Date(endDate).getTime() - Date.now();
    return Math.max(0, Math.ceil(diffMs / (1000 * 60 * 60 * 24)));
  }
}