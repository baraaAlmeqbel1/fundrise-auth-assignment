
import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';

interface CampaignDetail {
  id: number;
  title: string;
  category: string;
  description: string;
  image: string;
  raised: number;
  goal: number;
  owner: string;
  daysLeft: number;
  updates: string[];
  rewards: string[];
}

@Component({
  selector: 'app-compaignsDetails',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  templateUrl: './compaignsDetails.html',
  styleUrl: './compaignsDetails.scss',
})
export class CompaignsDetails {
 campaign: CampaignDetail | undefined;

private campaigns: CampaignDetail[] =  [



    {
      id: 1,
      title: 'Build Better Tools',
      category: 'Technology',
      description:
        'Help develop useful digital tools that solve everyday problems. Your support helps the team improve their idea and bring it closer to reality.',
      image:
        'https://images.unsplash.com/photo-1519389950473-47ba0277781c?w=1200&h=700&fit=crop&auto=format',
      raised: 3000,
      goal: 5000,
      owner: 'FundRise Campaign Owner',
      daysLeft: 20,
      updates: [
        'The project plan is being prepared.',
        'Thank you to everyone supporting this idea.',
      ],
      rewards: [
        'Supporter: Help the project grow.',
        'Early Supporter: Get project progress updates.',
      ],
    },
    {
      id: 2,
      title: 'Greener Tomorrow',
      category: 'Environment',
      description:
        'Support greener spaces and sustainable community projects.',
      image:
        'https://images.unsplash.com/photo-1441974231531-c6227db76b6e?w=1200&h=700&fit=crop&auto=format',
      raised: 3750,
      goal: 5000,
      owner: 'FundRise Campaign Owner',
      daysLeft: 15,
      updates: ['The project is preparing its next steps.'],
      rewards: ['Supporter: Help this environmental project.'],
    },
    {
      id: 3,
      title: 'Education for All',
      category: 'Education',
      description:
        'Help expand access to learning resources and educational opportunities.',
      image:
        'https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=1200&h=700&fit=crop&auto=format',
      raised: 18000,
      goal: 20000,
      owner: 'FundRise Campaign Owner',
      daysLeft: 12,
      updates: ['The team is working on the project plan.'],
      rewards: ['Supporter: Help expand access to education.'],
    },
    {
      id: 4,
      title: 'Ideas Into Action',
      category: 'Technology',
      description:
        'Help creators develop and launch promising new ideas.',
      image:
        'https://images.unsplash.com/photo-1556761175-b413da4baf72?w=1200&h=700&fit=crop&auto=format',
      raised: 2050,
      goal: 5000,
      owner: 'FundRise Campaign Owner',
      daysLeft: 25,
      updates: ['The idea is taking shape.'],
      rewards: ['Supporter: Help bring this idea to life.'],
    },
    {
      id: 5,
      title: 'Stronger Together',
      category: 'Community',
      description:
        'Support local projects that respond to community needs.',
      image:
        'https://images.unsplash.com/photo-1529156069898-49953e39b3ac?w=1200&h=700&fit=crop&auto=format',
      raised: 2000,
      goal: 5000,
      owner: 'FundRise Campaign Owner',
      daysLeft: 18,
      updates: ['Community planning is underway.'],
      rewards: ['Supporter: Help strengthen the community.'],
    },
    {
      id: 6,
      title: 'Small Business, Big Dreams',
      category: 'Technology',
      description:
        'Help emerging founders develop and grow their business ideas.',
      image:
        'https://images.unsplash.com/photo-1556761175-b413da4baf72?w=1200&h=700&fit=crop&auto=format',
      raised: 1700,
      goal: 10000,
      owner: 'FundRise Campaign Owner',
      daysLeft: 30,
      updates: ['The founder is preparing the next project milestone.'],
      rewards: ['Supporter: Help a new business grow.'],
    },
  ];

  constructor(private route: ActivatedRoute) {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.campaign = this.campaigns.find(item => item.id === id);
  }

  get progress(): number {
    if (!this.campaign || this.campaign.goal <= 0) {
      return 0;
    }

    return Math.min(
      100,
      Math.round(
        (this.campaign.raised / this.campaign.goal) * 100
      )
    );
  }
}