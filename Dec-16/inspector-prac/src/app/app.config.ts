/*import { ApplicationConfig } from '@angular/core';

import {
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';


import { loggingInterceptor } from './logging-interceptor';

export const appConfig: ApplicationConfig = {

  providers: [

    provideHttpClient(

      withInterceptors([loggingInterceptor])

    )

  ]

};*/

/*import { HttpInterceptorFn } from '@angular/common/http';

export const headerInterceptor: HttpInterceptorFn = (req, next) => {

  const modifiedRequest = req.clone({ // request object is immutable, so we need to clone it and modify the clone

    setHeaders: {

      'X-Application-Name': 'AngularDemo'

    }

  });

  return next(modifiedRequest);

};*/




/*import { ApplicationConfig } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { headerInterceptor } from './header-interceptor';
import { errorInterceptor } from './error-interceptor';
import { loggingInterceptor } from './logging-interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideHttpClient(
      withInterceptors([loggingInterceptor,headerInterceptor,errorInterceptor])
    )
  ]
};*/

import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { performanceInterceptor } from './performance-interceptor';
import { ApplicationConfig } from '@angular/core';

export const appConfig: ApplicationConfig = {
  providers: [
    provideHttpClient(
      withInterceptors([performanceInterceptor])
    )
  ]
};