import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api.config';
import { ApplicationStatus, Dashboard, JobApplication, JobApplicationRequest } from './models';

// All calls to the job application endpoints. Components never call HttpClient directly.
@Injectable({ providedIn: 'root' })
export class JobService {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_BASE_URL}/jobapplications`;

  getAll(status: ApplicationStatus | '' = '', search = ''): Observable<JobApplication[]> {
    let params = new HttpParams();
    if (status) {
      params = params.set('status', status);
    }
    if (search.trim()) {
      params = params.set('search', search.trim());
    }
    return this.http.get<JobApplication[]>(this.url, { params });
  }

  getById(id: number): Observable<JobApplication> {
    return this.http.get<JobApplication>(`${this.url}/${id}`);
  }

  create(request: JobApplicationRequest): Observable<JobApplication> {
    return this.http.post<JobApplication>(this.url, request);
  }

  update(id: number, request: JobApplicationRequest): Observable<JobApplication> {
    return this.http.put<JobApplication>(`${this.url}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  match(id: number): Observable<JobApplication> {
    return this.http.post<JobApplication>(`${this.url}/${id}/match`, {});
  }
  
  getDashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${API_BASE_URL}/dashboard`);
  }
}
