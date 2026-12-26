import { Component } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-backer-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './backer-sidebar.html',
  styleUrl: './backer-sidebar.scss',
})
export class BackerSidebar {
  constructor(private router: Router) {}

  logout(event: Event): void {
    event.preventDefault();
    sessionStorage.removeItem('token');
    sessionStorage.removeItem('user');
    this.router.navigate(['/login']);
  }
}