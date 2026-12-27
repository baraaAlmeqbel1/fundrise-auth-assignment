import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { BackerService } from '../backer.service';

@Component({
  selector: 'app-payment-success',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './payment-success.html',
  styleUrl: './payment-success.scss',
})
export class PaymentSuccess implements OnInit {
  status = signal<'loading' | 'success' | 'pending' | 'error'>('loading');
  message = signal('');

  constructor(
    private route: ActivatedRoute,
    private backerService: BackerService
  ) {}

  ngOnInit(): void {
    const orderId = this.route.snapshot.queryParamMap.get('token');

    if (!orderId) {
      this.status.set('error');
      this.message.set('Missing payment reference.');
      return;
    }

    this.backerService.capturePayment(orderId).subscribe({
      next: (response) => {
        this.status.set(response.status === 'Paid' ? 'success' : 'pending');
        this.message.set(response.message);
      },
      error: (error) => {
        this.status.set('error');
        this.message.set(
          error.error?.message ?? 'We could not confirm your payment.'
        );
      },
    });
  }
}