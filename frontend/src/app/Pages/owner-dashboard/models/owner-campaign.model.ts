
export interface CategoryDto {
  id: number;
  name: string;
}

export interface UpsertCampaignDto {
  title: string;
  summary: string;
  story: string;
  categoryId: number;
  goal: number;
  durationDays: number;
  coverImage?: File | null;
  coverImageUrl?: string | null;
}

export interface RewardTierDto {
  id: number;
  campaignId?: number;
  title: string;
  description?: string | null;
  amount: number;
  minAmount?: number;
  quantityLimit?: number | null;
}

export interface CampaignUpdateDto {
  id?: number;
  campaignId?: number;
  title: string;
  content: string;
  text?: string;
  imageUrl?: string | null;
  createdAt?: string;
}

export interface DailyRaisedDto {
  date: string;
  amount: number;
}

export interface TierPledgeDto {
  rewardTierId: number;
  rewardTitle: string;
  pledgesCount: number;
  totalAmount: number;
}