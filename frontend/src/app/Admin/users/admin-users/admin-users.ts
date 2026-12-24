import { Component, OnInit, ChangeDetectorRef, NgZone } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminUsersService, AdminUser } from '../../../services/admin-users.service';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-users.html',
  styleUrl: './admin-users.scss',
})
export class AdminUsers implements OnInit {
  users: AdminUser[] = [];
  searchTerm = '';
  loading = true;
  errorMessage = '';
  successMessage = '';

  constructor(
    private usersService: AdminUsersService,
    private cdr: ChangeDetectorRef,
    private ngZone: NgZone
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;
    this.errorMessage = '';

    this.usersService.getUsers(this.searchTerm).subscribe({
      next: (data) => {
        this.ngZone.run(() => {
          this.users = data;
          this.loading = false;
          this.cdr.detectChanges();
        });
      },
      error: (err) => {
        this.ngZone.run(() => {
          this.loading = false;
          this.errorMessage = `Failed to load users (HTTP ${err.status}).`;
          this.cdr.detectChanges();
        });
      },
    });
  }

  onSearch(): void {
    this.loadUsers();
  }

  changeRole(user: AdminUser, newRole: string): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.usersService.changeRole(user.id, newRole).subscribe({
      next: () => {
        this.successMessage = `Role updated for ${user.fullName}.`;
        this.loadUsers();
      },
      error: (err) => {
        this.errorMessage = `Failed to change role (HTTP ${err.status}).`;
      },
    });
  }

  deactivate(user: AdminUser): void {
    if (!confirm(`Deactivate ${user.fullName}?`)) return;

    this.successMessage = '';
    this.errorMessage = '';

    this.usersService.deactivateUser(user.id).subscribe({
      next: () => {
        this.successMessage = `${user.fullName} has been deactivated.`;
        this.loadUsers();
      },
      error: (err) => {
        this.errorMessage = `Failed to deactivate user (HTTP ${err.status}).`;
      },
    });
  }
}