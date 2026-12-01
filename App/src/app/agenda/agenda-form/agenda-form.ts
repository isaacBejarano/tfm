import { Component, DestroyRef, inject, OnInit, output, Signal, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { form, FormField, maxLength, required } from '@angular/forms/signals';
import { BehaviorSubject, distinctUntilChanged, filter, tap } from 'rxjs';

import { AgendaPayload, CropDataSrc, MunicipalityDataSrc } from '@agenda/agenda-dto.type';
import { Season } from '@agenda/agenda.enum';
import { AgendaService } from '@agenda/agenda.service';
import { SnackbarService } from '@common/snackbar/snackbar.service';
import { Btn } from '@shared/components/btn';
import { MultiOptionSelector } from '@shared/components/multiselector';
import { OptionSelector } from '@shared/components/selector';
import { LanguageService } from '@shared/services/lang.service';
import { Store, StoreService } from '@shared/services/store.service';
import { validationBorder } from '@shared/utils/form-field.util';
import { checkGuidv7 } from '@shared/utils/params.util';

@Component({
  selector: 'app-agenda-form',
  templateUrl: './agenda-form.html',
  imports: [OptionSelector, MultiOptionSelector, Btn, FormField],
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
  private readonly _snackbarSrv = inject(SnackbarService);
  protected readonly languageSrv = inject(LanguageService);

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
  protected getSeason(): number {
    const toMonth = new Date().getMonth() + 1;
    return toMonth < 4
      ? Season.Winter
      : toMonth < 7
        ? Season.Spring
        : toMonth < 10
          ? Season.Summer
          : Season.Fall;
  }

  // MODEL
  private readonly _defaultAgenda = signal<AgendaPayload>({
    name: '',
    municipalityId: '',
    cropIds: '', // serialized
  });

  constructor() {
    this._defaultAgenda.update((agenda) => {
      const userId = this._store().userLogged?.id ?? '';
      return { ...agenda, userId };
    });
  }

  // FORM
  protected readonly form = form(this._defaultAgenda, (field) => {
    // name
    required(field.name, { message: "El campo 'Título' es obligatorio." });
    maxLength(field.name, 50); // Adds MAX_LENGTH property to HTML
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
      this.form.name().markAsDirty();
      this.form.municipalityId().markAsDirty();
      this.form.cropIds().markAsDirty();
      // ...
      return;
    }

    this._debounceForm$$.next(this.form().value());
  }

  // custom selector
  protected setMunicipality(id: string) {
    checkGuidv7(id);

    if (id === '') {
      this._snackbarSrv
        .setIcon('icon-info')
        .setMsg('No hay datos climáticos para este municipio')
        .notify()
        .during(2500);

      this.showCropSelector.set(false);
    }

    this.form.municipalityId().controlValue.set(id);
    const municipalitiy: MunicipalityDataSrc | null =
      this.municipalities().find((m) => m.id === id) ?? null;

    if (!municipalitiy) {
      this.form.cropIds().controlValue.set('');
      return;
    }

    const season: string = Season[this.getSeason()].toLowerCase();
    const payload = {
      clima: municipalitiy.clima,
      season: municipalitiy.seasons.includes(season) ? season : '',
    };

    this._agendaSrv
      .cropList(payload)
      .pipe(
        tap((crops) => {
          if (crops.count === 0) {
            const seasonES = this.languageSrv.toLangSeason('es', this.getSeason());

            this._snackbarSrv
              .setIcon('icon-info')
              .setMsg(`En ${seasonES.toLowerCase()}, no hay cultivos para '${municipalitiy.name}'`)
              .notify()
              .during(2500);

            this.form.cropIds().controlValue.set('');
            this.form.municipalityId().controlValue.set('');
            this.showCropSelector.set(false);
          } else {
            this.crops.set(crops.items);
            this.showCropSelector.set(true);
          }
        }),
      )
      .subscribe(); // 1-time subs
  }

  protected setCrop(ids: string) {
    this.form.cropIds().value.set(ids);
  }
}
