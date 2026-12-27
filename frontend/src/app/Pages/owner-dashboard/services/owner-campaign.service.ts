import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, map, catchError, of } from 'rxjs';
import { UpsertCampaignDto } from '../models/owner-campaign.model';

export interface RewardTierDto {
  id: number;
  title: string;
  description?: string;
  amount: number;
  minAmount?: number;
  quantityLimit?: number | null;
}

export interface CreateRewardTierDto {
  title: string;
  description?: string;
  amount: number;
  minAmount?: number;
  quantityLimit?: number | null;
}

export interface CampaignUpdateDto {
  id: number;
  title: string;
  content: string;
  text?: string;
  createdAt?: string;
}

export interface CreateCampaignUpdateDto {
  title: string;
  content: string;
  text?: string;
}

@Injectable({ providedIn: 'root' })
export class OwnerCampaignService {
  private readonly http = inject(HttpClient);
  private readonly apiBase = '/api';

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return token
      ? new HttpHeaders({ Authorization: `Bearer ${token}` }) : new HttpHeaders(); }  getMyCampaigns(): Observable<unknown> { return this.http .get(`${this.apiBase}/owner/dashboard`, {
        headers: this.authHeaders(),
        responseType: 'text',
      })
      .pipe(
        map((raw) => {
          const text = (raw ?? '').trim();
          if (!text) return null;
          try {
            return JSON.parse(text);
          } catch {
            return { rawText: text };
          }
        })
      );
  }

  getAllCampaigns(): Observable<unknown> {
    return this.http
      .get(`${this.apiBase}/campaigns`, { headers: this.authHeaders(), }) .pipe(catchError(() => of([]))); }  createCampaign(dto: UpsertCampaignDto): Observable<unknown> { const formData = new FormData(); formData.append('Title', dto.title); formData.append('Summary', dto.description); formData.append('Story', dto.description); formData.append('Goal', String(dto.goalAmount)); formData.append('DurationDays', String(dto.durationDays ?? 30));  const record = dto as unknown as Record<string, unknown>; const categoryId = record['categoryId'] ?? 1; formData.append('CategoryId', String(categoryId));  if (record['coverImage'] instanceof File) { formData.append('CoverImage', record['coverImage']); } else if (record['coverImageUrl']) { formData.append('CoverImageUrl', String(record['coverImageUrl'])); } else { formData.append( 'CoverImageUrl', 'https://placehold.co/800x450/png?text=FundRise' ); }  return this.http.post(`${this.apiBase}/campaigns`, formData, {
      headers: this.authHeaders(),
    });
  }

  updateCampaign(id: number, dto: UpsertCampaignDto): Observable<unknown> {
    return this.http.put(`${this.apiBase}/campaigns/${id}`, dto, {
      headers: this.authHeaders(),
    });
  }

  submitCampaignForReview(campaignId: number): Observable<unknown> {
    return this.http.post(
      `${this.apiBase}/campaigns/${campaignId}/submit`,
      {},
      { headers: this.authHeaders() }
    );
  }

  getRewardTiers(campaignId: number): Observable<RewardTierDto[]> {
    return this.http.get<RewardTierDto[]>(
      `${this.apiBase}/campaigns/${campaignId}/tiers`,
      { headers: this.authHeaders() }
    );
  }

  createRewardTier(
    campaignId: number,
    dto: CreateRewardTierDto
  ): Observable<RewardTierDto> {
    const amount = Number(dto.amount ?? dto.minAmount ?? 0);
    const payload = {
      ...dto,
      amount,
      minAmount: amount,
    };

    return this.http.post<RewardTierDto>(
      `${this.apiBase}/campaigns/${campaignId}/tiers`,
      payload,
      { headers: this.authHeaders() }
    );
  }

  updateRewardTier(
    campaignId: number,
    tierId: number,
    dto: CreateRewardTierDto
  ): Observable<RewardTierDto> {
    const amount = Number(dto.amount ?? dto.minAmount ?? 0);
    const payload = {
      ...dto,
      amount,
      minAmount: amount,
    };

    return this.http.put<RewardTierDto>(
      `${this.apiBase}/campaigns/${campaignId}/tiers/${tierId}`, payload, { headers: this.authHeaders() } ); }  deleteRewardTier(campaignId: number, tierId: number): Observable<void> { return this.http.delete<void>( `${this.apiBase}/campaigns/${campaignId}/tiers/${tierId}`,
      { headers: this.authHeaders() }
    );
  }

  getUpdates(campaignId: number): Observable<CampaignUpdateDto[]> {
    return this.http.get<CampaignUpdateDto[]>(
      `${this.apiBase}/campaigns/${campaignId}/updates`,
      { headers: this.authHeaders() }
    );
  }

  createUpdate(
    campaignId: number,
    dto: CreateCampaignUpdateDto
  ): Observable<CampaignUpdateDto> {
    const text = (dto.text ?? dto.content ?? '').trim();
    const payload = {
      ...dto,
      content: text,
      text,
    };

    return this.http.post<CampaignUpdateDto>(
      `${this.apiBase}/campaigns/${campaignId}/updates`,
      payload,
      { headers: this.authHeaders() }
    );
  }
}