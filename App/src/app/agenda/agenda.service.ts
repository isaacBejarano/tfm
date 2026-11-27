import { HttpClient, HttpStatusCode } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { filter, map, Observable } from 'rxjs';

import { CropDataSrc, MunicipalityDataSrc } from '@app/agenda/agenda-datasrc';
import { ResponseDto } from '@app/shared/types/dto.type';
import { WebService } from '@shared/services/web.service';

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

  cropList(payload: { clima: string; season: string }): Observable<CropDataSrc[]> {
    return this._http
      .post<ResponseDto<CropDataSrc>>(this._webSrv.API.get() + '/crops', payload, {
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
}
