import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Router } from '@angular/router';
@Component({
  selector: 'app-adminheader',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './adminheader.html',
  styleUrl: './adminheader.scss',
})
export class Adminheader {
  adminName = 'Admin';
  darkMode = false;
constructor(
  private router: Router
) {}

  toggleTheme(): void {
    this.darkMode = !this.darkMode;

    document.documentElement.setAttribute(
      'data-bs-theme',
      this.darkMode ? 'dark' : 'light'
    );
  }

logout(): void {
  const confirmed = window.confirm(
    'Are you sure you want to log out of the Admin Dashboard?'
  );

  if (!confirmed) {
    return;
  }

  sessionStorage.removeItem('token');

  this.router.navigate(['/login']);
}
}