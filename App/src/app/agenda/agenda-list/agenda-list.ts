import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

import { AgendaDto, AgendaPayload } from '@agenda/agenda-dto.type';
import { AgendaForm } from '@agenda/agenda-form/agenda-form';
import { AgendaService } from '@agenda/agenda.service';
import { Btn } from '@app/shared/components/btn';
import { GUID_EMPTY } from '@app/shared/constants/guuid-unit';
import { LanguageService } from '@shared/services/lang.service';
import { checkGuidv7 } from '@shared/utils/params.util';
import { debounceTime, tap } from 'rxjs';

@Component({
  selector: 'app-agenda-list',
  templateUrl: './agenda-list.html',
  imports: [Btn, AgendaForm],
  styles: `
    :host {
      display: block;
      margin: auto;
      max-width: var(--w-mobile);
    }
  `,
})
export class AgendaList {
  // DI
  private readonly _router = inject(Router);
  readonly languageSrv = inject(LanguageService);
  readonly _agendaSrv = inject(AgendaService);

  // CTRL
  ////

  protected readonly btnGraySlim: string = Btn.style('gray', 'outline', 'slim', [
    'raise',
    '3d-gray',
  ]);

  readonly formNew = signal<boolean>(false);

  // Model src
  // FIXME: get real Agenda by User Id & remove MOCKS
  private readonly _guidMock = GUID_EMPTY.slice(0, GUID_EMPTY.length - 1);
  // TODO:
  protected readonly agendas = signal<AgendaDto[]>([]);
  // protected readonly agendas = signal<AgendaDto[]>([
  //   {
  //     id: this._guidMock + '1',
  //     created: new Date().toISOString(), // ~today
  //     userId: '00000000-0000-0000-0000-000000000001',
  //     title: 'Agenda 1',
  //     seedingSeason: Season.Fall,
  //     gardenTasks: [],
  //   },
  //   {
  //     id: this._guidMock + '2',
  //     created: new Date().toISOString(), // ~today
  //     userId: '00000000-0000-0000-0000-000000000001',
  //     title: 'Agenda 2',
  //     seedingSeason: Season.Winter,
  //     gardenTasks: [],
  //   },
  // ]);

  protected agendaManagment(id: string): never | void {
    checkGuidv7(id);
    setTimeout(() => this._router.navigate(['agendas', id]), 250);
  }

  protected agendaNew() {
    setTimeout(() => this.formNew.update((open) => !open), 250);
  }

  protected onCreate(payload: AgendaPayload) {
    console.table(payload);
    this._agendaSrv
      .agendaNew(payload)
      .pipe(
        debounceTime(250),
        tap(() => this.formNew.set(false)),
      )
      .subscribe(); // 1-time susbs
  }
}
