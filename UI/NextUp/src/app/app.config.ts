import { ApplicationConfig, inject, provideAppInitializer, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withViewTransitions } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { credentialsInterceptor } from '../core/http/interceptors/credentials.interceptor';
import { errorInterceptor } from '../core/http/interceptors/error.interceptor';
import { AppInitService } from '../core/auth/app-init-service';
import { lastValueFrom } from 'rxjs';
import { jwtInterceptor } from '../core/http/interceptors/jwt-interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withViewTransitions()),
    provideHttpClient(
      withInterceptors([
        credentialsInterceptor,
        jwtInterceptor,
        errorInterceptor
      ])
    ),
    provideAppInitializer(async () => {
      const initService = inject(AppInitService);
      return new Promise<void>((resolve) => {
        try {
          return lastValueFrom(initService.initialize());
        } finally {
          resolve();
        }
      })
    })
  ]
};
