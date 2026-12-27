import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PledgeForm } from '../pledge-form/pledge-form';

@Component({
  selector: 'app-back-campaign',
  standalone: true,
  imports: [RouterLink, PledgeForm],
  templateUrl: './back-campaign.html',
  styleUrl: './back-campaign.scss',
})
export class BackCampaign {
  campaignId: number;

  constructor(private route: ActivatedRoute) {
    this.campaignId = Number(this.route.snapshot.paramMap.get('id'));
  }
}