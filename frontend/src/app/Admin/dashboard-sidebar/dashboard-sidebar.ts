
import { Component } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-dashboard-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './dashboard-sidebar.html',
  styleUrl: './dashboard-sidebar.scss',
})
export class DashboardSidebar {
  constructor(private router: Router) {}

  logout(event: Event): void {
    event.preventDefault();

    sessionStorage.removeItem('token');
    sessionStorage.removeItem('user');

    this.router.navigate(['/login']);
  }
}
