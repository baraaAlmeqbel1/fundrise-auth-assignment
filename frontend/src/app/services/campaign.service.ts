import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  CampaignListItemDto,
  CampaignQueryParams,
  CategoryDto,
  PagedResult,
} from '../models/campaign.model';

@Injectable({ providedIn: 'root' })
export class CampaignService {
  private http = inject(HttpClient);

private baseUrl = environment.apiUrl;
  getCategories(): Observable<CategoryDto[]> {
    return this.http.get<CategoryDto[]>(`${this.baseUrl}/categories`);
  }

  getPublicCampaigns(params: CampaignQueryParams): Observable<PagedResult<CampaignListItemDto>> {
    let httpParams = new HttpParams()
      .set('page', String(params.page ?? 1))
      .set('pageSize', String(params.pageSize ?? 9));

    if (params.search?.trim()) {
      httpParams = httpParams.set('search', params.search.trim());
    }
    if (params.categoryId) {
      httpParams = httpParams.set('categoryId', String(params.categoryId));
    }
    if (params.status) {
      httpParams = httpParams.set('status', params.status);
    }
    if (params.endingSoon) {
      httpParams = httpParams.set('endingSoon', 'true');
    }
    if (params.sortBy) {
      httpParams = httpParams.set('sortBy', params.sortBy);
    }

    return this.http.get<PagedResult<CampaignListItemDto>>(`${this.baseUrl}/campaigns`, {
      params: httpParams,
    });
  }
  getCampaignById(id: number): Observable<CampaignListItemDto> {
  return this.http.get<CampaignListItemDto>(`${this.baseUrl}/campaigns/${id}`);
}
}