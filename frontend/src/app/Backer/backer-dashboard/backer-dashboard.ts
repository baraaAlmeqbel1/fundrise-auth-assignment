
import { Component, OnInit, computed, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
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

  converting = signal(false);
  conversionMessage = signal('');
  conversionSuccess = signal(false);

  totalPledged = computed(() =>
    this.pledges()
      .filter(p => p.status === 'Paid')
      .reduce((sum, p) => sum + p.amount, 0)
  );

  recentPledges = computed(() => this.pledges().slice(0, 3));

  constructor(
    public backerService: BackerService,
    private router: Router
  ) {}

  ngOnInit(): void {
    const userJson = sessionStorage.getItem('user');

    if (userJson) {
      try {
        this.user = JSON.parse(userJson) as LoggedInUser;
      } catch {
        sessionStorage.removeItem('user');
        this.user = null;
      }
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
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);

        if (error.status === 401) {
          this.errorMessage.set(
            'Your session has expired. Please log in again.'
          );
        } else {
          this.errorMessage.set(
            'Could not load your dashboard. Please try again.'
          );
        }
      },
    });
  }

  requestCampaignOwner(): void {
    if (!this.user || this.user.role.toLowerCase() !== 'backer') {
      return;
    }

    const confirmed = window.confirm(
      'Are you sure you want to convert your Backer account to Campaign Owner?'
    );

    if (!confirmed) {
      return;
    }

    this.converting.set(true);
    this.conversionMessage.set('');
    this.conversionSuccess.set(false);

    this.backerService.requestCampaignOwner().subscribe({
      next: () => {
        this.converting.set(false);
        this.conversionSuccess.set(true);
        this.conversionMessage.set(
          'Your account was converted successfully. Please log in again to refresh your permissions.'
        );

        // Clear the old session because its token may still contain Backer role.
        sessionStorage.removeItem('token');
        sessionStorage.removeItem('user');

        setTimeout(() => {
          this.router.navigate(['/login'], {
            queryParams: { role: 'CampaignOwner' },
          });
        }, 1800);
      },
      error: (error: HttpErrorResponse) => {
        this.converting.set(false);
        this.conversionSuccess.set(false);

        if (error.status === 401) {
          this.conversionMessage.set(
            'Your session has expired. Please log in again.'
          );
        } else if (error.status === 403) {
          this.conversionMessage.set(
            'You are not allowed to perform this action.'
          );
        } else if (error.status === 404) {
          this.conversionMessage.set(
            'The conversion endpoint was not found. Please verify the API route.'
          );
        } else if (error.status === 409) {
          this.conversionMessage.set(
            'Your account may already be a Campaign Owner.'
          );
        } else {
          this.conversionMessage.set(
            error.error?.message ??
            error.error?.title ??
            'Could not convert your account. Please try again.'
          );
        }

        console.error('Campaign Owner conversion failed:', error);
      },
    });
  }
}
