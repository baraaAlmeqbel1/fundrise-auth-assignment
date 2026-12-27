import { Component, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { BackerService, AppNotification } from '../backer.service';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './notifications.html',
  styleUrl: './notifications.scss',
})
export class Notifications implements OnInit {
  notifications = signal<AppNotification[]>([]);
  loading = signal(true);
  errorMessage = signal('');

  constructor(private backerService: BackerService) {}

  ngOnInit(): void {
    this.loadNotifications();
  }

  loadNotifications(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.backerService.getNotifications().subscribe({
      next: (data) => {
        this.notifications.set(data);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);

        if (error.status === 401) {
          this.errorMessage.set('Your session has expired. Please log in again.');
        } else {
          this.errorMessage.set('Could not load notifications. Please try again.');
        }
      },
    });
  }

  markAsRead(notification: AppNotification): void {
    this.backerService.markAsRead(notification.id).subscribe({
      next: () => {
        this.notifications.update((list) =>
          list.map((n) =>
            n.id === notification.id ? { ...n, isRead: true } : n
          )
        );    
        this.backerService.refreshUnreadCount();
      },
    });
  }
}