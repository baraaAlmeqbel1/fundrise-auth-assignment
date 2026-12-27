import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';
import { catchError, of, switchMap } from 'rxjs';
import { CampaignService } from '../../services/campaign.service';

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
  styleUrl: './compaignsdetails.scss',
})
export class CompaignsDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private campaignService = inject(CampaignService);
  private cdr = inject(ChangeDetectorRef);

  campaign: CampaignDetailView | null = null;
  loading = true;
  notFound = false;
  errorMessage = '';

  readonly fallbackImage =
    'data:image/svg+xml,%3Csvg xmlns=%22http://www.w3.org/2000/svg%22 width=%221200%22 height=%22700%22%3E%3Crect width=%22100%25%22 height=%22100%25%22 fill=%22%23e9ecef%22/%3E%3Ctext x=%2250%25%22 y=%2250%25%22 dominant-baseline=%22middle%22 text-anchor=%22middle%22 fill=%22%236c757d%22 font-family=%22sans-serif%22 font-size=%2232%22%3ENo Image%3C/text%3E%3C/svg%3E';

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        switchMap((params) => {
          const id = Number(params.get('id'));
          this.loading = true;
          this.notFound = false;
          this.errorMessage = '';
          this.campaign = null;
          this.cdr.detectChanges();

          if (!id || Number.isNaN(id) || id <= 0) {
            this.notFound = true;
            this.loading = false;
            this.cdr.detectChanges();
            return of(null);
          }

          return this.campaignService.getCampaignById(id).pipe(
            catchError((err) => {
              if (err?.status === 404) {
                this.notFound = true;
              } else {
                this.errorMessage = 'Unable to load campaigns at the moment. Please try again.';
              }
              this.loading = false;
              this.cdr.detectChanges();
              return of(null);
            })
          );
        })
      )
      .subscribe((dto: any) => {
        if (dto) {
          this.campaign = this.mapToView(dto);
        }
        this.loading = false;
        this.cdr.detectChanges();
      });
  }

  private mapToView(dto: any): CampaignDetailView {
    const endMs = dto.endDate ? new Date(dto.endDate).getTime() : NaN;
    let daysLeft = 0;

    if (!Number.isNaN(endMs)) {
      daysLeft = Math.max(0, Math.ceil((endMs - Date.now()) / (1000 * 60 * 60 * 24)));
    } else if (dto.createdAt && dto.durationDays) {
      const createdMs = new Date(dto.createdAt).getTime();
      if (!Number.isNaN(createdMs)) {
        const calculatedEnd = createdMs + Number(dto.durationDays) * 24 * 60 * 60 * 1000;
        daysLeft = Math.max(0, Math.ceil((calculatedEnd - Date.now()) / (1000 * 60 * 60 * 24)));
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
      rewards: Array.isArray(dto.rewards) ? dto.rewards : [],
    };
  }

  onImgError(event: Event): void {
    const img = event.target as HTMLImageElement;
    if (img.src !== this.fallbackImage) {
      img.src = this.fallbackImage;
    }
  }

  get progress(): number {
    if (!this.campaign || this.campaign.goal <= 0) {
      return 0;
    }
    return Math.min(100, Math.round((this.campaign.raised / this.campaign.goal) * 100));
  }
}