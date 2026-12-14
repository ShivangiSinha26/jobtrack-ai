import { ApplicationConfig } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import { authInterceptor } from './core/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    // withComponentInputBinding: route params like ":id" are passed to the component's input "id"
    provideRouter(routes, withComponentInputBinding()),
    // HttpClient + our interceptor that adds the JWT to every API call
    provideHttpClient(withInterceptors([authInterceptor])),
  ],
};
