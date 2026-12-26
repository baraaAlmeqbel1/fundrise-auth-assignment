import { Component, OnInit } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { BackerService } from '../backer.service';

@Component({
  selector: 'app-backer-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './backer-sidebar.html',
  styleUrl: './backer-sidebar.scss',
})
export class BackerSidebar implements OnInit {
  constructor(
    private router: Router,
    public backerService: BackerService
  ) {}

  ngOnInit(): void {
    this.backerService.refreshUnreadCount();
  }

  logout(event: Event): void {
    event.preventDefault();
    sessionStorage.removeItem('token');
    sessionStorage.removeItem('user');
    this.router.navigate(['/login']);
  }
}