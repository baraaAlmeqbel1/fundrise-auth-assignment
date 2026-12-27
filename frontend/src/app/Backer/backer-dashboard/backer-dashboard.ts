import { Component, OnInit, computed, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { BackerService, MyPledge } from '../backer.service';

interface LoggedInUser {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  photoUrl: string | null;
  role: string;
}

@Component({
  selector: 'app-backer-dashboard',
  standalone: true,
  imports: [DatePipe, DecimalPipe, RouterLink],
  templateUrl: './backer-dashboard.html',
  styleUrl: './backer-dashboard.scss',
})
export class BackerDashboard implements OnInit {
  user: LoggedInUser | null = null;

  pledges = signal<MyPledge[]>([]);
  followedCount = signal(0);
  loading = signal(true);
  errorMessage = signal('');

  totalPledged = computed(() =>
    this.pledges()
      .filter((p) => p.status === 'Paid')
      .reduce((sum, p) => sum + p.amount, 0)
  );

  recentPledges = computed(() => this.pledges().slice(0, 3));

  constructor(public backerService: BackerService) {}

  ngOnInit(): void {
    const userJson = sessionStorage.getItem('user');

    if (userJson) {
      this.user = JSON.parse(userJson);
    }

    this.backerService.refreshUnreadCount();

    forkJoin({
      pledges: this.backerService.getMyPledges(),
      following: this.backerService.getFollowedCampaigns(),
    }).subscribe({
      next: ({ pledges, following }) => {
        this.pledges.set(pledges);
        this.followedCount.set(following.length);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);

        if (error.status === 401) {
          this.errorMessage.set('Your session has expired. Please log in again.');
        } else {
          this.errorMessage.set('Could not load your dashboard. Please try again.');
        }
      },
    });
  }
}