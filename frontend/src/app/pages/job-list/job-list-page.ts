import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { getErrorMessage } from '../../core/http-error';
import { JobService } from '../../core/job.service';
import { APPLICATION_STATUSES, ApplicationStatus, JobApplication } from '../../core/models';
import { StatusBadge } from '../../shared/status-badge';

@Component({
  selector: 'app-job-list-page',
  imports: [FormsModule, RouterLink, DatePipe, StatusBadge],
  templateUrl: './job-list-page.html',
})
export class JobListPage implements OnInit {
  private readonly jobService = inject(JobService);

  readonly statuses = APPLICATION_STATUSES;
  readonly jobs = signal<JobApplication[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  // Filter values (bound with ngModel)
  status: ApplicationStatus | '' = '';
  search = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.jobService.getAll(this.status, this.search).subscribe({
      next: (jobs) => {
        this.jobs.set(jobs);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(getErrorMessage(err));
        this.loading.set(false);
      },
    });
  }

  onStatusChange(status: ApplicationStatus | ''): void {
    this.status = status;
    this.load();
  }

  remove(job: JobApplication): void {
    if (!confirm(`Delete "${job.role}" at ${job.company}?`)) {
      return;
    }

    this.jobService.delete(job.id).subscribe({
      next: () => this.jobs.update((list) => list.filter((j) => j.id !== job.id)),
      error: (err) => this.error.set(getErrorMessage(err)),
    });
  }

  scoreClass(score: number): string {
    return score >= 75 ? 'score-pill high' : score >= 50 ? 'score-pill medium' : 'score-pill low';
  }
}
