
import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { OwnerNavigationService } from './owner-navigation.service';

@Component({
  selector: 'app-owner-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './owner-sidebar.html',
  styleUrl: './owner-sidebar.scss',
})
export class OwnerSidebar {
  private readonly navigation = inject(OwnerNavigationService);

  goToSection(section: string): void {
    this.navigation.navigateTo(section);
  }
}
