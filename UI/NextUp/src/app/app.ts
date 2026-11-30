import { Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { Navbar } from '../core/layout/navbar/navbar';
import { MobileNavbar } from '../core/layout/mobile-navbar/mobile-navbar';


@Component({
  imports: [RouterOutlet, Navbar, MobileNavbar],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private http = inject(HttpClient);
  protected readonly title = signal('NextUp');
}
