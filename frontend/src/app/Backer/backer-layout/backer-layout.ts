import { Component, OnInit, OnDestroy } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { BackerHeader } from '../backer-header/backer-header';
import { BackerSidebar } from '../backer-sidebar/backer-sidebar';

@Component({
  selector: 'app-backer-layout',
  standalone: true,
  imports: [RouterOutlet, BackerHeader, BackerSidebar],
  templateUrl: './backer-layout.html',
  styleUrl: './backer-layout.scss',
})
export class BackerLayout implements OnInit, OnDestroy {
  private bodyClasses = ['layout-fixed', 'sidebar-expand-lg', 'bg-body-tertiary'];

  ngOnInit(): void {
    document.body.classList.add(...this.bodyClasses);
  }

  ngOnDestroy(): void {
    document.body.classList.remove(...this.bodyClasses);
  }

  
}