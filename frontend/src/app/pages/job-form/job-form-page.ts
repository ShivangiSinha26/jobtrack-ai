import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { getErrorMessage } from '../../core/http-error';
import { JobService } from '../../core/job.service';
import { APPLICATION_STATUSES, ApplicationStatus, JobApplicationRequest } from '../../core/models';

// One page for both "Add" (/jobs/new) and "Edit" (/jobs/5/edit)
@Component({
  selector: 'app-job-form-page',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './job-form-page.html',
})
export class JobFormPage implements OnInit {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly jobService = inject(JobService);
  private readonly router = inject(Router);

  // Filled from the route parameter ":id" (thanks to withComponentInputBinding in app.config.ts)
  readonly id = input<string>();
  readonly isEdit = computed(() => !!this.id());

  readonly statuses = APPLICATION_STATUSES;
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.group({
    company: ['', [Validators.required, Validators.maxLength(200)]],
    role: ['', [Validators.required, Validators.maxLength(200)]],
    location: ['', Validators.maxLength(200)],
    jobUrl: ['', [Validators.maxLength(500), Validators.pattern(/^https?:\/\/\S+$/i)]],
    status: ['Applied' as ApplicationStatus, Validators.required],
    appliedOn: [todayAsString(), Validators.required],
    notes: ['', Validators.maxLength(2000)],
    jobDescription: ['', Validators.maxLength(20000)],
  });

  ngOnInit(): void {
    const id = this.id();
    if (!id) {
      return;   // "Add" mode: keep the empty form
    }

    // "Edit" mode: load the job and fill the form
    this.loading.set(true);
    this.jobService.getById(Number(id)).subscribe({
      next: (job) => {
        this.form.patchValue({
          company: job.company,
          role: job.role,
          location: job.location ?? '',
          jobUrl: job.jobUrl ?? '',
          status: job.status,
          appliedOn: job.appliedOn,
          notes: job.notes ?? '',
          jobDescription: job.jobDescription ?? '',
        });
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(getErrorMessage(err));
        this.loading.set(false);
      },
    });
  }

  isInvalid(controlName: string): boolean {
    const control = this.form.get(controlName);
    return !!control && control.invalid && control.touched;
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const request: JobApplicationRequest = {
      company: value.company.trim(),
      role: value.role.trim(),
      location: emptyToNull(value.location),
      jobUrl: emptyToNull(value.jobUrl),
      status: value.status,
      appliedOn: value.appliedOn || null,
      notes: emptyToNull(value.notes),
      jobDescription: emptyToNull(value.jobDescription),
    };

    const id = this.id();
    const save$ = id ? this.jobService.update(Number(id), request) : this.jobService.create(request);

    this.saving.set(true);
    this.error.set(null);
    save$.subscribe({
      next: (job) => this.router.navigate(['/jobs', job.id]),
      error: (err) => {
        this.error.set(getErrorMessage(err));
        this.saving.set(false);
      },
    });
  }
}

function emptyToNull(value: string): string | null {
  const trimmed = value.trim();
  return trimmed ? trimmed : null;
}

// Today's date as "yyyy-MM-dd" (the format <input type="date"> and the API use)
function todayAsString(): string {
  const d = new Date();
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
}
