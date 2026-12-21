import { AfterViewInit, Component } from '@angular/core';
import { RouterLink } from '@angular/router';


declare const AOS: {
  init: (options?: {
    duration?: number;
    once?: boolean;
  }) => void;
};

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.scss',
})
export class Home implements AfterViewInit {
  ngAfterViewInit(): void {
    if (typeof AOS !== 'undefined') {
      AOS.init({
        duration: 700,
        once: true,
      });
    }
  }
}