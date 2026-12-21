import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/auth.guard';
import { DashboardPage } from './pages/dashboard/dashboard-page';
import { JobDetailPage } from './pages/job-detail/job-detail-page';
import { JobFormPage } from './pages/job-form/job-form-page';
import { JobListPage } from './pages/job-list/job-list-page';
import { LoginPage } from './pages/login/login-page';
import { RegisterPage } from './pages/register/register-page';
import { ProfilePage } from './pages/profile/profile-page';

export const routes: Routes = [
  // Public pages (only when logged out)
  { path: 'login', component: LoginPage, canActivate: [guestGuard], title: 'Log in · JobTrack AI' },
  { path: 'register', component: RegisterPage, canActivate: [guestGuard], title: 'Register · JobTrack AI' },

  // Private pages (only when logged in)
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', component: DashboardPage, title: 'Dashboard · JobTrack AI' },
      { path: 'jobs', component: JobListPage, title: 'Applications · JobTrack AI' },
      { path: 'jobs/new', component: JobFormPage, title: 'Add application · JobTrack AI' },   // before jobs/:id
      { path: 'jobs/:id', component: JobDetailPage, title: 'Application · JobTrack AI' },
      { path: 'jobs/:id/edit', component: JobFormPage, title: 'Edit application · JobTrack AI' },
      { path: 'profile', component: ProfilePage, title: 'Profile · JobTrack AI' },
    ],
  },

  // Any unknown URL
  { path: '**', redirectTo: '' },
];
