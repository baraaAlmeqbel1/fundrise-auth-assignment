
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { environment } from '../../../environments/environment';

interface DashboardKpis {
  liveCampaignsCount: number;
  raisedThisMonth: number;
  successRate: number;
  backersThisMonth: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard implements OnInit {
  kpis: DashboardKpis = {
    liveCampaignsCount: 0,
    raisedThisMonth: 0,
    successRate: 0,
    backersThisMonth: 0,
  };

  loading = true;
  errorMessage = '';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    const token = sessionStorage.getItem('token');

    if (!token) {
      this.loading = false;
      this.errorMessage = 'Please log in to access the admin dashboard.';
      return;
    }

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`,
    });

    this.http
      .get<DashboardKpis>(
        `${environment.apiUrl}/admin/dashboard/kpis`,
        { headers }
      )
      .subscribe({
        next: (data) => {
          this.kpis = data;
          this.loading = false;
        },
        error: (error) => {
          console.error('Dashboard API error:', error);
          this.loading = false;

          if (error.status === 401) {
            this.errorMessage =
              'Your session is invalid or expired. Please log in again.';
          } else if (error.status === 403) {
            this.errorMessage =
              'Access denied. An Admin account is required.';
          } else {
            this.errorMessage =
              `Could not load dashboard. HTTP ${error.status}.`;
          }
        },
      });
  }
}
