export type CampaignStatus =
  | 'Draft'
  | 'PendingReview'
  | 'Live'
  | 'Rejected'
  | 'Completed'
  | 'Cancelled'
  | 'Failed';

export interface OwnerCampaignSummary {
  id: number;
  title: string;
  status: CampaignStatus | string;
  goalAmount: number;
  currentAmount: number;
  backersCount?: number;
  endDate?: string;
  rejectionReason?: string | null;
}

export interface RewardTierDto {
  id?: number;
  title: string;
  description: string;
  amount: number;
  quantityLimit?: number | null;
  estimatedDelivery?: string;
}

export interface CampaignUpdateDto {
  id?: number;
  title: string;
  content: string;
  createdAt?: string;
}

export interface UpsertCampaignDto {
  title: string;
  shortDescription?: string;
  description: string;
  categoryId?: number;
  goalAmount: number;
  durationDays?: number;
}