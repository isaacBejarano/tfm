import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

import { StoreService } from '@shared/services/store.service';
import { catchError, EMPTY } from 'rxjs';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // ctx DI
  const _router = inject(Router);
  const _storeSrv = inject(StoreService);
  const token: string = _storeSrv.state().accesToken;

  if (token !== '') req = req.clone({ headers: req.headers.set('Authorization', token) });
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      // Unauthorized
      if (error.status === 401) {
        _storeSrv.resetAll();
        _router.navigate(['']);
      }
      return EMPTY; // Use EMPTY only once! (for the last piped error catched from response)
    }),
  );
};
