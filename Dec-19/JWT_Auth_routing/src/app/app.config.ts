import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from './auth-interceptor-interceptor';
import { errorInterceptor } from './error-interceptor-interceptor';

export const appConfig: ApplicationConfig = {
  providers: [

    provideRouter(routes), 
    provideHttpClient(
        withInterceptors([authInterceptor,errorInterceptor])
    )
  ]
};
