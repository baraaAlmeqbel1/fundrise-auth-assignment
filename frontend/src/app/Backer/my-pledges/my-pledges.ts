import { Component, OnInit, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { BackerService, MyPledge } from '../backer.service';

@Component({
  selector: 'app-my-pledges',
  standalone: true,
  imports: [DatePipe, DecimalPipe],
  templateUrl: './my-pledges.html',
  styleUrl: './my-pledges.scss',
})
export class MyPledges implements OnInit {
  pledges = signal<MyPledge[]>([]);
  loading = signal(true);
  errorMessage = signal('');
  receiptError = signal('');

  constructor(private backerService: BackerService) {}

  ngOnInit(): void {
    this.loadPledges();
  }

  loadPledges(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.backerService.getMyPledges().subscribe({
      next: (data) => {
        this.pledges.set(data);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);

        if (error.status === 401) {
          this.errorMessage.set('Your session has expired. Please log in again.');
        } else {
          this.errorMessage.set('Could not load your pledges. Please try again.');
        }
      },
    });
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Paid':
        return 'bg-success';
      case 'Pending':
        return 'bg-warning text-dark';
      case 'Refunded':
        return 'bg-info text-dark';
      default:
        return 'bg-secondary';
    }
  }

    downloadReceipt(pledge: MyPledge): void {
    this.receiptError.set('');

    this.backerService.downloadReceipt(pledge.id).subscribe({
      next: (blob) => {
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `receipt-${pledge.id}.pdf`;
        link.click();
        URL.revokeObjectURL(url);
      },
      error: () => {
        this.receiptError.set('Could not download the receipt. Please try again.');
      },
    });
  }
}