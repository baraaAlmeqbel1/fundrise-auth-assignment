import { Component, OnInit } from '@angular/core';

interface LoggedInUser {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  photoUrl: string | null;
  role: string;
}

@Component({
  selector: 'app-backer-dashboard',
  standalone: true,
  imports: [],
  templateUrl: './backer-dashboard.html',
  styleUrl: './backer-dashboard.scss',
})
export class BackerDashboard implements OnInit {
  user: LoggedInUser | null = null;

  ngOnInit(): void {
    const userJson = sessionStorage.getItem('user');

    if (userJson) {
      this.user = JSON.parse(userJson);
    }
  }
}