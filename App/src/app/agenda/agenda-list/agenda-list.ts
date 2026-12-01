import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { debounceTime, tap } from 'rxjs';

import { AgendaDto, AgendaPayload, CropDto } from '@agenda/agenda-dto.type';
import { AgendaForm } from '@agenda/agenda-form/agenda-form';
import { Season } from '@agenda/agenda.enum';
import { AgendaService } from '@agenda/agenda.service';
import { Btn } from '@app/shared/components/btn';
import { LanguageService } from '@shared/services/lang.service';
import { ResponsiveService } from '@shared/services/responsive.service';
import { cdkAutoHeight } from '@shared/utils/cdk-virtualscroll.util';
import { checkGuidv7 } from '@shared/utils/params.util';

@Component({
  selector: 'app-agenda-list',
  templateUrl: './agenda-list.html',
  imports: [CommonModule, Btn, AgendaForm, ScrollingModule],
  styles: `
    :host {
      display: block;
      margin: auto;
      max-width: var(--w-tablet);
    }

    cdk-virtual-scroll-viewport::-webkit-scrollbar {
      width: 0.5rem;
      border-radius: 0.5rem;
    }
    cdk-virtual-scroll-viewport::-webkit-scrollbar-track {
      background: var(--color-stone-900);
      border-radius: 0.5rem;
    }
    cdk-virtual-scroll-viewport::-webkit-scrollbar-thumb {
      background: var(--color-stone-600);
      border-radius: 0.5rem;
    }
    cdk-virtual-scroll-viewport::-webkit-scrollbar-thumb:hover {
      background: var(--color-stone-500);
    }
  `,
})
export class AgendaList implements OnInit {
  // DI
  private readonly _router = inject(Router);
  readonly languageSrv = inject(LanguageService);
  readonly _agendaSrv = inject(AgendaService);
  private readonly _responsiveSrv = inject(ResponsiveService);

  // CTRL
  ////

  protected cdkAutoHeight = cdkAutoHeight;

  protected seasonDisplayName(season: string): Season {
    const displayName = (season[0].toUpperCase() +
      season.slice(1, season.length).toLowerCase()) as keyof typeof Season;

    return Season[displayName];
  }

  protected readonly btnGraySlim: string = Btn.style('gray', 'outline', 'slim', [
    'raise',
    '3d-gray',
  ]);
  protected readonly btnRedSlim: string = Btn.style('red', 'outline', 'slim', ['raise', '3d-red']);

  readonly formNew = signal<boolean>(false);
  protected readonly agendas = signal<AgendaDto[]>([]);

  protected readonly cdkHeightResponsive = signal<number>(0);
  private readonly _breakpoint = this._responsiveSrv.breakpoint;

  ngOnInit(): void {
    // mobile first
    if (this._responsiveSrv.expect(this._breakpoint.sx).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(525);
    else if (this._responsiveSrv.expect(this._breakpoint.md).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(680);
    else if (this._responsiveSrv.expect(this._breakpoint.big).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(630);
    else if (this._responsiveSrv.expect(this._breakpoint.k2).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(990);

    this._loadAgendaList();
  }

  protected toggleAgendaNew() {
    setTimeout(() => this.formNew.update((open) => !open), 250);
  }

  protected onCreate(payload: AgendaPayload) {
    this._agendaSrv
      .agendaNew(payload)
      .pipe(
        tap(() => this._loadAgendaList()),
        debounceTime(250),
        tap(() => this.formNew.set(false)),
      )
      .subscribe(); // 1-time susbs
  }

  protected onDelete(id: string) {
    checkGuidv7(id);
    alert('DELETE ' + id);
    // this._agendaSrv
    //   .agendaNew(payload)
    //   .pipe(
    //     tap(() => this._loadAgendaList()),
    //     debounceTime(250),
    //     tap(() => this.formNew.set(false)),
    //   )
    //   .subscribe(); // 1-time susbs
  }

  protected calendar(id: string, crops: CropDto[]): never | void {
    checkGuidv7(id);
    setTimeout(() => this._router.navigate(['agendas', id]), 250);
  }

  // AUX

  private _loadAgendaList() {
    this._agendaSrv
      .agendaList()
      .pipe(tap((items) => this.agendas.set(items)))
      .subscribe(); // 1-time subs
  }
}
