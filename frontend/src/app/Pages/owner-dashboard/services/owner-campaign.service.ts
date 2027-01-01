
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { environment } from '../../../../environments/environment';

import {
  CategoryDto,
  UpsertCampaignDto,
  CampaignUpdateDto,
  RewardTierDto
} from '../models/owner-campaign.model';

@Injectable({
  providedIn: 'root'
})
export class OwnerCampaignService {
  private readonly http = inject(HttpClient);
  private readonly apiBase = environment.apiUrl.replace(/\/+$/, '');

  private authHeaders(): HttpHeaders {
    const storedToken =
      localStorage.getItem('token') ??
      sessionStorage.getItem('token');

    if (!storedToken?.trim()) {
      return new HttpHeaders();
    }

    const token = storedToken.replace(/^Bearer\s+/i, '').trim();

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  private read(
    item: Record<string, any>,
    ...keys: string[]
  ): any {
    for (const key of keys) {
      if (item[key] !== undefined && item[key] !== null) {
        return item[key];
      }
    }

    return undefined;
  }

  private extractArray(response: unknown, ...keys: string[]): any[] {
    if (Array.isArray(response)) {
      return response;
    }

    if (response && typeof response === 'object') {
      const record = response as Record<string, any>;

      for (const key of keys) {
        if (Array.isArray(record[key])) {
          return record[key];
        }
      }
    }

    return [];
  }

  getCategories(): Observable<CategoryDto[]> {
    return this.http.get<unknown>(
      `${this.apiBase}/categories`,
      { headers: this.authHeaders() }
    ).pipe(
      map(response =>
        this.extractArray(response, 'items', 'Items', 'data', 'Data', 'categories', 'Categories')
          .map((value: any) => ({
            id: Number(
              this.read(value, 'id', 'Id', 'categoryId', 'CategoryId') ?? 0
            ),
            name: String(
              this.read(value, 'name', 'Name', 'categoryName', 'CategoryName') ?? ''
            )
          }))
          .filter((category: CategoryDto) => category.id > 0 && category.name.length > 0)
      )
    );
  }

  getOwnerDashboard(): Observable<unknown> {
    return this.http.get<unknown>(
      `${this.apiBase}/owner/dashboard`,
      { headers: this.authHeaders() }
    );
  }

 getMyCampaigns(): Observable<any> {
  return this.http.get<any>(
    `${this.apiBase}/owner/campaigns`,
    { headers: this.authHeaders() }
  );
}

  private toFormData(dto: UpsertCampaignDto): FormData {
    const formData = new FormData();

    formData.append('Title', dto.title.trim());
    formData.append('Summary', dto.summary.trim());
    formData.append('Story', dto.story.trim());
    formData.append('CategoryId', String(dto.categoryId));
    formData.append('Goal', String(dto.goal));
    formData.append('DurationDays', String(dto.durationDays));

    if (dto.coverImage instanceof File) {
      formData.append('CoverImage', dto.coverImage, dto.coverImage.name);
    } else if (dto.coverImageUrl?.trim()) {
      formData.append('CoverImageUrl', dto.coverImageUrl.trim());
    }

    return formData;
  }

  createCampaign(dto: UpsertCampaignDto): Observable<unknown> {
    return this.http.post(
      `${this.apiBase}/campaigns`,
      this.toFormData(dto),
      { headers: this.authHeaders() }
    );
  }

  updateCampaign(
    id: number,
    dto: UpsertCampaignDto
  ): Observable<unknown> {
    return this.http.put(
      `${this.apiBase}/campaigns/${id}`,
      this.toFormData(dto),
      { headers: this.authHeaders() }
    );
  }

  submitCampaign(id: number): Observable<unknown> {
    return this.http.post(
      `${this.apiBase}/campaigns/${id}/submit`,
      {},
      { headers: this.authHeaders() }
    );
  }

  // Backward-compatible method name.
  submitCampaignForReview(id: number): Observable<unknown> {
    return this.submitCampaign(id);
  }

  getTiers(campaignId: number): Observable<RewardTierDto[]> {
    return this.http.get<unknown>(
      `${this.apiBase}/campaigns/${campaignId}/tiers`,
      { headers: this.authHeaders() }
    ).pipe(
      map(response =>
        this.extractArray(
          response,
          'items', 'Items',
          'data', 'Data',
          'tiers', 'Tiers'
        ).map((value: any) => ({
          id: Number(
            this.read(value, 'id', 'Id', 'rewardTierId', 'RewardTierId') ?? 0
          ),
          campaignId: Number(
            this.read(value, 'campaignId', 'CampaignId') ?? campaignId
          ),
          title: String(
            this.read(value, 'title', 'Title', 'name', 'Name') ?? ''
          ),
          description: String(
            this.read(value, 'description', 'Description') ?? ''
          ),
          amount: Number(
            this.read(
              value,
              'amount', 'Amount',
              'pledgeAmount', 'PledgeAmount',
              'minimumAmount', 'MinimumAmount',
              'minAmount', 'MinAmount'
            ) ?? 0
          ),
          minAmount: Number(
            this.read(
              value,
              'minAmount', 'MinAmount',
              'minimumAmount', 'MinimumAmount'
            ) ?? 0
          )
        } as RewardTierDto))
      )
    );
  }

  // Backward-compatible method name.
  getRewardTiers(campaignId: number): Observable<RewardTierDto[]> {
    return this.getTiers(campaignId);
  }

  createTier(
    campaignId: number,
    data: {
      title: string;
      description: string;
      amount: number;
      minAmount: number;
    }
  ): Observable<unknown> {
    return this.http.post(
      `${this.apiBase}/campaigns/${campaignId}/tiers`,
      {
        title: data.title.trim(),
        description: data.description.trim(),
        amount: data.amount,
        minAmount: data.minAmount
      },
      { headers: this.authHeaders() }
    );
  }

  // Backward-compatible method name.
  createRewardTier(
    campaignId: number,
    data: {
      title: string;
      description: string;
      amount: number;
      minAmount: number;
    }
  ): Observable<unknown> {
    return this.createTier(campaignId, data);
  }

  updateTier(
    campaignId: number,
    tierId: number,
    data: {
      title: string;
      description: string;
      amount: number;
      minAmount: number;
    }
  ): Observable<unknown> {
    return this.http.put(
      `${this.apiBase}/campaigns/${campaignId}/tiers/${tierId}`,
      {
        title: data.title.trim(),
        description: data.description.trim(),
        amount: data.amount,
        minAmount: data.minAmount
      },
      { headers: this.authHeaders() }
    );
  }

  // Backward-compatible method name.
  updateRewardTier(
    campaignId: number,
    tierId: number,
    data: {
      title: string;
      description: string;
      amount: number;
      minAmount: number;
    }
  ): Observable<unknown> {
    return this.updateTier(campaignId, tierId, data);
  }

  deleteTier(campaignId: number, tierId: number): Observable<unknown> {
    return this.http.delete(
      `${this.apiBase}/campaigns/${campaignId}/tiers/${tierId}`,
      { headers: this.authHeaders() }
    );
  }

  // Backward-compatible method name.
  deleteRewardTier(campaignId: number, tierId: number): Observable<unknown> {
    return this.deleteTier(campaignId, tierId);
  }

  getUpdates(campaignId: number): Observable<CampaignUpdateDto[]> {
    return this.http.get<unknown>(
      `${this.apiBase}/campaigns/${campaignId}/updates`,
      { headers: this.authHeaders() }
    ).pipe(
      map(response =>
        this.extractArray(
          response,
          'items', 'Items',
          'data', 'Data',
          'updates', 'Updates'
        ).map((value: any) => ({
          id: Number(this.read(value, 'id', 'Id') ?? 0),
          campaignId: Number(
            this.read(value, 'campaignId', 'CampaignId') ?? campaignId
          ),
          title: String(this.read(value, 'title', 'Title') ?? ''),
          content: String(
            this.read(value, 'text', 'Text', 'content', 'Content') ?? ''
          ),
          imageUrl: this.read(value, 'imageUrl', 'ImageUrl') ?? null,
          createdAt: String(
            this.read(value, 'createdAt', 'CreatedAt') ?? ''
          )
        } as CampaignUpdateDto))
      )
    );
  }

  createUpdate(
    campaignId: number,
    data: { title: string; content: string }
  ): Observable<unknown> {
    return this.http.post(
      `${this.apiBase}/campaigns/${campaignId}/updates`,
      {
        title: data.title.trim(),
        text: data.content.trim()
      },
      { headers: this.authHeaders() }
    );
  }
}
