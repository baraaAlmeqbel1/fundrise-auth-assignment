
import {
  Component,
  OnInit,
  AfterViewInit,
  OnDestroy,
  ChangeDetectorRef,
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { finalize } from 'rxjs';

import {
  Chart,
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  Tooltip,
  Legend,
  Filler,
  BarController,
  BarElement,
} from 'chart.js';

import { environment } from '../../../environments/environment';

Chart.register(
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  Tooltip,
  Legend,
  Filler,
  BarController,
  BarElement
);

// Dashboard KPI data
interface DashboardKpis {
  liveCampaignsCount: number;
  raisedThisMonth: number;
  successRate: number;
  backersThisMonth: number;
}

// Monthly raised chart data
interface MonthlyRaised {
  year: number;
  month: number;
  amount: number;
}

// Campaigns ending soon
interface EndingCampaign {
  campaignId: number;
  title: string;
  goal: number;
  raisedAmount: number;
  percentageFunded: number;
  endDate: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard
  implements OnInit, AfterViewInit, OnDestroy
{
  Math = Math;

  // KPI values
  kpis: DashboardKpis = {
    liveCampaignsCount: 0,
    raisedThisMonth: 0,
    successRate: 0,
    backersThisMonth: 0,
  };

  loading = true;
  errorMessage = '';

  // Monthly raised chart
  chartLoading = true;
  chartError = '';
  monthlyRaised: MonthlyRaised[] = [];

  // Ending campaigns
  endingCampaigns: EndingCampaign[] = [];
  endingCampaignsLoading = true;
  endingCampaignsError = '';

  private chart?: Chart;
  private endingCampaignsChart?: Chart;

  private viewReady = false;
  private destroyed = false;

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadDashboard();
    this.loadMonthlyRaised();
    this.loadEndingCampaigns();
  }

  ngAfterViewInit(): void {
    this.viewReady = true;
    this.scheduleChartsRender();
  }

  ngOnDestroy(): void {
    this.destroyed = true;

    this.chart?.destroy();
    this.endingCampaignsChart?.destroy();
  }

  // Authorization headers
  private getHeaders(): HttpHeaders | null {
    const token = sessionStorage.getItem('token');

    if (!token) {
      return null;
    }

    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
    });
  }

  // Wait until Angular has updated the template.
  // This avoids calling afterNextRender outside an injection context.
  
  private scheduleChartsRender(attempt = 0): void {
    if (!this.viewReady || this.destroyed) {
      return;
    }

    setTimeout(() => {
      if (this.destroyed) {
        return;
      }

      // Check whether the canvases exist in the current DOM.
      const monthlyCanvas = document.getElementById(
        'monthlyRaisedChart'
      ) as HTMLCanvasElement | null;

      const endingCanvas = document.getElementById(
        'endingCampaignsChart'
      ) as HTMLCanvasElement | null;

      // A chart is ready if it is still loading, has an error,
      // has no data, or its canvas is available.
      const monthlyReady =
        this.chartLoading ||
        !!this.chartError ||
        this.monthlyRaised.length === 0 ||
        !!monthlyCanvas;

      const endingReady =
        this.endingCampaignsLoading ||
        !!this.endingCampaignsError ||
        this.endingCampaigns.length === 0 ||
        !!endingCanvas;

      // Retry while Angular is rendering the @if blocks.
      if (
        (!monthlyReady || !endingReady) &&
        attempt < 20
      ) {
        this.scheduleChartsRender(attempt + 1);
        return;
      }

      this.renderChartWhenReady();
      this.renderEndingCampaignsChart();
    }, 50);
  }

  // -----------------------------------------
  // 1. Load Dashboard KPI cards
  // -----------------------------------------
  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    const headers = this.getHeaders();

    if (!headers) {
      this.loading = false;
      this.errorMessage =
        'Please log in to access the admin dashboard.';

      this.cdr.detectChanges();
      this.scheduleChartsRender();
      return;
    }

    this.http
      .get<DashboardKpis>(
        `${environment.apiUrl}/admin/dashboard/kpis`,
        { headers }
      )
      .pipe(
        finalize(() => {
          this.loading = false;

          this.cdr.detectChanges();

          // The charts are inside the outer @if block,
          // which depends on the KPI loading state.
          this.scheduleChartsRender();
        })
      )
      .subscribe({
        next: (data) => {
          this.kpis = data;
          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error('Dashboard KPI error:', error);

          this.errorMessage = this.getErrorMessage(error);
          this.cdr.detectChanges();
        },
      });
  }

  // -----------------------------------------
  // 2. Load Monthly Raised Line Chart
  // -----------------------------------------
  loadMonthlyRaised(): void {
    this.chartLoading = true;
    this.chartError = '';

    const headers = this.getHeaders();

    if (!headers) {
      this.chartLoading = false;
      this.chartError =
        'Please log in to load the monthly chart.';

      this.cdr.detectChanges();
      this.scheduleChartsRender();
      return;
    }

    this.http
      .get<MonthlyRaised[]>(
        `${environment.apiUrl}/admin/dashboard/charts/monthly-raised`,
        { headers }
      )
      .pipe(
        finalize(() => {
          this.chartLoading = false;

          this.cdr.detectChanges();
          this.scheduleChartsRender();
        })
      )
      .subscribe({
        next: (data) => {
          console.log('Monthly raised response:', data);

          this.monthlyRaised = data ?? [];

          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error('Monthly raised chart error:', error);

          this.chartError = this.getErrorMessage(error);

          this.cdr.detectChanges();
        },
      });
  }

  // Render Monthly Raised Line Chart
  private renderChartWhenReady(): void {
    if (
      !this.viewReady ||
      this.destroyed ||
      this.loading ||
      this.errorMessage ||
      this.chartLoading ||
      this.chartError ||
      this.monthlyRaised.length === 0
    ) {
      return;
    }

    const canvas = document.getElementById(
      'monthlyRaisedChart'
    ) as HTMLCanvasElement | null;

    if (!canvas) {
      console.warn(
        'Monthly chart canvas not found: monthlyRaisedChart'
      );
      return;
    }

    // Prevent duplicate charts on the same canvas.
    this.chart?.destroy();

    const labels = this.monthlyRaised.map((item) =>
      new Date(
        item.year,
        item.month - 1,
        1
      ).toLocaleDateString('en-US', {
        month: 'short',
        year: 'numeric',
      })
    );

    const values = this.monthlyRaised.map(
      (item) => item.amount
    );

    this.chart = new Chart(canvas, {
      type: 'line',

      data: {
        labels,

        datasets: [
          {
            label: 'Amount Raised (JOD)',
            data: values,

            borderColor: '#0d6efd',
            backgroundColor: 'rgba(13, 110, 253, 0.12)',

            fill: true,
            tension: 0.35,
            borderWidth: 3,

            pointRadius: 4,
            pointHoverRadius: 6,
          },
        ],
      },

      options: {
        responsive: true,
        maintainAspectRatio: false,

        interaction: {
          intersect: false,
          mode: 'index',
        },

        plugins: {
          legend: {
            display: true,
            position: 'top',
          },

          tooltip: {
            callbacks: {
              label: (context) =>
                `Amount: ${Number(
                  context.parsed.y
                ).toLocaleString('en-US', {
                  minimumFractionDigits: 2,
                  maximumFractionDigits: 2,
                })} JOD`,
            },
          },
        },

        scales: {
          y: {
            beginAtZero: true,

            ticks: {
              callback: (value) =>
                Number(value).toLocaleString('en-US'),
            },
          },
        },
      },
    });

    console.log(
      'Monthly line chart rendered successfully.'
    );
  }

  // -----------------------------------------
  // 3. Load Campaigns Ending Soon
  // -----------------------------------------
  loadEndingCampaigns(): void {
    this.endingCampaignsLoading = true;
    this.endingCampaignsError = '';

    const headers = this.getHeaders();

    if (!headers) {
      this.endingCampaignsLoading = false;
      this.endingCampaignsError =
        'Please log in to load ending campaigns.';

      this.cdr.detectChanges();
      this.scheduleChartsRender();
      return;
    }

    this.http
      .get<EndingCampaign[]>(
        `${environment.apiUrl}/admin/dashboard/charts/top-ending-campaigns`,
        { headers }
      )
      .pipe(
        finalize(() => {
          this.endingCampaignsLoading = false;

          this.cdr.detectChanges();
          this.scheduleChartsRender();
        })
      )
      .subscribe({
        next: (data) => {
          console.log('Ending campaigns response:', data);

          this.endingCampaigns = data ?? [];

          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error('Ending campaigns error:', error);

          this.endingCampaignsError =
            this.getErrorMessage(error);

          this.cdr.detectChanges();
        },
      });
  }

  // -----------------------------------------
  // 4. Render Campaign Funding Progress Chart
  // -----------------------------------------
  private renderEndingCampaignsChart(): void {
    if (
      !this.viewReady ||
      this.destroyed ||
      this.loading ||
      this.errorMessage ||
      this.endingCampaignsLoading ||
      this.endingCampaignsError ||
      this.endingCampaigns.length === 0
    ) {
      return;
    }

    const canvas = document.getElementById(
      'endingCampaignsChart'
    ) as HTMLCanvasElement | null;

    if (!canvas) {
      console.warn(
        'Bar chart canvas not found: endingCampaignsChart'
      );
      return;
    }

    this.endingCampaignsChart?.destroy();

    const campaigns = this.endingCampaigns;

    this.endingCampaignsChart = new Chart(canvas, {
      type: 'bar',

      data: {
        labels: campaigns.map(
          (campaign) => campaign.title
        ),

        datasets: [
          {
            label: 'Funding Progress (%)',

            data: campaigns.map((campaign) =>
              Math.max(
                0,
                Math.min(
                  100,
                  campaign.percentageFunded
                )
              )
            ),

            backgroundColor: [
              '#0d6efd',
              '#20c997',
              '#ffc107',
              '#dc3545',
              '#6f42c1',
              '#fd7e14',
              '#0dcaf0',
              '#198754',
              '#d63384',
              '#6c757d',
            ],

            borderRadius: 5,
            borderSkipped: false,
          },
        ],
      },

      options: {
        indexAxis: 'y',
        responsive: true,
        maintainAspectRatio: false,

        plugins: {
          legend: {
            display: true,
            position: 'top',
          },

          tooltip: {
            callbacks: {
              label: (context) =>
                `Funding: ${Number(
                  context.parsed.x
                ).toFixed(2)}%`,
            },
          },
        },

        scales: {
          x: {
            beginAtZero: true,
            max: 100,

            title: {
              display: true,
              text: 'Funding Progress (%)',
            },

            ticks: {
              callback: (value) => `${value}%`,
            },
          },

          y: {
            ticks: {
              autoSkip: false,
            },
          },
        },
      },
    });

    console.log(
      'Campaign funding bar chart rendered successfully.'
    );
  }

  // -----------------------------------------
  // 5. HTTP Error Messages
  // -----------------------------------------
  private getErrorMessage(error: any): string {
    if (error.status === 0) {
      return 'Cannot connect to the API. Make sure the backend is running.';
    }

    if (error.status === 401) {
      return 'Your session is invalid or expired. Please log in again.';
    }

    if (error.status === 403) {
      return 'Access denied. An Admin account is required.';
    }

    if (error.status === 404) {
      return 'The requested API endpoint was not found.';
    }

    return `Could not load data. HTTP ${
      error.status || 'unknown'
    }.`;
  }
}
