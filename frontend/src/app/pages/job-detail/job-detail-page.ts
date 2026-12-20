import { DatePipe } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { getErrorMessage } from '../../core/http-error';
import { JobService } from '../../core/job.service';
import { JobApplication } from '../../core/models';
import { StatusBadge } from '../../shared/status-badge';

@Component({
  selector: 'app-job-detail-page',
  imports: [RouterLink, DatePipe, StatusBadge],
  templateUrl: './job-detail-page.html',
  styles: [`
    .details { display: grid; grid-template-columns: 120px 1fr; gap: 10px 16px; margin: 0; }
    .details dt { color: var(--muted); }
    .details dd { margin: 0; }
    `],
})
export class JobDetailPage implements OnInit {
  private readonly jobService = inject(JobService);
  private readonly router = inject(Router);

  readonly id = input.required<string>();     // from the route /jobs/:id

  readonly job = signal<JobApplication | null>(null);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.jobService.getById(Number(this.id())).subscribe({
      next: (job) => this.job.set(job),
      error: (err) => this.error.set(getErrorMessage(err)),
    });
  }

  remove(job: JobApplication): void {
    if (!confirm(`Delete "${job.role}" at ${job.company}?`)) {
      return;
    }

    this.jobService.delete(job.id).subscribe({
      next: () => this.router.navigate(['/jobs']),
      error: (err) => this.error.set(getErrorMessage(err)),
    });
  }
}