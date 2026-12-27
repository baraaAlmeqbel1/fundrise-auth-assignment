
import { CommonModule } from '@angular/common';
import { Component, ChangeDetectorRef } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { environment } from '../../../environments/environment';

type ReportFormat = 'pdf' | 'excel';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reports.html',
  styleUrl: './reports.scss',
})
export class Reports {
  from = '';
  to = '';

  loadingFormat: ReportFormat | null = null;
  errorMessage = '';
  successMessage = '';

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  exportReport(format: ReportFormat): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.from || !this.to) {
      this.errorMessage = 'Please select both start and end dates.';
      return;
    }

    if (this.from > this.to) {
      this.errorMessage =
        'Start date must be before or equal to end date.';
      return;
    }

    const token = sessionStorage.getItem('token');

    if (!token) {
      this.errorMessage =
        'Your session has expired. Please log in again.';
      return;
    }

    const endpoint =
      format === 'pdf'
        ? '/admin/reports/campaigns'
        : '/admin/reports/campaigns/excel';

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`,
    });

    this.loadingFormat = format;
    this.cdr.detectChanges();

    this.http
      .get(`${environment.apiUrl}${endpoint}`, {
        headers,
        params: {
          from: `${this.from}T00:00:00`,
          to: `${this.to}T23:59:59`,
        },
        responseType: 'blob',
      })
      .pipe(
        finalize(() => {
          this.loadingFormat = null;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (blob: Blob) => {
          if (!blob.size) {
            this.errorMessage = 'The generated report is empty.';
            return;
          }

          const extension = format === 'pdf' ? 'pdf' : 'xlsx';
          const filename =
            `fundrise-report-${this.from}-${this.to}.${extension}`;

          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');

          link.href = url;
          link.download = filename;
          document.body.appendChild(link);
          link.click();
          link.remove();

          window.setTimeout(() => {
            window.URL.revokeObjectURL(url);
          }, 1000);

          this.successMessage =
            `${format.toUpperCase()} report downloaded successfully.`;
        },
        error: (error) => {
          console.error('Report export error:', error);

          if (error.status === 401 || error.status === 403) {
            this.errorMessage =
              'You are not authorized to export reports. Please log in as Admin.';
          } else if (error.status === 0) {
            this.errorMessage =
              'Cannot connect to the server. Make sure the backend is running.';
          } else {
            this.errorMessage =
              'Failed to generate the report. Please try again.';
          }
        },
      });
  }
}