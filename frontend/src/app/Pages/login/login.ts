import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { environment } from '../../../environments/environment';

interface LoginResponse {
  token: string;
  expiresAt: string;
  user: {
    id: number;
    fullName: string;
    email: string;
    phoneNumber: string;
    photoUrl: string | null;
    role: 'Admin' | 'CampaignOwner' | 'Backer';
  };
}

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  email = '';
  password = '';

  errorMessage = '';
  isLoading = false;

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  onSubmit(): void {
    if (!this.email.trim() || !this.password) {
      this.errorMessage = 'Please enter your email and password.';
      return;
    }

    this.errorMessage = '';
    this.isLoading = true;

    this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, {
        email: this.email.trim(),
        password: this.password,
      })
      .subscribe({
        next: (response) => {
          const cleanToken = (response.token ?? '').replace(/^Bearer\s+/i, '').trim();

          if (cleanToken) {
            localStorage.setItem('token', cleanToken);
            sessionStorage.setItem('token', cleanToken);
          }

          if (response.user) {
            const serializedUser = JSON.stringify(response.user);
            localStorage.setItem('user', serializedUser);
            sessionStorage.setItem('user', serializedUser);
          }

          this.isLoading = false;

          if (response.user.role === 'Admin') {
            this.router.navigate(['/admin/dashboard']);
          } else if (response.user.role === 'CampaignOwner') {
            this.router.navigate(['/owner-dashboard']);
          } else if (response.user.role === 'Backer') {
            this.router.navigate(['/backer/dashboard']);
          } else {
            this.errorMessage = 'Your account role is not supported.';
          }
        },
        error: (error) => {
          this.isLoading = false;

          if (error.status === 0) {
            this.errorMessage =
              'Cannot connect to the server. Check that the backend is running.';
          } else if (error.status === 400 || error.status === 401) {
            this.errorMessage = 'Invalid email or password.';
          } else {
            this.errorMessage = 'Login failed. Please try again.';
          }
        },
      });
  }
}