import {
  HttpErrorResponse,
  HttpEventType,
  HttpInterceptorFn,
  HttpResponse,
  HttpStatusCode,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, filter, tap, throwError } from 'rxjs';

import { SnackbarService } from '@app/common/snackbar/snackbar.service';
import { ResponseDto } from '@shared/types/dto.type';

export const httpResponseMessageInterceptor: HttpInterceptorFn = (req, next) => {
  const _snackbarSrv = inject(SnackbarService); // DI

  return next(req).pipe(
    filter(
      (res): res is HttpResponse<ResponseDto<unknown>> =>
        res.type === HttpEventType.Response && res.ok && res.body !== null,
    ),
    tap((res) => snackbarNotify(res.body?.msg ?? 'Error.', res.ok, _snackbarSrv)), // never map middleware http res flow. Use tap for side fx!
    catchError((error: HttpErrorResponse) => {
      let msg: string = error?.error?.msg ?? clientErrorMsg(error.status);
      snackbarNotify(msg, error.ok, _snackbarSrv);
      return throwError(() => error);
    }),
  );
};

// AUX

const snackbarNotify = (_msg: string, isOk: boolean, snackbarSrv: SnackbarService) => {
  if (_msg === '') return;

  let msg: string = _msg;

  // Parse API Validation Serialized Mssages
  try {
    msg = Object.values<string>(JSON.parse(_msg)).join('. ');
  } catch (_) {
    msg = _msg;
  }

  snackbarSrv
    .setIcon(isOk ? 'icon-check' : 'icon-warning')
    .setMsg(msg)
    .notify()
    .during(4000);
};

const clientErrorMsg = (status: unknown): string => {
  return status === HttpStatusCode.BadGateway
    ? `Error ${status}: Puerta de enlace no válida. La API podría estar desconectada.`
    : 'Error no gestionado.';
  // other uncatched HttpStatusCode switch cases here...
};
