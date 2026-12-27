import { Component, OnInit, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { BackerService, RewardTier } from '../backer.service';

@Component({
  selector: 'app-pledge-form',
  standalone: true,
  imports: [FormsModule, DecimalPipe],
  templateUrl: './pledge-form.html',
  styleUrl: './pledge-form.scss',
})
export class PledgeForm implements OnInit {
  campaignId = input.required<number>();

  tiers = signal<RewardTier[]>([]);
  selectedTierId = signal<number | null>(null);
  amount = signal<number | null>(null);
  submitting = signal(false);
  errorMessage = signal('');

  constructor(private backerService: BackerService) {}

  ngOnInit(): void {
    this.backerService.getRewardTiers(this.campaignId()).subscribe({
      next: (data) => this.tiers.set(data),
    });
  }

  selectTier(tier: RewardTier | null): void {
    this.selectedTierId.set(tier ? tier.id : null);

    if (tier && (this.amount() ?? 0) < tier.minAmount) {
      this.amount.set(tier.minAmount);
    }
  }

  isTierFull(tier: RewardTier): boolean {
    return tier.remainingCount === 0;
  }

  submit(): void {
    this.errorMessage.set('');
    const amount = this.amount();

    if (!amount || amount <= 0) {
      this.errorMessage.set('Please enter an amount greater than zero.');
      return;
    }

    const tier = this.tiers().find((t) => t.id === this.selectedTierId());

    if (tier && amount < tier.minAmount) {
      this.errorMessage.set(`This reward requires at least ${tier.minAmount}.`);
      return;
    }

    this.submitting.set(true);

    this.backerService
      .createPledge(this.campaignId(), amount, this.selectedTierId())
      .subscribe({
        next: (response) => {
          window.location.href = response.approvalUrl;
        },
        error: (error) => {
          this.submitting.set(false);
          this.errorMessage.set(
            error.error?.message ?? 'Could not start the payment. Please try again.'
          );
        },
      });
  }
}