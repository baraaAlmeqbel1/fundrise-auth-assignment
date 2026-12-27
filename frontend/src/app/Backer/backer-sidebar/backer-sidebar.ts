import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { BackerService } from '../backer.service';

@Component({
  selector: 'app-backer-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './backer-sidebar.html',
  styleUrl: './backer-sidebar.scss',
})
export class BackerSidebar implements OnInit {
  constructor( public backerService: BackerService) {}

  ngOnInit(): void {
    this.backerService.refreshUnreadCount();
  }

  logout(event: Event): void {
    event.preventDefault();
    this.backerService.logout();
  }
}