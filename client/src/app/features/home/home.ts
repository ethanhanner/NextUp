import { Component, inject, DestroyRef, signal, OnInit } from '@angular/core';
import { DashboardService } from './dashboard-service';
import { Dashboard } from './models/dashboard';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AuthService } from '@core/auth/auth-service';

@Component({
  imports: [],
  selector: 'app-home',
  styleUrl: './home.scss',
  templateUrl: './home.html',
})
export class Home implements OnInit {
  private authService = inject(AuthService);
  private dashboardService = inject(DashboardService);
  private destroyRef = inject(DestroyRef);

  currentUser = this.authService.currentUser;
  dashboard = signal<Dashboard | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading.set(true);
    this.error.set(null);

    this.dashboardService.getDashboard()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.dashboard.set(data);
          this.loading.set(false);
        },
        error: (err) => {
          console.error('Error loading dashboard: ', err);
          this.error.set('Unable to load your dashboard. Please try again.');
          this.loading.set(false);
        }
      });
  }
}
