
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './header.html',
  styleUrl: './header.scss',
})
export class Header {
  isDarkMode = localStorage.getItem('fundrise-dark-mode') === 'true';

  constructor() {
    this.applyTheme();
  }

  toggleDarkMode(): void {
    this.isDarkMode = !this.isDarkMode;

    localStorage.setItem(
      'fundrise-dark-mode',
      String(this.isDarkMode)
    );

    this.applyTheme();
  }
private applyTheme(): void {
  document.body.classList.toggle('dark-mode', this.isDarkMode);
  document.documentElement.classList.toggle('dark-mode', this.isDarkMode);
}
}
