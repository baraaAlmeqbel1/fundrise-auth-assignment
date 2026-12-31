import { Component, OnInit, OnDestroy } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { OwnerHeader } from '../owner-header/owner-header';
import { OwnerSidebar } from '../owner-sidebar/owner-sidebar';
import { OwnerFooter } from '../owner-footer/owner-footer';
@Component({
  selector: 'app-owner-layout',
  standalone: true,
  imports: [RouterOutlet, OwnerHeader, OwnerSidebar,OwnerFooter],
  templateUrl: './owner-layout.html',
  styleUrl: './owner-layout.scss',
})
export class OwnerLayout implements OnInit, OnDestroy {
  private bodyClasses = [
    'layout-fixed',
    'sidebar-expand-lg',
    'bg-body-tertiary',
  ];

  ngOnInit(): void {
    document.body.classList.add(...this.bodyClasses);
  }

  ngOnDestroy(): void {
    document.body.classList.remove(...this.bodyClasses);
  }
}