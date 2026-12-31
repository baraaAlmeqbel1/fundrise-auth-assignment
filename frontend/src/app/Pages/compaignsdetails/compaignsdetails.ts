
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';
import { catchError, of, switchMap } from 'rxjs';

import { CampaignService } from '../../services/campaign.service';
import { BackerService } from '../../Backer/backer.service';

interface CampaignDetailView {
  id: number;
  title: string;
  category: string;
  description: string;
  image: string;
  raised: number;
  goal: number;
  backersCount: number;
  status: string;
  owner: string;
  daysLeft: number;
  updates: string[];
  rewards: string[];
}

@Component({
  selector: 'app-compaignsDetails',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  templateUrl: './compaignsdetails.html',
  styleUrl: './compaignsdetails.scss'
})
export class CompaignsDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private campaignService = inject(CampaignService);
  private backerService = inject(BackerService);
  private cdr = inject(ChangeDetectorRef);

  campaign: CampaignDetailView | null = null;

  loading = true;
  notFound = false;
  errorMessage = '';

  isFollowing = false;
  followLoading = false;
  followMessage = '';
  followMessageType: 'success' | 'error' = 'success';

  readonly fallbackImage =
    'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg" width="800" height="450"%3E%3Crect width="100%25" height="100%25" fill="%23f4e3e7"/%3E%3Ctext x="50%25" y="50%25" font-size="28" text-anchor="middle" dominant-baseline="middle" fill="%23781f3d"%3EFundRise%3C/text%3E%3C/svg%3E';

  ngOnInit(): void {
    this.route.paramMap.pipe(
      switchMap(params => {
        const id = Number(params.get('id'));

        this.loading = true;
        this.notFound = false;
        this.errorMessage = '';
        this.campaign = null;
        this.isFollowing = false;
        this.followMessage = '';

        this.cdr.detectChanges();

        if (!id || Number.isNaN(id) || id <= 0) {
          this.notFound = true;
          this.loading = false;
          this.cdr.detectChanges();
          return of(null);
        }

        return this.campaignService.getCampaignById(id).pipe(
          catchError(error => {
            if (error?.status === 404) {
              this.notFound = true;
            } else {
              this.errorMessage =
                'Unable to load campaign details. Please try again.';
            }

            this.loading = false;
            this.cdr.detectChanges();

            return of(null);
          })
        );
      })
    ).subscribe((dto: any) => {
      if (dto) {
        this.campaign = this.mapToView(dto);
        this.loadFollowStatus(this.campaign.id);
      }

      this.loading = false;
      this.cdr.detectChanges();
    });
  }

  private loadFollowStatus(campaignId: number): void {
    if (!sessionStorage.getItem('token')) {
      this.isFollowing = false;
      return;
    }

    this.backerService.getFollowedCampaigns().subscribe({
      next: campaigns => {
        this.isFollowing = campaigns.some(
          campaign => campaign.id === campaignId
        );
        this.cdr.detectChanges();
      },
      error: () => {
        // لا نمنع عرض تفاصيل الحملة إذا تعذر تحميل قائمة المتابعة.
        this.isFollowing = false;
      }
    });
  }

  toggleFollow(): void {
    if (!sessionStorage.getItem('token')) {
      this.followMessage = 'Please log in to follow campaigns.';
      this.followMessageType = 'error';
      return;
    }

    if (!this.campaign || this.followLoading) {
      return;
    }

    this.followLoading = true;
    this.followMessage = '';

    const campaignId = this.campaign.id;

    const request$ = this.isFollowing
      ? this.backerService.unfollowCampaign(campaignId)
      : this.backerService.followCampaign(campaignId);

    request$.subscribe({
      next: () => {
        this.isFollowing = !this.isFollowing;
        this.followLoading = false;
        this.followMessageType = 'success';
        this.followMessage = this.isFollowing
          ? 'Campaign followed successfully.'
          : 'Campaign unfollowed successfully.';

        this.cdr.detectChanges();
      },
      error: error => {
        this.followLoading = false;
        this.followMessageType = 'error';

        if (error.status === 401) {
          this.followMessage = 'Your session has expired. Please log in again.';
        } else if (error.status === 403) {
          this.followMessage = 'Your account cannot follow campaigns.';
        } else if (error.status === 409) {
          // قد تكون الحملة متابَعة مسبقًا.
          this.isFollowing = true;
          this.followMessage =
            'You are already following this campaign.';
        } else if (error.status === 404) {
          this.followMessage =
            'Campaign not found or follow record does not exist.';
        } else {
          this.followMessage =
            'Could not update follow status. Please try again.';
        }

        this.cdr.detectChanges();
      }
    });
  }

  private mapToView(dto: any): CampaignDetailView {
    const endMs = dto.endDate
      ? new Date(dto.endDate).getTime()
      : NaN;

    let daysLeft = 0;

    if (!Number.isNaN(endMs)) {
      daysLeft = Math.max(
        0,
        Math.ceil((endMs - Date.now()) / (1000 * 60 * 60 * 24))
      );
    } else if (dto.createdAt && dto.durationDays) {
      const createdMs = new Date(dto.createdAt).getTime();

      if (!Number.isNaN(createdMs)) {
        const calculatedEnd =
          createdMs + Number(dto.durationDays) * 24 * 60 * 60 * 1000;

        daysLeft = Math.max(
          0,
          Math.ceil((calculatedEnd - Date.now()) / (1000 * 60 * 60 * 24))
        );
      }
    }

    return {
      id: dto.id,
      title: dto.title ?? 'Untitled Campaign',
      category: dto.categoryName ?? dto.category ?? 'General',
      description: dto.story ?? dto.description ?? dto.summary ?? '',
      image: dto.coverImageUrl || this.fallbackImage,
      raised: Number(dto.raisedAmount ?? dto.raised ?? 0),
      goal: Number(dto.goal ?? 0),
      backersCount: Number(dto.backersCount ?? 0),
      status: dto.status ?? 'Live',
      owner: dto.ownerName ?? dto.owner ?? `Owner #${dto.ownerId ?? ''}`,
      daysLeft,
      updates: Array.isArray(dto.updates) ? dto.updates : [],
      rewards: Array.isArray(dto.rewards) ? dto.rewards : []
    };
  }

onImgError(event: Event): void {
  if (!this.campaign || this.campaign.image === this.fallbackImage) {
    return;
  }

  this.campaign = {
    ...this.campaign,
    image: this.fallbackImage
  };

  this.cdr.detectChanges();
}

  get progress(): number {
    if (!this.campaign || this.campaign.goal <= 0) {
      return 0;
    }

    return Math.min(
      100,
      Math.round((this.campaign.raised / this.campaign.goal) * 100)
    );
  }
}