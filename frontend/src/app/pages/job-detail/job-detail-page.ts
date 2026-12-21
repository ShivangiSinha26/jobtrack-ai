import { DatePipe } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { getErrorMessage } from '../../core/http-error';
import { JobService } from '../../core/job.service';
import { JobApplication } from '../../core/models';
import { ScoreRing } from '../../shared/score-ring';
import { StatusBadge } from '../../shared/status-badge';

@Component({
  selector: 'app-job-detail-page',
  imports: [RouterLink, DatePipe, StatusBadge, ScoreRing],
  templateUrl: './job-detail-page.html',
})
export class JobDetailPage implements OnInit {
  private readonly jobService = inject(JobService);
  private readonly router = inject(Router);

  readonly id = input.required<string>();     // from the route /jobs/:id

  readonly job = signal<JobApplication | null>(null);
  readonly error = signal<string | null>(null);
  readonly matching = signal(false);
  readonly matchError = signal<string | null>(null);

  ngOnInit(): void {
    this.jobService.getById(Number(this.id())).subscribe({
      next: (job) => this.job.set(job),
      error: (err) => this.error.set(getErrorMessage(err)),
    });
  }

  runMatch(): void {
    this.matching.set(true);
    this.matchError.set(null);

    this.jobService.match(Number(this.id())).subscribe({
      next: (job) => {
        this.job.set(job);
        this.matching.set(false);
      },
      error: (err) => {
        this.matchError.set(getErrorMessage(err));
        this.matching.set(false);
      },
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
