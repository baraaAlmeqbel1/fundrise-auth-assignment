
 

import {
  ChangeDetectorRef,
  Component,
  OnInit,
  OnDestroy,
  inject
} from '@angular/core';

import { Subscription } from 'rxjs';
import { OwnerNavigationService } from '../../Owner/owner-sidebar/owner-navigation.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OwnerCampaignService } from './services/owner-campaign.service';

import {
  CategoryDto,
  UpsertCampaignDto,
  CampaignUpdateDto,
  RewardTierDto,
  TierPledgeDto,
  DailyRaisedDto
} from './models/owner-campaign.model';

interface OwnerCampaignDto {
  id: number;
  ownerId: number;
  title: string;
  summary: string;
  story: string;
  categoryId: number;
  categoryName: string;
  goal: number;
  durationDays: number;
  status: string;
  coverImageUrl?: string | null;
  totalRaised: number;
  backersCount: number;
  createdAt?: string;
  endDate?: string | null;
}

@Component({
  selector: 'app-owner-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './owner-dashboard.component.html',
  styleUrls: ['./owner-dashboard.component.scss']
})
export class OwnerDashboardComponent implements OnInit {
  private readonly campaignService = inject(OwnerCampaignService);
  private readonly cdr = inject(ChangeDetectorRef);
private readonly navigation = inject(OwnerNavigationService);
private navigationSubscription?: Subscription;
  campaigns: OwnerCampaignDto[] = [];
  categories: CategoryDto[] = [];
  dailyRaised: DailyRaisedDto[] = [];
  tierPledges: TierPledgeDto[] = [];

  loading = false;
  saving = false;
  errorMessage = '';
  successMessage = '';

  showForm = false;
  editingId: number | null = null;
  selectedCoverFile: File | null = null;
  draft: UpsertCampaignDto = this.emptyDraft();

  activeCampaignId: number | null = null;
  activeCampaign: OwnerCampaignDto | null = null;
  managementTab: 'tiers' | 'updates' = 'tiers';

  tiers: RewardTierDto[] = [];
  tierFormVisible = false;
  editingTierId: number | null = null;
  savingTier = false;
  tiersLoading = false;
  tierDraft: RewardTierDto = this.emptyTierDraft();

  updates: CampaignUpdateDto[] = [];
  updateFormVisible = false;
  savingUpdate = false;
  updatesLoading = false;

  updateDraft = {
    title: '',
    content: ''
  };

  // Compatibility properties used by the existing HTML.
  get statusMessage(): string {
    return this.successMessage;
  }

  set statusMessage(value: string) {
    this.successMessage = value;
  }

  get tierForm(): RewardTierDto {
    return this.tierDraft;
  }

  set tierForm(value: RewardTierDto) {
    this.tierDraft = value;
  }

  get showTierForm(): boolean {
    return this.tierFormVisible;
  }

  set showTierForm(value: boolean) {
    this.tierFormVisible = value;
  }

  get tierSaving(): boolean {
    return this.savingTier;
  }

  set tierSaving(value: boolean) {
    this.savingTier = value;
  }

  get updateForm(): { title: string; content: string } {
    return this.updateDraft;
  }

  set updateForm(value: { title: string; content: string }) {
    this.updateDraft = value;
  }

  get showUpdateForm(): boolean {
    return this.updateFormVisible;
  }

  set showUpdateForm(value: boolean) {
    this.updateFormVisible = value;
  }

  get updateSaving(): boolean {
    return this.savingUpdate;
  }

  set updateSaving(value: boolean) {
    this.savingUpdate = value;
  }

  campaignsTotalRaised(): number {
    return this.totalRaised;
  }

  campaignsTotalBackers(): number {
    return this.totalBackers;
  }

  campaignsLiveCount(): number {
    return this.liveCampaignsCount;
  }

 ngOnInit(): void {
  this.navigationSubscription = this.navigation.sectionSelected$.subscribe(
    (section: string) => {
      this.navigateToSection(section);
    }
  );

  this.loadCategories();
  this.loadDashboard();
}

ngOnDestroy(): void {
  this.navigationSubscription?.unsubscribe();
}

  private emptyDraft(): UpsertCampaignDto {
    return {
      title: '',
      summary: '',
      story: '',
      categoryId: 0,
      goal: 1000,
      durationDays: 30,
      coverImage: null,
      coverImageUrl: null
    };
  }

  private emptyTierDraft(): RewardTierDto {
    return {
      id: 0,
      campaignId: 0,
      title: '',
      description: '',
      amount: 0,
      minAmount: 0
    };
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  private handleError(error: any, fallback: string): void {
    console.error(error);

    this.errorMessage =
      error?.error?.message ||
      error?.error?.title ||
      error?.message ||
      fallback;

    this.cdr.detectChanges();
  }

  loadCategories(): void {
    this.campaignService.getCategories().subscribe({
      next: (items: CategoryDto[]) => {
        this.categories = Array.isArray(items) ? items : [];
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.handleError(error, 'Failed to load categories.');
      }
    });
  }

  getCategoryName(campaign: OwnerCampaignDto): string {
    if (campaign.categoryName?.trim()) {
      return campaign.categoryName;
    }

    return this.categories.find(
      category => category.id === campaign.categoryId
    )?.name ?? 'Not specified';
  }

  private normalizeCampaign(item: any): OwnerCampaignDto {
    return {
      id: Number(item.id ?? item.campaignId ?? 0),
      ownerId: Number(item.ownerId ?? 0),
      title: String(item.title ?? ''),
      summary: String(item.summary ?? ''),
      story: String(item.story ?? ''),
      categoryId: Number(item.categoryId ?? 0),
      categoryName: String(
        item.categoryName ?? item.category?.name ?? ''
      ),
      goal: Number(item.goal ?? item.goalAmount ?? 0),
      durationDays: Number(item.durationDays ?? 0),
      status: String(item.status ?? 'Draft'),
      coverImageUrl: item.coverImageUrl ?? item.imageUrl ?? null,
      totalRaised: Number(item.totalRaised ?? item.raisedAmount ?? 0),
      backersCount: Number(item.backersCount ?? item.backerCount ?? 0),
      createdAt: item.createdAt ?? undefined,
      endDate: item.endDate ?? null
    };
  }

  loadDashboard(): void {
    this.loading = true;
    this.clearMessages();

    this.campaignService.getMyCampaigns().subscribe({
      next: (response: any) => {
        const items = Array.isArray(response)
          ? response
          : response?.campaigns ??
            response?.items ??
            response?.data ??
            [];

        this.campaigns = Array.isArray(items)
          ? items.map((item: any) => this.normalizeCampaign(item))
          : [];

        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.loading = false;
        this.handleError(error, 'Failed to load your campaigns.');
      }
    });

    this.campaignService.getOwnerDashboard().subscribe({
      next: (response: any) => {
        this.dailyRaised = Array.isArray(response?.dailyRaised)
          ? response.dailyRaised
          : Array.isArray(response?.DailyRaised)
            ? response.DailyRaised
            : [];

        this.tierPledges = Array.isArray(response?.tierPledges)
          ? response.tierPledges
          : Array.isArray(response?.TierPledges)
            ? response.TierPledges
            : [];

        this.cdr.detectChanges();
      },
      error: (error: any) => {
        console.error('Dashboard analytics error:', error);
        this.dailyRaised = [];
        this.tierPledges = [];
        this.cdr.detectChanges();
      }
    });
  }

  getNormalizedStatus(status: string | null | undefined): string {
    return String(status ?? '')
      .trim()
      .replace(/[\s_-]/g, '')
      .toLowerCase();
  }

  getStatusLabel(status: string | null | undefined): string {
    const normalized = this.getNormalizedStatus(status);

    const labels: Record<string, string> = {
      draft: 'Draft',
      pendingreview: 'Pending Review',
      live: 'Live',
      rejected: 'Rejected',
      successful: 'Successful',
      failed: 'Failed',
      cancelled: 'Cancelled',
      completed: 'Completed'
    };

    return labels[normalized] ?? status ?? 'Not specified';
  }

  getStatusClass(status: string | null | undefined): string {
    const normalized = this.getNormalizedStatus(status);

    const classes: Record<string, string> = {
      draft: 'secondary',
      pendingreview: 'warning',
      live: 'success',
      rejected: 'danger',
      successful: 'success',
      failed: 'danger',
      cancelled: 'dark',
      completed: 'primary'
    };

    return classes[normalized] ?? 'secondary';
  }

  canEditCampaign(campaign: OwnerCampaignDto): boolean {
    const status = this.getNormalizedStatus(campaign.status);
    return status === 'draft' || status === 'rejected';
  }

  canSubmitCampaign(campaign: OwnerCampaignDto): boolean {
    return this.canEditCampaign(campaign);
  }

  getCampaignsByStatus(status: string): OwnerCampaignDto[] {
    const target = this.getNormalizedStatus(status);

    return this.campaigns.filter(
      campaign => this.getNormalizedStatus(campaign.status) === target
    );
  }

  get totalRaised(): number {
    return this.campaigns.reduce(
      (total, campaign) => total + campaign.totalRaised,
      0
    );
  }

  get totalBackers(): number {
    return this.campaigns.reduce(
      (total, campaign) => total + campaign.backersCount,
      0
    );
  }

  get liveCampaignsCount(): number {
    return this.getCampaignsByStatus('Live').length;
  }

  get pendingCampaignsCount(): number {
    return this.getCampaignsByStatus('PendingReview').length;
  }

  getCampaignProgress(campaign: OwnerCampaignDto): number {
    if (campaign.goal <= 0) {
      return 0;
    }

    return Math.min(
      100,
      Math.max(0, (campaign.totalRaised / campaign.goal) * 100)
    );
  }

  startCreate(): void {
    this.clearMessages();
    this.editingId = null;
    this.selectedCoverFile = null;
    this.draft = this.emptyDraft();
    this.showForm = true;
  }

  cancelForm(): void {
    this.showForm = false;
    this.editingId = null;
    this.selectedCoverFile = null;
    this.draft = this.emptyDraft();
  }

  startEdit(campaign: OwnerCampaignDto): void {
    if (!this.canEditCampaign(campaign)) {
      this.errorMessage =
        'This campaign cannot be edited in its current status.';
      return;
    }

    this.clearMessages();
    this.editingId = campaign.id;
    this.selectedCoverFile = null;

    this.draft = {
      title: campaign.title,
      summary: campaign.summary,
      story: campaign.story,
      categoryId: campaign.categoryId,
      goal: campaign.goal,
      durationDays: campaign.durationDays,
      coverImage: null,
      coverImageUrl: campaign.coverImageUrl ?? null
    };

    this.showForm = true;
  }

  onCoverImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;

    if (!file) {
      this.selectedCoverFile = null;
      return;
    }

    if (!file.type.startsWith('image/')) {
      this.errorMessage = 'Please select a valid image file.';
      input.value = '';
      this.selectedCoverFile = null;
      return;
    }

    this.selectedCoverFile = file;
    this.draft.coverImage = file;
    this.clearMessages();
  }

  saveCampaign(): void {
    this.clearMessages();

    if (!this.draft.title.trim()) {
      this.errorMessage = 'Campaign title is required.';
      return;
    }

    if (!this.draft.summary.trim()) {
      this.errorMessage = 'Campaign summary is required.';
      return;
    }

    if (!this.draft.story.trim()) {
      this.errorMessage = 'Campaign story is required.';
      return;
    }

    if (!this.draft.categoryId || this.draft.categoryId <= 0) {
      this.errorMessage = 'Please select a campaign category.';
      return;
    }

    if (!this.draft.goal || this.draft.goal <= 0) {
      this.errorMessage = 'The funding goal must be greater than zero.';
      return;
    }

    if (
      !this.draft.durationDays ||
      this.draft.durationDays < 7 ||
      this.draft.durationDays > 60
    ) {
      this.errorMessage = 'Campaign duration must be between 7 and 60 days.';
      return;
    }

    this.saving = true;

    const payload: UpsertCampaignDto = {
      ...this.draft,
      title: this.draft.title.trim(),
      summary: this.draft.summary.trim(),
      story: this.draft.story.trim(),
      coverImage: this.selectedCoverFile
    };

    const request$ = this.editingId !== null
      ? this.campaignService.updateCampaign(this.editingId, payload)
      : this.campaignService.createCampaign(payload);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.editingId = null;
        this.selectedCoverFile = null;
        this.draft = this.emptyDraft();
        this.successMessage = 'Campaign saved successfully.';
        this.loadDashboard();
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.saving = false;
        this.handleError(
          error,
          'Failed to save the campaign. Please check your input and try again.'
        );
      }
    });
  }

  submitForReview(campaign: OwnerCampaignDto): void {
    if (!this.canSubmitCampaign(campaign)) {
      return;
    }

    if (!window.confirm(
      `Are you sure you want to submit "${campaign.title}" for review?`
    )) {
      return;
    }

    this.clearMessages();

    this.campaignService.submitCampaign(campaign.id).subscribe({
      next: () => {
        this.successMessage = 'Campaign submitted for review successfully.';
        this.loadDashboard();
      },
      error: (error: any) => {
        this.handleError(error, 'Failed to submit the campaign for review.');
      }
    });
  }

  selectCampaign(campaign: OwnerCampaignDto): void {
    this.activeCampaign = campaign;
    this.activeCampaignId = campaign.id;
    this.managementTab = 'tiers';
    this.tierFormVisible = false;
    this.updateFormVisible = false;

    this.loadTiers(campaign.id);
    this.loadUpdates(campaign.id);
  }

  closeCampaignManagement(): void {
    this.activeCampaign = null;
    this.activeCampaignId = null;
    this.tiers = [];
    this.updates = [];
    this.tierFormVisible = false;
    this.updateFormVisible = false;
    this.tiersLoading = false;
    this.updatesLoading = false;
  }

  loadTiers(campaignId: number): void {
    this.tiersLoading = true;

    this.campaignService.getTiers(campaignId).subscribe({
      next: (items: RewardTierDto[]) => {
        this.tiers = Array.isArray(items) ? items : [];
        this.tiersLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.tiers = [];
        this.tiersLoading = false;
        this.handleError(error, 'Failed to load reward tiers.');
      }
    });
  }

  startTierCreate(): void {
    if (this.activeCampaignId === null) {
      return;
    }

    this.clearMessages();
    this.editingTierId = null;
    this.tierDraft = {
      ...this.emptyTierDraft(),
      campaignId: this.activeCampaignId
    };
    this.tierFormVisible = true;
  }

  startTierEdit(tier: RewardTierDto): void {
    this.clearMessages();
    this.editingTierId = tier.id;
    this.tierDraft = {
      ...tier,
      description: tier.description ?? ''
    };
    this.tierFormVisible = true;
  }

  cancelTierForm(): void {
    this.tierFormVisible = false;
    this.editingTierId = null;
    this.tierDraft = this.emptyTierDraft();
  }

  saveTier(): void {
    if (this.activeCampaignId === null) {
      this.errorMessage = 'Please select a campaign first.';
      return;
    }

    const title = this.tierDraft.title?.trim() ?? '';
    const description = this.tierDraft.description?.trim() ?? '';

    if (!title) {
      this.errorMessage = 'Reward tier title is required.';
      return;
    }

    if (!description) {
      this.errorMessage = 'Reward tier description is required.';
      return;
    }

    if (!Number.isFinite(this.tierDraft.amount) || this.tierDraft.amount <= 0) {
      this.errorMessage = 'Reward tier amount must be greater than zero.';
      return;
    }

    const minAmount = Number(this.tierDraft.minAmount ?? 0);

    if (!Number.isFinite(minAmount) || minAmount < 0) {
      this.errorMessage = 'Minimum amount cannot be negative.';
      return;
    }

    this.savingTier = true;
    this.clearMessages();

    const payload = {
      title,
      description,
      amount: Number(this.tierDraft.amount),
      minAmount
    };

    const request$ = this.editingTierId !== null
      ? this.campaignService.updateTier(
          this.activeCampaignId,
          this.editingTierId,
          payload
        )
      : this.campaignService.createTier(
          this.activeCampaignId,
          payload
        );

    request$.subscribe({
      next: () => {
        this.savingTier = false;
        this.cancelTierForm();
        this.successMessage = 'Reward tier saved successfully.';

        if (this.activeCampaignId !== null) {
          this.loadTiers(this.activeCampaignId);
        }
      },
      error: (error: any) => {
        this.savingTier = false;
        this.handleError(error, 'Failed to save the reward tier.');
      }
    });
  }

  deleteTier(tierOrId: RewardTierDto | number): void {
    if (this.activeCampaignId === null) {
      return;
    }

    const tier = typeof tierOrId === 'number'
      ? this.tiers.find(item => item.id === tierOrId)
      : tierOrId;

    const tierId = typeof tierOrId === 'number'
      ? tierOrId
      : tierOrId.id;

    if (!tierId || tierId <= 0) {
      this.errorMessage = 'The selected reward tier could not be found.';
      return;
    }

    const title = tier?.title ?? 'this reward tier';

    if (!window.confirm(`Are you sure you want to delete "${title}"?`)) {
      return;
    }

    this.clearMessages();

    this.campaignService.deleteTier(
      this.activeCampaignId,
      tierId
    ).subscribe({
      next: () => {
        this.successMessage = 'Reward tier deleted successfully.';

        if (this.activeCampaignId !== null) {
          this.loadTiers(this.activeCampaignId);
        }
      },
      error: (error: any) => {
        this.handleError(error, 'Failed to delete the reward tier.');
      }
    });
  }

  loadUpdates(campaignId: number): void {
    this.updatesLoading = true;

    this.campaignService.getUpdates(campaignId).subscribe({
      next: (items: CampaignUpdateDto[]) => {
        this.updates = Array.isArray(items) ? items : [];
        this.updatesLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        this.updates = [];
        this.updatesLoading = false;
        this.handleError(error, 'Failed to load campaign updates.');
      }
    });
  }


navigateToSection(section: string): void {
  switch (section) {
    case 'dashboard':
      this.cancelForm();
      this.closeCampaignManagement();
      window.scrollTo({ top: 0, behavior: 'smooth' });
      break;

    case 'my-campaigns':
      this.cancelForm();
      this.closeCampaignManagement();
      this.scrollToSection('my-campaigns');
      break;

    case 'create-campaign':
      this.startCreate();
      this.scrollToSection('create-campaign');
      break;

    case 'reward-tiers':
      this.openManagementSection('tiers');
      break;

    case 'campaign-updates':
      this.openManagementSection('updates');
      break;
  }
}

private scrollToSection(id: string): void {
  setTimeout(() => {
    document.getElementById(id)?.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    });
  }, 100);
}

private openManagementSection(tab: 'tiers' | 'updates'): void {
  if (!this.activeCampaign) {
    const firstCampaign = this.campaigns[0];

    if (!firstCampaign) {
      this.errorMessage = 'No campaigns available. Create a campaign first.';
      this.scrollToSection('my-campaigns');
      return;
    }

    this.selectCampaign(firstCampaign);
  }

  this.managementTab = tab;

  setTimeout(() => {
    this.scrollToSection(
      tab === 'tiers' ? 'reward-tiers' : 'campaign-updates'
    );
  }, 150);
}






  startUpdateCreate(): void {
    if (this.activeCampaignId === null) {
      return;
    }

    this.clearMessages();
    this.updateDraft = { title: '', content: '' };
    this.updateFormVisible = true;
  }

  cancelUpdateForm(): void {
    this.updateFormVisible = false;
    this.updateDraft = { title: '', content: '' };
  }

  saveUpdate(): void {
    if (this.activeCampaignId === null) {
      this.errorMessage = 'Please select a campaign first.';
      return;
    }

    const title = this.updateDraft.title.trim();
    const content = this.updateDraft.content.trim();

    if (!title) {
      this.errorMessage = 'Campaign update title is required.';
      return;
    }

    if (!content) {
      this.errorMessage = 'Campaign update content is required.';
      return;
    }

    this.savingUpdate = true;
    this.clearMessages();

    this.campaignService.createUpdate(
      this.activeCampaignId,
      { title, content }
    ).subscribe({
      next: () => {
        this.savingUpdate = false;
        this.cancelUpdateForm();
        this.successMessage = 'Campaign update published successfully.';

        if (this.activeCampaignId !== null) {
          this.loadUpdates(this.activeCampaignId);
        }
      },
      error: (error: any) => {
        this.savingUpdate = false;
        this.handleError(error, 'Failed to publish the campaign update.');
      }
    });
  }

  trackCampaign(index: number, campaign: OwnerCampaignDto): number {
    return campaign.id || index;
  }

  trackTier(index: number, tier: RewardTierDto): number {
    return tier.id || index;
  }

  trackUpdate(index: number, update: CampaignUpdateDto): string {
    return update.id != null && update.id > 0
      ? `update-${update.id}`
      : `update-new-${index}`;
  }

  trackDailyRaised(index: number, item: DailyRaisedDto): string {
    return `${item.date}-${index}`;
  }

  trackTierPledge(index: number, item: TierPledgeDto): string {
    const tierId = (item as any).tierId ?? index;
    return String(tierId);
  }
}
