import { HttpClient, HttpStatusCode } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { filter, map, Observable, of } from 'rxjs';

import { ResponseDto } from '@app/shared/types/dto.type';
import { WebService } from '@shared/services/web.service';
import {
  AgendaDto,
  AgendaPayload,
  AgendaViewDto,
  CropDataSrc,
  MunicipalityDataSrc,
} from './agenda-dto.type';

@Service()
export class AgendaService {
  // DI
  private readonly _http = inject(HttpClient);
  private readonly _webSrv = inject(WebService);

  // SRV
  ////

  municipalityList(): Observable<MunicipalityDataSrc[]> {
    return this._http
      .get<ResponseDto<MunicipalityDataSrc>>(this._webSrv.API.get() + '/municipalities', {
        responseType: 'json',
        observe: 'response',
      })
      .pipe(
        filter((res) => res.status === HttpStatusCode.Ok),
        map((res) => res.body),
        filter((body) => body !== null),
        filter((dto) => dto.count > 0),
        map((dto) => dto.items),
      );
  }

  cropList(payload: { clima: string; season: string }): Observable<ResponseDto<CropDataSrc>> {
    return this._http
      .post<ResponseDto<CropDataSrc>>(this._webSrv.API.get() + '/crops', payload, {
        responseType: 'json',
        observe: 'response',
      })
      .pipe(
        filter((res) => res.status === HttpStatusCode.Ok),
        map((res) => res.body),
        filter((body) => body !== null),
        map((dto) => dto),
      );
  }

  agendaNew(payload: AgendaPayload): Observable<Object> {
    return this._http.post<ResponseDto<Object>>(this._webSrv.API.get() + '/agendas', payload, {
      responseType: 'json',
      observe: 'response',
    });
  }

  agendaList(): Observable<AgendaDto[]> {
    return this._http
      .get<ResponseDto<AgendaDto>>(this._webSrv.API.get() + '/agendas', {
        responseType: 'json',
        observe: 'response',
      })
      .pipe(
        filter((res) => res.status === HttpStatusCode.Ok),
        map((res) => res.body),
        filter((body) => body !== null),
        map((dto) => dto.items),
      );
  }

  agendaDelete(id: string, name: string): Observable<boolean> {
    if (!confirm(`Eliminar agenda '${name}'?`)) return of(false); // TODO: turn PROMPT into nice Confirmation Modal

    return this._http
      .delete<ResponseDto<Object>>(this._webSrv.API.get() + `/agendas/${id}`, {
        responseType: 'json',
        observe: 'response',
      })
      .pipe(
        filter((res) => res.status === HttpStatusCode.Ok),
        map((res) => res.body),
        filter((dto) => dto !== null),
        map((dto) => dto.count === 0), // was deleted
      );
  }

  agenda(id: string): Observable<AgendaViewDto> {
    return this._http
      .get<ResponseDto<AgendaViewDto>>(this._webSrv.API.get() + `/agendas/${id}`, {
        responseType: 'json',
        observe: 'response',
      })
      .pipe(
        filter((res) => res.status === HttpStatusCode.Ok),
        map((res) => res.body),
        filter((dto) => dto !== null),
        filter((dto) => dto.count === 1),
        map((dto) => dto.items[0]),
      );
  }
}
