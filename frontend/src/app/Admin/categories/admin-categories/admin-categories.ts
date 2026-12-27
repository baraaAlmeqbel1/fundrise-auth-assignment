import { Component, OnInit, ChangeDetectorRef, NgZone } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CategoriesService, Category } from '../../../services/categories.service';

@Component({
  selector: 'app-admin-categories',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-categories.html',
  styleUrl: './admin-categories.scss',
})
export class AdminCategories implements OnInit {
  categories: Category[] = [];
  loading = true;
  errorMessage = '';
  successMessage = '';

  newCategoryName = '';
  editingId: number | null = null;
  editingName = '';

  constructor(
    private categoriesService: CategoriesService,
    private cdr: ChangeDetectorRef,
    private ngZone: NgZone
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.loading = true;
    this.errorMessage = '';

    this.categoriesService.getAll().subscribe({
      next: (data) => {
        this.ngZone.run(() => {
          this.categories = data;
          this.loading = false;
          this.cdr.detectChanges();
        });
      },
      error: (err) => {
        this.ngZone.run(() => {
          this.loading = false;
          this.errorMessage = `Failed to load categories (HTTP ${err.status}).`;
          this.cdr.detectChanges();
        });
      },
    });
  }

  addCategory(): void {
    const name = this.newCategoryName.trim();
    if (!name) return;

    this.successMessage = '';
    this.errorMessage = '';

    this.categoriesService.create(name).subscribe({
      next: () => {
        this.successMessage = `Category "${name}" added.`;
        this.newCategoryName = '';
        this.loadCategories();
      },
      error: (err) => {
        this.errorMessage = `Failed to add category (HTTP ${err.status}).`;
      },
    });
  }

  startEdit(cat: Category): void {
    this.editingId = cat.id;
    this.editingName = cat.name;
  }

  cancelEdit(): void {
    this.editingId = null;
    this.editingName = '';
  }

  saveEdit(id: number): void {
    const name = this.editingName.trim();
    if (!name) return;

    this.successMessage = '';
    this.errorMessage = '';

    this.categoriesService.update(id, name).subscribe({
      next: () => {
        this.successMessage = 'Category updated.';
        this.editingId = null;
        this.editingName = '';
        this.loadCategories();
      },
      error: (err) => {
        this.errorMessage = `Failed to update category (HTTP ${err.status}).`;
      },
    });
  }

  deleteCategory(cat: Category): void {
    if (!confirm(`Delete category "${cat.name}"?`)) return;

    this.successMessage = '';
    this.errorMessage = '';

    this.categoriesService.delete(cat.id).subscribe({
      next: () => {
        this.successMessage = `Category "${cat.name}" deleted.`;
        this.loadCategories();
      },
      error: (err) => {
        this.errorMessage = `Failed to delete category (HTTP ${err.status}).`;
      },
    });
  }
}