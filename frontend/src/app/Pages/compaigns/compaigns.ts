

interface Campaign {
  id: number;
  title: string;
  category: string;
  description: string;
  image: string;
  raised: number;
  goal: number;
}


import { Component } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-compaigns',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  templateUrl: './compaigns.html',
})
export class Compaigns {
  campaigns: Campaign[] = [
    {
      id: 1,
      title: 'Build Better Tools',
      category: 'Technology',
      description: 'Develop useful digital tools that solve everyday problems.',
      image: 'https://images.unsplash.com/photo-1519389950473-47ba0277781c?w=600&h=420&fit=crop&auto=format',
      raised: 3000,
      goal: 5000,
    },
    {
      id: 2,
      title: 'Greener Tomorrow',
      category: 'Environment',
      description: 'Support greener spaces and sustainable community projects.',
      image: 'https://images.unsplash.com/photo-1441974231531-c6227db76b6e?w=600&h=420&fit=crop&auto=format',
      raised: 3750,
      goal: 5000,
    },
    {
      id: 3,
      title: 'Education for All',
      category: 'Education',
      description: 'Expand access to learning resources and education.',
      image: 'https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=600&h=420&fit=crop&auto=format',
      raised: 18000,
      goal: 20000,
    },
    {
      id: 4,
      title: 'Ideas Into Action',
      category: 'Technology',
      description: 'Help creators develop and launch promising ideas.',
      image: 'https://images.unsplash.com/photo-1556761175-b413da4baf72?w=600&h=420&fit=crop&auto=format',
      raised: 2050,
      goal: 5000,
    },
    {
      id: 5,
      title: 'Stronger Together',
      category: 'Community',
      description: 'Support local projects that bring people together.',
      image: 'https://images.unsplash.com/photo-1529156069898-49953e39b3ac?w=600&h=420&fit=crop&auto=format',
      raised: 2000,
      goal: 5000,
    },
    {
      id: 6,
      title: 'Small Business, Big Dreams',
      category: 'Technology',
      description: 'Help emerging founders grow their business ideas.',
      image: 'https://images.unsplash.com/photo-1556761175-b413da4baf72?w=600&h=420&fit=crop&auto=format',
      raised: 1700,
      goal: 10000,
    },
  ];

  getProgress(campaign: Campaign): number {
    if (campaign.goal <= 0) return 0;

    return Math.min(
      100,
      Math.round((campaign.raised / campaign.goal) * 100)
    );
  }
}