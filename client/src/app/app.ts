import { Component, signal } from '@angular/core';
import { LandingPage } from './features/landing-page/landing-page';

@Component({
  imports: [LandingPage],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');
}
