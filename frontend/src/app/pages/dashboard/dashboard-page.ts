import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { getErrorMessage } from '../../core/http-error';
import { JobService } from '../../core/job.service';
import { APPLICATION_STATUSES, Dashboard } from '../../core/models';
import { StatusBadge } from '../../shared/status-badge';

@Component({
  selector: 'app-dashboard-page',
  imports: [RouterLink, StatusBadge],
  templateUrl: './dashboard-page.html',
})
export class DashboardPage implements OnInit {
  private readonly jobService = inject(JobService);
  protected readonly auth = inject(AuthService);

  readonly statuses = APPLICATION_STATUSES;
  readonly data = signal<Dashboard | null>(null);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.jobService.getDashboard().subscribe({
      next: (dashboard) => this.data.set(dashboard),
      error: (err) => this.error.set(getErrorMessage(err)),
    });
  }

  // Width of each bar in the "By status" chart, as a % of all applications
  barWidth(count: number): number {
    const total = this.data()?.total ?? 0;
    return total > 0 ? (count / total) * 100 : 0;
  }
}
