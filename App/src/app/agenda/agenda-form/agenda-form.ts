import { Component, DestroyRef, inject, OnInit, output, Signal, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { form, FormField, maxLength, required } from '@angular/forms/signals';
import { BehaviorSubject, distinctUntilChanged, filter, tap } from 'rxjs';

import { AgendaPayload } from '@agenda/agenda-dto.type';
import { Agenda } from '@agenda/agenda-model.type';
import { Season } from '@agenda/agenda.enum';
import { Btn } from '@app/shared/components/btn';
import { OptionSelector } from '@shared/components/selector';
import { Store, StoreService } from '@shared/services/store.service';
import { validationBorder } from '@shared/utils/form-field.util';
// TODO: cerate barrels to import all files from @agenda for example

@Component({
  selector: 'app-agenda-form',
  templateUrl: './agenda-form.html',
  imports: [OptionSelector, Btn, FormField],
  styles: `
    :host {
      display: block;
    }
  `,
})
export class AgendaForm implements OnInit {
  // DI
  private readonly _destroyRef = inject(DestroyRef);
  private readonly _storeSrv = inject(StoreService);

  // FIXME: peristelos en memoria (STORE)
  readonly hasId = signal(false); // router
  readonly municipalities = signal([
    { name: 'M1' },
    { name: 'M2' },
    { name: 'M3' },
    { name: 'M4' },
    { name: 'M5' },
    { name: 'M6' },
    { name: 'M7' },
    { name: 'M8' },
    { name: 'M9' },
    { name: 'M10' },
    { name: 'M11' },
    { name: 'M12' },
    { name: 'M12' },
    { name: 'M12' },
    { name: 'M12' },
    { name: 'M12' },
    { name: 'M12' },
    { name: 'M12' },
    { name: 'M12' },
    { name: 'M12' },
  ]); // router

  // MODEL
  private readonly _defaultAgenda = signal<Agenda & { municipality: string }>({
    id: '',
    userId: '',
    title: '',
    created: '',
    seasonStart: Season.Winter,
    gardenTasks: [],
    municipality: '',
  });

  constructor() {
    this._defaultAgenda.update((agenda) => {
      const userId = this._store().userLogged?.id ?? '';
      return {
        ...agenda,
        userId,
      };
    });
  }

  // FORM
  protected readonly form = form(this._defaultAgenda, (field) => {
    // title
    required(field.title, { message: "El campo 'Título' es obligatorio." });
    maxLength(field.title, 50); // Adds MAX_LENGTH property to HTML
    // municipality
    required(field.municipality, { message: "El campo 'Municipio' es obligatorio." });
    // required(field.seasonStart, { message: "El campo 'Título' es obligatorio." });
    // TODO: selector de Season
    // TODO: selector de gardenTasks
  });

  // CTRL
  ////

  private readonly _store: Signal<Store> = this._storeSrv.state;

  // UI utils
  readonly validationBorder = validationBorder;
  protected readonly btnGray: string = Btn.style('gray', 'outline', 'normal', ['raise', '3d-gray']);
  protected readonly btnRoseSlim: string = Btn.style('rose', 'outline', 'slim', [
    'raise',
    '3d-rose',
  ]);

  // I/O
  protected readonly $agendaPayload = output<AgendaPayload>();

  // UX -> block rapid multiple submit
  private readonly _debounceForm$$ = new BehaviorSubject<AgendaPayload | null>(null);

  ngOnInit(): void {
    this._debounceForm$$
      .pipe(
        takeUntilDestroyed(this._destroyRef),
        filter((details) => details !== null),
        distinctUntilChanged((prev, curr) => JSON.stringify(prev) === JSON.stringify(curr)),
        tap((details) => this.$agendaPayload.emit(details)),
        tap(() => this._debounceForm$$.next(null)),
      )
      .subscribe();
  }

  protected onSubmit(e: Event): void {
    e.preventDefault();

    if (this.form().invalid()) {
      this.form.title().markAsDirty();
      this.form.municipality().markAsDirty();
      // ...
      return;
    }

    const form: Agenda = this.form().value();
    this._debounceForm$$.next(form);
  }

  protected setMunicipality(v: string) {
    this.form.municipality().controlValue.set(v);
  }
}
