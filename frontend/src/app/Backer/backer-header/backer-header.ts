import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BackerService } from '../backer.service';

@Component({
  selector: 'app-backer-header',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './backer-header.html',
  styleUrl: './backer-header.scss',
})
export class BackerHeader {
  user: { fullName: string; email: string } | null = null;

  constructor(public backerService: BackerService) {
    const userJson = sessionStorage.getItem('user');

    if (userJson) {
      this.user = JSON.parse(userJson);
    }
  }

  logout(event: Event): void {
    event.preventDefault();
    this.backerService.logout();
  }
}