
import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  OnInit
} from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { environment } from '../../../environments/environment';

interface Category {
  id: number;
  name: string;
}

@Component({
  selector: 'app-categories-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './categories-management.html',
  styleUrl: './categories-management.scss'
})
export class CategoriesManagement implements OnInit {

  categories: Category[] = [];

  categoryName = '';
  editingCategoryId: number | null = null;

  loading = false;
  saving = false;
  deletingId: number | null = null;

  errorMessage = '';
  successMessage = '';
  searchTerm = '';

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  get filteredCategories(): Category[] {
    const term = this.searchTerm.trim().toLowerCase();

    if (!term) {
      return this.categories;
    }

    return this.categories.filter(category =>
      category.name.toLowerCase().includes(term) ||
      category.id.toString().includes(term)
    );
  }

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return new HttpHeaders(
      token ? { Authorization: `Bearer ${token}` } : {}
    );
  }

  loadCategories(): void {
    this.loading = true;
    this.errorMessage = '';
    this.cdr.detectChanges();

    this.http.get<Category[]>(
      `${environment.apiUrl}/Categories`
    )
    .pipe(
      finalize(() => {
        this.loading = false;
        this.cdr.detectChanges();
      })
    )
    .subscribe({
      next: (data) => {
        this.categories = data ?? [];
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load categories error:', error);

        this.errorMessage = this.getErrorMessage(
          error,
          'Failed to load categories.'
        );

        this.cdr.detectChanges();
      }
    });
  }

  saveCategory(): void {
    this.errorMessage = '';
    this.successMessage = '';

    const name = this.categoryName.trim();

    if (!name) {
      this.errorMessage = 'Please enter a category name.';
      this.cdr.detectChanges();
      return;
    }

    if (!sessionStorage.getItem('token')) {
      this.errorMessage = 'Please log in as Admin first.';
      this.cdr.detectChanges();
      return;
    }

    const duplicate = this.categories.some(category =>
      category.name.trim().toLowerCase() === name.toLowerCase() &&
      category.id !== this.editingCategoryId
    );

    if (duplicate) {
      this.errorMessage = 'This category already exists.';
      this.cdr.detectChanges();
      return;
    }

    const isEditing = this.editingCategoryId !== null;
    const categoryId = this.editingCategoryId;

    const body = { name };
    const headers = this.getHeaders();

    this.saving = true;
    this.cdr.detectChanges();

    const request = !isEditing
      ? this.http.post<Category>(
          `${environment.apiUrl}/Categories`,
          body,
          { headers }
        )
      : this.http.put<Category>(
          `${environment.apiUrl}/Categories/${categoryId}`,
          body,
          { headers }
        );

    request
      .pipe(
        finalize(() => {
          this.saving = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (result) => {
          if (!isEditing) {
            if (result && result.id !== undefined) {
              this.categories = [
                ...this.categories,
                result
              ].sort((a, b) => a.id - b.id);
            } else {
              this.loadCategories();
            }

            this.successMessage = 'Category added successfully.';
          } else {
            if (result && result.id !== undefined) {
              this.categories = this.categories.map(category =>
                category.id === result.id ? result : category
              );
            } else {
              this.loadCategories();
            }

            this.successMessage = 'Category updated successfully.';
          }

          this.categoryName = '';
          this.editingCategoryId = null;

          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error('Save category error:', error);

          this.errorMessage = this.getErrorMessage(
            error,
            'Failed to save category.'
          );

          this.cdr.detectChanges();
        }
      });
  }

  editCategory(category: Category): void {
    this.editingCategoryId = category.id;
    this.categoryName = category.name;

    this.errorMessage = '';
    this.successMessage = '';

    this.cdr.detectChanges();

    window.scrollTo({
      top: 0,
      behavior: 'smooth'
    });
  }

  cancelEdit(): void {
    this.categoryName = '';
    this.editingCategoryId = null;
    this.errorMessage = '';
    this.successMessage = '';

    this.cdr.detectChanges();
  }

  deleteCategory(category: Category): void {
    this.errorMessage = '';
    this.successMessage = '';

    const confirmed = window.confirm(
      `Are you sure you want to delete "${category.name}"?`
    );

    if (!confirmed) {
      this.cdr.detectChanges();
      return;
    }

    if (!sessionStorage.getItem('token')) {
      this.errorMessage = 'Please log in as Admin first.';
      this.cdr.detectChanges();
      return;
    }

    this.deletingId = category.id;
    this.cdr.detectChanges();

    this.http.delete(
      `${environment.apiUrl}/Categories/${category.id}`,
      { headers: this.getHeaders() }
    )
    .pipe(
      finalize(() => {
        this.deletingId = null;
        this.cdr.detectChanges();
      })
    )
    .subscribe({
      next: () => {
        this.categories = this.categories.filter(
          item => item.id !== category.id
        );

        this.successMessage = 'Category deleted successfully.';

        if (this.editingCategoryId === category.id) {
          this.categoryName = '';
          this.editingCategoryId = null;
        }

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Delete category error:', error);

        this.errorMessage = this.getErrorMessage(
          error,
          'Failed to delete category.'
        );

        this.cdr.detectChanges();
      }
    });
  }

  private getErrorMessage(error: any, fallback: string): string {
    if (error.status === 0) {
      return 'Cannot connect to the server. Make sure the backend is running.';
    }

    if (error.status === 401) {
      return 'Your session has expired. Please log in again.';
    }

    if (error.status === 403) {
      return 'You do not have permission to perform this action. Admin access is required.';
    }

    return error.error?.message ||
      error.error?.title ||
      fallback;
  }
}
