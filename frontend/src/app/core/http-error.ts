import { HttpErrorResponse } from '@angular/common/http';

// Turns any API error into one friendly sentence to show the user.
export function getErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      return 'Cannot reach the API. Make sure the backend is running on http://localhost:5080.';
    }

    const body = error.error;
    if (body?.message) {
      return body.message;                                   // e.g. { message: "Invalid email or password." }
    }
    if (body?.errors) {                                      // ASP.NET validation errors
      const first = Object.values(body.errors as Record<string, string[]>)[0];
      if (first?.length) {
        return first[0];
      }
    }
    if (body?.title) {
      return body.title;
    }
    return `Request failed (${error.status}).`;
  }
  return 'Something went wrong. Please try again.';
}
