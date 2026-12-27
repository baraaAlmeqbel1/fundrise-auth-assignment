export type CampaignStatus =
  | 'Draft'
  | 'PendingReview'
  | 'Live'
  | 'Rejected'
  | 'Successful'
  | 'Failed'
  | 'Cancelled';

export type CampaignSortBy = 'newest' | 'mostFunded' | 'endingSoon';

export interface CategoryDto {
  id: number;
  name: string;
}

export interface CampaignListItemDto {
  id: number;
  title: string;
  summary: string;
  categoryId: number;
  categoryName: string;
  goal: number;
  raisedAmount: number;
  backersCount: number;
  coverImageUrl: string;
  status: CampaignStatus;
  endDate?: string; // UTC ISO string
  createdAt?: string;
  durationDays?: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface CampaignQueryParams {
  page?: number;
  pageSize?: number;
  search?: string;
  categoryId?: number | null;
  status?: 'Live' | 'Successful' | 'Failed' | '';
  endingSoon?: boolean;
  sortBy?: CampaignSortBy;
}
