import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-owner-header',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './owner-header.html',
  styleUrl: './owner-header.scss',
})
export class OwnerHeader {
  constructor(private router: Router) {}

  get ownerName(): string {
    return (
      localStorage.getItem('fullName') ||
      localStorage.getItem('userName') ||
      'Campaign Owner'
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('fullName');
    localStorage.removeItem('userName');
    localStorage.removeItem('user');

    sessionStorage.removeItem('token');
    sessionStorage.removeItem('user');

    this.router.navigate(['/login']);
  }
}