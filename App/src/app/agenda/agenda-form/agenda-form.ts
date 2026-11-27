import { Component, DestroyRef, inject, OnInit, output, Signal, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { disabled, form, FormField, maxLength, required } from '@angular/forms/signals';
import { BehaviorSubject, distinctUntilChanged, filter, tap } from 'rxjs';

import { AgendaPayload } from '@agenda/agenda-dto.type';
import { Agenda } from '@agenda/agenda-model.type';
import { Season } from '@agenda/agenda.enum';
import { AgendaService } from '@agenda/agenda.service';
import { Btn } from '@shared/components/btn';
import { OptionSelector } from '@shared/components/selector';
import { Store, StoreService } from '@shared/services/store.service';
import { validationBorder } from '@shared/utils/form-field.util';
import { CropDataSrc, MunicipalityDataSrc } from '../agenda-datasrc';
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
  private readonly _agendaSrv = inject(AgendaService);

  // FIXME: persite datasrc en memoria (STORE)
  protected readonly hasId = signal(false); // router
  protected uncomputableIds: string[] = [];
  protected readonly municipalities = toSignal<MunicipalityDataSrc[], []>(
    this._agendaSrv.municipalityList().pipe(
      tap((municipalities) => {
        this.uncomputableIds = municipalities.filter((m) => m.clima === '').map((m) => m.id);
      }),
    ),
    { initialValue: [] },
  );
  protected readonly showCropSelector = signal(false);
  protected readonly crops = signal<CropDataSrc[]>([]);
  protected get getSeason(): number {
    const toMonth = new Date().getMonth() + 1;
    return toMonth < 4
      ? Season.Winter
      : toMonth < 7
        ? Season.Spring
        : toMonth < 10
          ? Season.Summer
          : Season.Fall;
  }

  // TODO: in memory STORE save

  // MODEL
  private readonly _defaultAgenda = signal<
    Omit<Agenda, 'userId' | 'created'> & { municipalityId: string; cropIds: string }
  >({
    id: '',
    title: '',
    municipalityId: '',
    cropIds: '', // serialized
    seedingSeason: Season[this.getSeason],
    // userId: '', API will
    // created: '', // API will
    gardenTasks: [],
  });

  constructor() {
    this._defaultAgenda.update((agenda) => {
      const userId = this._store().userLogged?.id ?? '';
      return { ...agenda, userId };
    });
  }

  // FORM
  protected readonly form = form(this._defaultAgenda, (field) => {
    // seedingSeason
    // TODO: auto input text Season
    required(field.seedingSeason, { message: "El campo 'Estación ' es obligatorio." });
    disabled(field.seedingSeason);
    // title
    required(field.title, { message: "El campo 'Título' es obligatorio." });
    maxLength(field.title, 50); // Adds MAX_LENGTH property to HTML
    // municipalityId
    required(field.municipalityId, { message: "El campo 'Municipio' es obligatorio." });
    // cropIds
    required(field.cropIds, { message: "El campo 'Cultivos' es obligatorio." });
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
      this.form.seedingSeason().markAsDirty();
      this.form.title().markAsDirty();
      this.form.municipalityId().markAsDirty();
      this.form.cropIds().markAsDirty();
      // ...
      return;
    }

    this._debounceForm$$.next(this.form().value());
  }

  // custom selector
  protected setMunicipality(id: string) {
    console.error(id);
    this.form.municipalityId().controlValue.set(id);
    this.showCropSelector.set(id !== '');

    const municipalitiy: MunicipalityDataSrc | null =
      this.municipalities().find((m) => m.id === id) ?? null;

    if (municipalitiy) {
      const season: string = Season[this.getSeason].toLowerCase();
      const payload = {
        clima: municipalitiy.clima,
        season: municipalitiy.seasons.includes(season) ? season : '',
      };

      this._agendaSrv
        .cropList(payload)
        .pipe(tap((crops) => this.crops.set(crops)))
        .subscribe(); // 1-time subs
    } else this.form.cropIds().controlValue.set('');
    // TODO: NORE: There's only Carrot to seed in Fall
  }

  protected setCrop(ids: string) {
    console.warn('seting crop...', ids);
    this.form.cropIds().controlValue.set(ids);
  }
}
