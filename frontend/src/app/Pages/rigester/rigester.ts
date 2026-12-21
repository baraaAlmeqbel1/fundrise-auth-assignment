
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { environment } from '../../../environments/environment';
import { CommonModule } from '@angular/common';
interface RegisterResponse {
  message?: string;
}

@Component({
  selector: 'app-rigester',
  standalone: true,
  imports: [FormsModule, RouterLink,CommonModule],
  templateUrl: './rigester.html',
  styleUrl: './rigester.scss',
})
export class Rigester {
  fullName = '';
  email = '';
  phoneNumber = '';
  password = '';
  confirmPassword = '';

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  onSubmit(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (
      !this.fullName.trim() ||
      !this.email.trim() ||
      !this.phoneNumber.trim() ||
      !this.password ||
      !this.confirmPassword
    ) {
      this.errorMessage = 'Please fill in all fields.';
      return;
    }

    if (this.password !== this.confirmPassword) {
      this.errorMessage = 'Passwords do not match.';
      return;
    }

    if (this.password.length < 8) {
      this.errorMessage = 'Password must be at least 8 characters.';
      return;
    }

    this.isLoading = true;

    const request = {
      fullName: this.fullName.trim(),
      email: this.email.trim(),
      phoneNumber: this.phoneNumber.trim(),
      password: this.password,
    };

    this.http
      .post<RegisterResponse>(
        `${environment.apiUrl}/auth/register`,
        request
      )
      .subscribe({
        next: () => {
          this.isLoading = false;
          this.successMessage =
            'Account created successfully! Redirecting to login...';

          setTimeout(() => {
            this.router.navigate(['/login']);
          }, 1200);
        },
        error: (error) => {
          this.isLoading = false;
          console.error('Registration error:', error);

          if (error.status === 0) {
            this.errorMessage =
              'Cannot connect to the server. Please try again.';
          } else if (error.status === 409) {
            this.errorMessage =
              'This email is already registered.';
          } else if (error.status === 400) {
            this.errorMessage =
              error.error?.message ||
              'Invalid registration data. Please check your details.';
          } else {
            this.errorMessage =
              'Registration failed. Please try again.';
          }
        },
      });
  }
}