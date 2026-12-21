import { Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../core/auth.service';
import { getErrorMessage } from '../../core/http-error';
import { ProfileService } from '../../core/profile.service';

@Component({
  selector: 'app-profile-page',
  imports: [ReactiveFormsModule],
  templateUrl: './profile-page.html',
})
export class ProfilePage implements OnInit {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly profileService = inject(ProfileService);
  private readonly auth = inject(AuthService);

  readonly email = signal('');
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly saved = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    resumeText: ['', Validators.maxLength(30000)],
  });

  ngOnInit(): void {
    this.profileService.get().subscribe({
      next: (profile) => {
        this.email.set(profile.email);
        this.form.patchValue({ fullName: profile.fullName, resumeText: profile.resumeText ?? '' });
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(getErrorMessage(err));
        this.loading.set(false);
      },
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { fullName, resumeText } = this.form.getRawValue();
    this.saving.set(true);
    this.saved.set(false);
    this.error.set(null);

    this.profileService.update({ fullName: fullName.trim(), resumeText: resumeText.trim() || null }).subscribe({
      next: (profile) => {
        this.auth.updateFullName(profile.fullName);
        this.saving.set(false);
        this.saved.set(true);
      },
      error: (err) => {
        this.error.set(getErrorMessage(err));
        this.saving.set(false);
      },
    });
  }
}
