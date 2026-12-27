
import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import {
  Component,
  OnInit,
  OnDestroy,
  ChangeDetectorRef
} from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  Subject,
  EMPTY,
  debounceTime,
  distinctUntilChanged,
  switchMap,
  catchError,
  finalize,
  takeUntil
} from 'rxjs';

import { environment } from '../../../environments/environment';

interface AdminUser {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string | null;
  role: 'Admin' | 'CampaignOwner' | 'Backer' | string;
  photoUrl: string | null;
  isActive: boolean;
  createdAt: string;
}

interface AdminUsersPageResponse {
  items: AdminUser[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

@Component({
  selector: 'app-users-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './users-management.html',
  styleUrl: './users-management.scss',
})
export class UsersManagement implements OnInit, OnDestroy {
  users: AdminUser[] = [];

  searchTerm = '';

  loading = false;
  errorMessage = '';
  successMessage = '';

  currentPage = 1;
  pageSize = 10;
  totalCount = 0;
  totalPages = 0;

  changingRoleId: number | null = null;
  deactivatingUserId: number | null = null;

  roles = ['Admin', 'CampaignOwner', 'Backer'];

  private readonly requests$ = new Subject<{
    search: string;
    page: number;
  }>();

  private readonly searchInput$ = new Subject<string>();
  private readonly destroy$ = new Subject<void>();

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    console.log('Users Management page initialized');

    // Handle API requests and cancel outdated requests.
    this.requests$
      .pipe(
        switchMap(({ search, page }) => {
          const headers = this.getHeaders();

          if (!headers) {
            this.loading = false;
            this.cdr.detectChanges();
            return EMPTY;
          }

          let params = new HttpParams()
            .set('page', page)
            .set('pageSize', this.pageSize);

          if (search) {
            params = params.set('search', search);
          }

          this.loading = true;
          this.errorMessage = '';
          this.cdr.detectChanges();

          return this.http
            .get<AdminUsersPageResponse>(
              `${environment.apiUrl}/admin/users`,
              { headers, params }
            )
            .pipe(
              catchError((error) => {
                console.error('Load users error:', error);
                console.error('HTTP status:', error.status);
                console.error('Error response:', error.error);

                this.errorMessage = this.getErrorMessage(error);
                this.cdr.detectChanges();

                return EMPTY;
              }),
              finalize(() => {
                this.loading = false;
                this.cdr.detectChanges();
              })
            );
        }),
        takeUntil(this.destroy$)
      )
      .subscribe((response) => {
        this.users = response.items ?? [];
        this.currentPage = response.page;
        this.pageSize = response.pageSize;
        this.totalCount = response.totalCount;
        this.totalPages = response.totalPages;

        console.log('Users response:', response);

        this.cdr.detectChanges();

        if (
          this.totalPages > 0 &&
          this.currentPage > this.totalPages
        ) {
          this.requestUsers(
            this.searchTerm.trim(),
            this.totalPages
          );
        }
      });

    // Search automatically after the user pauses typing.
    this.searchInput$
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe((search) => {
        this.requestUsers(search.trim(), 1);
      });

    // Load users automatically when opening the page.
    this.loadUsers(1);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();

    this.searchInput$.complete();
    this.requests$.complete();
  }

  get activeUsersCount(): number {
    return this.users.filter(user => user.isActive).length;
  }

  get inactiveUsersCount(): number {
    return this.users.filter(user => !user.isActive).length;
  }

  get pageNumbers(): number[] {
    if (this.totalPages <= 0) {
      return [];
    }

    const start = Math.max(1, this.currentPage - 2);
    const end = Math.min(this.totalPages, this.currentPage + 2);
    const pages: number[] = [];

    for (let page = start; page <= end; page++) {
      pages.push(page);
    }

    return pages;
  }

  get firstDisplayedUser(): number {
    if (this.totalCount === 0 || this.users.length === 0) {
      return 0;
    }

    return (this.currentPage - 1) * this.pageSize + 1;
  }

  get lastDisplayedUser(): number {
    if (this.totalCount === 0 || this.users.length === 0) {
      return 0;
    }

    return Math.min(
      (this.currentPage - 1) * this.pageSize + this.users.length,
      this.totalCount
    );
  }

  private getHeaders(): HttpHeaders | null {
    const token = sessionStorage.getItem('token');

    if (!token) {
      this.errorMessage = 'Please log in as an Admin.';
      return null;
    }

    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
    });
  }

  private requestUsers(search: string, page: number): void {
    this.currentPage = page;

    this.requests$.next({
      search,
      page
    });
  }

  loadUsers(page: number = this.currentPage): void {
    this.requestUsers(this.searchTerm.trim(), page);
  }

  onSearchTermChange(): void {
    this.searchInput$.next(this.searchTerm);
  }

  searchUsers(): void {
    // Also supports pressing Enter in the search field.
    this.requestUsers(this.searchTerm.trim(), 1);
  }

  clearSearch(): void {
    this.searchTerm = '';
    this.successMessage = '';

    // Cancel the pending search and reload all users immediately.
    this.searchInput$.next('');
    this.requestUsers('', 1);
  }

  goToPage(page: number): void {
    if (
      this.loading ||
      page < 1 ||
      page > this.totalPages ||
      page === this.currentPage
    ) {
      return;
    }

    this.loadUsers(page);
  }

  previousPage(): void {
    if (!this.loading && this.currentPage > 1) {
      this.goToPage(this.currentPage - 1);
    }
  }

  nextPage(): void {
    if (!this.loading && this.currentPage < this.totalPages) {
      this.goToPage(this.currentPage + 1);
    }
  }

  getPhotoUrl(photoUrl: string): string {
    if (/^https?:\/\//i.test(photoUrl)) {
      return photoUrl;
    }

    const apiBaseUrl = environment.apiUrl.replace(/\/api\/?$/, '');
    const relativePath = photoUrl.replace(/^\/+/, '');

    return `${apiBaseUrl}/${relativePath}`;
  }

  onPhotoError(event: Event): void {
    const image = event.target as HTMLImageElement;
    image.style.display = 'none';
  }

  changeRole(user: AdminUser, newRole: string): void {
    if (
      user.role === newRole ||
      this.changingRoleId !== null
    ) {
      return;
    }

    const confirmed = window.confirm(
      `Change ${user.fullName}'s role to ${newRole}?`
    );

    if (!confirmed) {
      return;
    }

    const headers = this.getHeaders();

    if (!headers) {
      return;
    }

    const previousRole = user.role;

    this.changingRoleId = user.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.http
      .put(
        `${environment.apiUrl}/admin/users/${user.id}/role`,
        { RoleName: newRole },
        { headers }
      )
      .pipe(
        finalize(() => {
          this.changingRoleId = null;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: () => {
          user.role = newRole;

          this.successMessage =
            `Role updated for ${user.fullName}.`;

          this.loadUsers(this.currentPage);
          this.cdr.detectChanges();
        },
       error: (error) => {
  user.role = previousRole;

  console.error('Change role error:', error);
  console.error('Status:', error.status);
  console.error('Backend error body:', error.error);
console.error(
  'Validation errors:',
  JSON.stringify(error.error?.errors, null, 2)
);
  this.errorMessage =
    typeof error.error === 'string'
      ? error.error
      : error.error?.message
        ?? error.error?.title
        ?? 'Failed to update user role.';

  this.cdr.detectChanges();
}
      });
  }

  deactivateUser(user: AdminUser): void {
    if (
      !user.isActive ||
      this.deactivatingUserId !== null
    ) {
      return;
    }

    const confirmed = window.confirm(
      `Are you sure you want to deactivate ${user.fullName}'s account?`
    );

    if (!confirmed) {
      return;
    }

    const headers = this.getHeaders();

    if (!headers) {
      return;
    }

    this.deactivatingUserId = user.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.http
      .patch(
        `${environment.apiUrl}/admin/users/${user.id}/deactivate`,
        {},
        { headers }
      )
      .pipe(
        finalize(() => {
          this.deactivatingUserId = null;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: () => {
          this.successMessage =
            `${user.fullName}'s account has been deactivated.`;

          this.loadUsers(this.currentPage);
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Deactivate user error:', error);

          this.errorMessage = this.getErrorMessage(error);
          this.cdr.detectChanges();
        },
      });
  }

  private getErrorMessage(error: any): string {
    if (error.status === 0) {
      return 'Cannot connect to the API. Check that the backend is running.';
    }

    if (error.status === 400) {
      return error.error?.message ??
        'Invalid request. Check the submitted data.';
    }

    if (error.status === 401) {
      return 'Your session has expired. Please log in again.';
    }

    if (error.status === 403) {
      return 'Access denied. An Admin account is required.';
    }

    if (error.status === 404) {
      return 'The requested user or endpoint was not found.';
    }

    return error.error?.message ??
      `Something went wrong. HTTP ${error.status || 'unknown'}.`;
  }
}
