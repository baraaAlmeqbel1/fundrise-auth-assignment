import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from '../header/header';
import { Footer } from '../footer/footer';

@Component({
  selector: 'app-public-layout',
  standalone: true,
  imports: [Header, Footer, RouterOutlet],
  templateUrl: './public-layout.html',
})
export class PublicLayout {}