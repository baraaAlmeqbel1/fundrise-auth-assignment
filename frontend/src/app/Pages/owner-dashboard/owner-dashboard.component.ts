import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import {
  OwnerCampaignService,
  RewardTierDto,
  CampaignUpdateDto,
} from './services/owner-campaign.service';
import { OwnerCampaignSummary, UpsertCampaignDto } from './models/owner-campaign.model';

interface DailyRaisedEntry {
  date: string;
  amount: number;
}

interface OwnerDashboardResponse {
  campaigns?: OwnerCampaignSummary[];
  items?: OwnerCampaignSummary[];
  dailyRaised?: DailyRaisedEntry[];
  tierPledges?: unknown[];
}

@Component({
  selector: 'app-owner-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div style="padding: 16px; max-width: 960px;">
      <h2>Owner Dashboard</h2>

      <!-- Create / Edit Campaign -->
      <section style="border: 1px solid #ddd; padding: 12px; margin-bottom: 16px;">
        <h3>{{ editingId ? 'Edit Campaign' : 'Create Campaign Draft' }}</h3>
        <div style="display: flex; gap: 8px; flex-wrap: wrap;">
          <input [(ngModel)]="draft.title" placeholder="Title" />
          <input [(ngModel)]="draft.description" placeholder="Description" />
          <input type="number" [(ngModel)]="draft.goalAmount" placeholder="Goal" />
          <input type="number" [(ngModel)]="draft.durationDays" placeholder="Days" />
          <button type="button" (click)="saveDraft()">
            {{ editingId ? 'Update Campaign' : 'Save Draft' }}
          </button>
          <button *ngIf="editingId" type="button" (click)="cancelEdit()">Cancel</button>
        </div>
      </section>

      <p *ngIf="statusMessage" style="color: green;">{{ statusMessage }}</p>
      <p *ngIf="errorMessage" style="color: red;">{{ errorMessage }}</p>
      <p *ngIf="loading">Loading...</p>

      <div *ngIf="!loading && campaigns.length === 0" style="margin-bottom: 12px; color: #555;">
        Dashboard loaded ({{ dailyRaised.length }} daily entries, {{ tierPledges.length }} tier pledges).
        No campaigns array returned by this endpoint.
      </div>

      <!-- Campaigns List (when available) -->
      <div *ngFor="let c of campaigns" style="border: 1px solid #ccc; padding: 10px; margin-bottom: 8px;">
        <strong>{{ c.title }}</strong>
        — Status: {{ getField(c, 'status') }}
        — Goal: {{ getField(c, 'goalAmount') ?? getField(c, 'goal') }}
        <div style="margin-top: 6px; display: flex; gap: 8px;">
          <button type="button" (click)="selectCampaign(c.id)">Manage Tiers & Updates</button>
          <button type="button" (click)="startEdit(c)">Edit</button>
          <button type="button" (click)="submitForReview(c.id)">Submit for Review</button>
        </div>
      </div>

      <!-- Active Campaign Management (Submit, Reward Tiers, Updates) -->
      <section style="border: 1px solid #ddd; padding: 12px; margin-top: 16px;">
        <h3>Campaign Actions (Submit / Reward Tiers / Updates)</h3>
        <div style="display: flex; gap: 8px; flex-wrap: wrap; align-items: center; margin-bottom: 12px;">
          <label>
            Campaign ID:
            <input type="number" [(ngModel)]="activeCampaignId" style="width: 90px;" />
          </label>
          <button type="button" (click)="loadCampaignDetails()">Load Tiers & Updates</button>
          <button type="button" (click)="submitForReview(activeCampaignId)">Submit for Review</button>
        </div>

        <!-- Reward Tiers -->
        <div style="margin-top: 12px;">
          <h4>Reward Tiers</h4>
          <div style="display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 8px;">
            <input [(ngModel)]="tierForm.title" placeholder="Tier title" />
            <input [(ngModel)]="tierForm.description" placeholder="Tier description" />
            <input type="number" [(ngModel)]="tierForm.amount" placeholder="Amount" />
            <button type="button" (click)="saveTier()">
              {{ editingTierId ? 'Update Tier' : 'Add Tier' }}
            </button>
            <button *ngIf="editingTierId" type="button" (click)="cancelTierEdit()">Cancel</button>
          </div>
          <div *ngFor="let t of tiers" style="border: 1px solid #eee; padding: 8px; margin-bottom: 6px;">
            <strong>{{ t.title }}</strong> — {{ t.amount }}
            <span *ngIf="t.description"> ({{ t.description }})</span>
            <div style="margin-top: 4px; display: flex; gap: 8px;">
              <button type="button" (click)="startTierEdit(t)">Edit</button>
              <button type="button" (click)="deleteTier(t.id)">Delete</button>
            </div>
          </div>
        </div>

        <!-- Campaign Updates -->
        <div style="margin-top: 16px;">
          <h4>Campaign Updates</h4>
          <div style="display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 8px;">
            <input [(ngModel)]="updateForm.title" placeholder="Update title" />
            <input [(ngModel)]="updateForm.content" placeholder="Update content" />
            <button type="button" (click)="addUpdate()">Post Update</button>
          </div>
          <div *ngFor="let u of updates" style="border: 1px solid #eee; padding: 8px; margin-bottom: 6px;">
            <strong>{{ u.title }}</strong>
            <p style="margin: 4px 0 0;">{{ u.content }}</p>
          </div>
        </div>
      </section>
    </div>
  `,
  styles: [``],
})
export class OwnerDashboardComponent implements OnInit {
  private readonly campaignService = inject(OwnerCampaignService);
  private readonly cdr = inject(ChangeDetectorRef);

  campaigns: OwnerCampaignSummary[] = [];
  dailyRaised: DailyRaisedEntry[] = [];
  tierPledges: unknown[] = [];

  activeCampaignId = 1;
  tiers: RewardTierDto[] = [];
  updates: CampaignUpdateDto[] = [];

  editingId: number | null = null;
  editingTierId: number | null = null;
  statusMessage = '';
  errorMessage = '';
  loading = false;

  draft: UpsertCampaignDto = {
    title: '',
    description: '',
    goalAmount: 1000,
    durationDays: 30,
  };

  tierForm = {
    title: '',
    description: '',
    amount: 50,
  };

  updateForm = {
    title: '',
    content: '',
  };

  ngOnInit(): void {
    this.loadDashboard();
  }

  getField(obj: unknown, key: string): unknown {
    return (obj as Record<string, unknown>)?.[key];
  }

  private extractCampaigns(res: unknown): OwnerCampaignSummary[] {
    const data =
      res && typeof res === 'object'
        ? (res as OwnerDashboardResponse)
        : null;

    if (Array.isArray(data?.campaigns)) return data.campaigns;
    if (Array.isArray(data?.items)) return data.items;
    if (Array.isArray(res)) return res as OwnerCampaignSummary[];
    return [];
  }

  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    this.campaignService.getMyCampaigns().subscribe({
      next: (res: unknown) => {
        const data =
          res && typeof res === 'object'
            ? (res as OwnerDashboardResponse)
            : null;

        const list = this.extractCampaigns(res);

        this.dailyRaised = Array.isArray(data?.dailyRaised) ? data.dailyRaised : [];
        this.tierPledges = Array.isArray(data?.tierPledges) ? data.tierPledges : [];

        if (list.length > 0) {
          this.campaigns = list;
          this.loading = false;
          this.cdr.detectChanges();
          return;
        }

        const svc = this.campaignService as unknown as {
          getAllCampaigns?: () => Observable<unknown>;
          getCampaigns?: () => Observable<unknown>;
        };

        const fallback$ =
          typeof svc.getAllCampaigns === 'function'
            ? svc.getAllCampaigns()
            : typeof svc.getCampaigns === 'function'
              ? svc.getCampaigns()
              : null;

        if (!fallback$) {
          this.campaigns = [];
          this.loading = false;
          this.cdr.detectChanges();
          return;
        }

        fallback$.subscribe({
          next: (allRes: unknown) => {
            this.campaigns = this.extractCampaigns(allRes);
            this.loading = false;
            this.cdr.detectChanges();
          },
          error: () => {
            this.campaigns = [];
            this.loading = false;
            this.cdr.detectChanges();
          },
        });
      },
      error: (err) => {
        console.error('Dashboard error:', err);
        this.loading = false;
        this.errorMessage = 'Failed to load dashboard.';
        this.cdr.detectChanges();
      },
    });
  }

  selectCampaign(id: number): void {
    this.activeCampaignId = id;
    this.loadCampaignDetails();
  }

  loadCampaignDetails(): void {
    if (!this.activeCampaignId) return;
    this.errorMessage = '';

    this.campaignService.getRewardTiers(this.activeCampaignId).subscribe({
      next: (tiers) => {
        this.tiers = Array.isArray(tiers) ? tiers : [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Tiers error:', err);
        this.errorMessage = 'Failed to load reward tiers.';
        this.cdr.detectChanges();
      },
    });

    this.campaignService.getUpdates(this.activeCampaignId).subscribe({
      next: (updates) => {
        this.updates = Array.isArray(updates) ? updates : [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Updates error:', err);
        this.errorMessage = 'Failed to load updates.';
        this.cdr.detectChanges();
      },
    });
  }

  saveDraft(): void {
    this.errorMessage = '';
    this.statusMessage = '';

    const req$ = this.editingId
      ? this.campaignService.updateCampaign(this.editingId, this.draft)
      : this.campaignService.createCampaign(this.draft);

    req$.subscribe({
      next: () => {
        this.statusMessage = this.editingId ? 'Campaign updated.' : 'Draft saved.';
        this.cancelEdit();
        this.loadDashboard();
      },
      error: (err) => {
        console.error('Save campaign error:', err);
        this.errorMessage = 'Failed to save campaign.';
        this.cdr.detectChanges();
      },
    });
  }

  startEdit(c: OwnerCampaignSummary): void {
    const item = c as unknown as Record<string, unknown>;
    this.editingId = c.id;
    this.draft = {
      title: c.title,
      description: String(item['description'] ?? item['summary'] ?? ''),
      goalAmount: Number(item['goalAmount'] ?? item['goal'] ?? 1000),
      durationDays: Number(item['durationDays'] ?? 30),
    };
  }

  cancelEdit(): void {
    this.editingId = null;
    this.draft = { title: '', description: '', goalAmount: 1000, durationDays: 30 };
  }

  submitForReview(id: number): void {
    this.errorMessage = '';
    this.statusMessage = '';

    this.campaignService.submitCampaignForReview(id).subscribe({
      next: () => {
        this.statusMessage = 'Submitted for review.';
        this.loadDashboard();
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Submit review error:', err);
        this.errorMessage = 'Failed to submit for review.';
        this.cdr.detectChanges();
      },
    });
  }

  saveTier(): void {
    if (!this.activeCampaignId || !this.tierForm.title.trim()) return;
    this.errorMessage = '';
    this.statusMessage = '';

    const req$ = this.editingTierId
      ? this.campaignService.updateRewardTier(this.activeCampaignId, this.editingTierId, this.tierForm)
      : this.campaignService.createRewardTier(this.activeCampaignId, this.tierForm);

    req$.subscribe({
      next: () => {
        this.statusMessage = this.editingTierId ? 'Reward tier updated.' : 'Reward tier added.';
        this.cancelTierEdit();
        this.loadCampaignDetails();
      },
      error: (err) => {
        console.error('Save tier error:', err);
        this.errorMessage = 'Failed to save reward tier.';
        this.cdr.detectChanges();
      },
    });
  }

  startTierEdit(t: RewardTierDto): void {
    this.editingTierId = t.id;
    this.tierForm = {
      title: t.title,
      description: t.description ?? '',
      amount: t.amount,
    };
  }

  cancelTierEdit(): void {
    this.editingTierId = null;
    this.tierForm = { title: '', description: '', amount: 50 };
  }

  deleteTier(tierId: number): void {
    this.errorMessage = '';
    this.statusMessage = '';

    this.campaignService.deleteRewardTier(this.activeCampaignId, tierId).subscribe({
      next: () => {
        this.statusMessage = 'Reward tier deleted.';
        this.loadCampaignDetails();
      },
      error: (err) => {
        console.error('Delete tier error:', err);
        this.errorMessage = 'Failed to delete reward tier.';
        this.cdr.detectChanges();
      },
    });
  }

  addUpdate(): void {
    if (!this.activeCampaignId || !this.updateForm.title.trim() || !this.updateForm.content.trim()) {
      return;
    }
    this.errorMessage = '';
    this.statusMessage = '';

    this.campaignService.createUpdate(this.activeCampaignId, this.updateForm).subscribe({
      next: () => {
        this.statusMessage = 'Update posted.';
        this.updateForm = { title: '', content: '' };
        this.loadCampaignDetails();
      },
      error: (err) => {
        console.error('Post update error:', err);
        this.errorMessage = 'Failed to post update.';
        this.cdr.detectChanges();
      },
    });
  }
}