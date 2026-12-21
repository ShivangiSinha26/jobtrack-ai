import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api.config';
import { Profile, UpdateProfileRequest } from './models';

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_BASE_URL}/profile`;

  get(): Observable<Profile> {
    return this.http.get<Profile>(this.url);
  }

  update(request: UpdateProfileRequest): Observable<Profile> {
    return this.http.put<Profile>(this.url, request);
  }
}
