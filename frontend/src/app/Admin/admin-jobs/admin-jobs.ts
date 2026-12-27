
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { finalize } from 'rxjs';
import { environment } from '../../../environments/environment';

type JobType = 'close-ended' | 'notify-ending';

interface JobResult {
  message?: string;
  jobId?: string | number;
}

@Component({
  selector: 'app-admin-jobs',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-jobs.html',
  styleUrl: './admin-jobs.scss'
})
export class AdminJobs {
  loadingJob: JobType | null = null;
  errorMessage = '';
  successMessage = '';
  lastJobId: string | number | null = null;
  lastJobName = '';

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  runJob(type: JobType): void {
    if (this.loadingJob !== null) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.lastJobId = null;
    this.lastJobName = '';

    const token = sessionStorage.getItem('token');

    if (!token) {
      this.errorMessage = 'Please log in as Admin first.';
      this.cdr.detectChanges();
      return;
    }

    const isClosingJob = type === 'close-ended';

    const endpoint = isClosingJob
      ? '/admin/jobs/close-ended-campaigns'
      : '/admin/jobs/notify-ending-soon';

    const jobName = isClosingJob
      ? 'Close Ended Campaigns'
      : 'Notify Campaigns Ending Soon';

    const confirmed = window.confirm(
      isClosingJob
        ? 'Run the job to process campaigns that have ended?'
        : 'Queue the job to notify users about campaigns ending soon?'
    );

    if (!confirmed) {
      return;
    }

    this.loadingJob = type;
    this.cdr.detectChanges();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    this.http.post<JobResult>(
      `${environment.apiUrl}${endpoint}`,
      {},
      { headers }
    )
    .pipe(
      finalize(() => {
        this.loadingJob = null;
        this.cdr.detectChanges();
      })
    )
    .subscribe({
      next: (result) => {
        this.lastJobName = jobName;
        this.lastJobId = result?.jobId ?? null;

        this.successMessage =
          result?.message ||
          (isClosingJob
            ? 'The close-ended campaigns job was triggered successfully.'
            : 'The ending-soon notifications job was queued successfully.');

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Admin job error:', error);

        if (error.status === 401) {
          this.errorMessage =
            'Your session has expired. Please log in again.';
        } else if (error.status === 403) {
          this.errorMessage =
            'Admin access is required to run this job.';
        } else if (error.status === 0) {
          this.errorMessage =
            'Cannot connect to the server. Make sure the backend is running.';
        } else {
          this.errorMessage =
            error.error?.message ||
            error.error?.title ||
            `Failed to run "${jobName}". Please try again.`;
        }

        this.cdr.detectChanges();
      }
    });
  }
}