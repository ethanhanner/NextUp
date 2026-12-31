import { Component, inject, DestroyRef, signal, OnInit, computed } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DecimalPipe } from '@angular/common';
import { DashboardService } from './dashboard-service';
import { Dashboard } from './models/dashboard';
import { AuthService } from '@core/auth/auth-service';
import { DurationPipe } from '@shared/pipes/duration-pipe';

@Component({
  imports: [DecimalPipe, DurationPipe],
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
  backlogCompletionRate = computed(() => {
    const data = this.dashboard();
    if (!data || data.backlogTotalCount === 0) {
      return 0;
    }
    return Math.round((data.completedCount / data.backlogTotalCount) * 100);
  });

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
