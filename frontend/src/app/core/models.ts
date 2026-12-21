// TypeScript shapes that mirror the API's DTOs (JSON uses camelCase).

export type ApplicationStatus = 'Wishlist' | 'Applied' | 'Interview' | 'Offer' | 'Rejected';

export const APPLICATION_STATUSES: ApplicationStatus[] = ['Wishlist', 'Applied', 'Interview', 'Offer', 'Rejected'];

export interface JobApplication {
  id: number;
  company: string;
  role: string;
  location: string | null;
  jobUrl: string | null;
  status: ApplicationStatus;
  appliedOn: string;            // "2026-12-13"
  notes: string | null;
  createdAt: string;
  jobDescription: string | null;
  matchScore: number | null;
  matchSummary: string | null;
  matchedKeywords: string[];
  missingKeywords: string[];
  matchEngine: string | null;
  matchedAt: string | null;
}

export interface JobApplicationRequest {
  company: string;
  role: string;
  location: string | null;
  jobUrl: string | null;
  status: ApplicationStatus;
  appliedOn: string | null;
  notes: string | null;
  jobDescription: string | null;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  email: string;
  fullName: string;
}

export interface Dashboard {
  total: number;
  byStatus: Record<ApplicationStatus, number>;
  appliedLast7Days: number;
  appliedLast30Days: number;
  responseRate: number;
  averageMatchScore: number | null;
  recent: JobApplication[];
}

export interface Profile {
  fullName: string;
  email: string;
  resumeText: string | null;
  createdAt: string;
}

export interface UpdateProfileRequest {
  fullName: string;
  resumeText: string | null;
}
