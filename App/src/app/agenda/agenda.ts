import { CommonModule } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { filter, map, tap } from 'rxjs';

import { AgendaViewDto, CropDataSrc, CropDto } from '@agenda/agenda-dto.type';
import { GardenAction, GardenIcon } from '@agenda/agenda-model.type';
import { AgendaService } from '@agenda/agenda.service';
import { Btn } from '@app/shared/components/btn';
import { MONTHS } from '@shared/constants/months';
import { LanguageService } from '@shared/services/lang.service';
import { earlyOrSameDateTime, lateOrSameDateTime, sameDateTime } from '@shared/utils/date.util';
import { checkGuidv7 } from '@shared/utils/params.util';
import { Season } from './agenda.enum';

type GardenTask = {
  order: number;
  action: GardenAction;
  dateInit: Date;
  dateEnd: Date;
  crops: CropDto[];
};

type GardenTaskRender = Pick<GardenTask, 'order' | 'action'> & {
  crops: CropDataSrc[];
};

type CropWildcard = Pick<GardenTaskRender, 'order' | 'action'> & { crops: any };

@Component({
  selector: 'app-agenda',
  templateUrl: './agenda.html',
  imports: [CommonModule, Btn],
  styles: `
    :host {
      display: block;
      margin: auto;
      max-width: var(--w-desktop);
    }
  `,
})
export class Agenda {
  // DI
  private readonly _destroyRef = inject(DestroyRef);
  private readonly _router = inject(Router);
  private readonly _activatedRoute = inject(ActivatedRoute);
  private readonly _agendaSrv = inject(AgendaService);
  readonly languageSrv = inject(LanguageService);

  // MODEL
  protected readonly agenda = signal<AgendaViewDto | null>(null); // src

  // CTRL
  ////

  protected readonly today = new Date();

  // Utils
  protected readonly sameDateTime = sameDateTime;

  // UI

  protected readonly Season = Season;
  protected readonly currentWeekGrid = signal<Date[]>([]);
  protected readonly currentWeekMonday = signal<Date | null>(null);
  protected readonly icons: Record<GardenAction, GardenIcon> = {
    seeding: '🌱',
    irrigation: '💧',
    harvest: '🚜',
    seedbed: '☘',
    thinning: '✂',
  };
  protected readonly colors: Record<GardenAction, string> = {
    seeding: 'text-amber-300',
    seedbed: 'text-green-300',
    thinning: 'text-rose-300',
    irrigation: 'text-sky-300',
    harvest: 'text-orange-300',
  };
  protected readonly btnGreenOutlineSlim: string = Btn.style('green', 'outline', 'slim', ['raise']);
  protected readonly btnGreenSlim: string = Btn.style('green', 'transparent', 'slim', ['raise']);
  protected readonly btnGraySlim: string = Btn.style('gray', 'outline', 'slim', [
    'raise',
    '3d-gray',
  ]);

  constructor() {
    this._router.events
      .pipe(
        takeUntilDestroyed(this._destroyRef),
        filter((e) => e instanceof NavigationEnd),
        map(() => this._activatedRoute),
        filter((route) => route !== null),
        map((route) => route.snapshot.params['id'] as string), // ID of agenda (from URL path var)
        tap((agendaId) => {
          // flat today's UTC Time before '_setWeekMonday()', '_renderWeekGrid()' and 'agenda' setup!
          this.today.setHours(0, 0, 0, 0); // mutate to flat UTC Time to 0 so it neglects hour:min:sec comparisons
          this._setWeekMonday();
          this._renderWeekGrid();

          checkGuidv7(agendaId);
          this._agendaSrv
            .agenda(agendaId)
            .pipe(
              tap((dto) => {
                // FIXME: remove MOCK
                // TODO: test 2 crops within year + PAST agendas
                const MOCK_AGENDA1: AgendaViewDto = {
                  id: '01a2398b-7467-79fd-b141-c99fdfe25198',
                  created: '2026-12-03T01:36:10.34329+00:00',
                  name: 'Agenda TEST',
                  municipalityName: 'Barcelona',
                  seedingSeason: 'winter',
                  clima: 'Csa',
                  crops: [
                    {
                      species: 'Capsicum annuum',
                      id: '01a2380d-a17c-7153-befe-07c6ed0b1dcd',
                      name: 'Pimiento Dulce',
                      clima: 'Csa',
                      seedingSeason: 'winter',
                      seedingInit: 'jan',
                      seedingEnd: 'mar',
                      hasSeedBed: true,
                      hasThinning: false,
                      harvestSeason: 'spring',
                      harvestInit: 'may',
                      harvestEnd: 'jul',
                      daysToHarvest: '150',
                      // every 4 days
                      wateringDays: [
                        '2026-01-01T00:00:00+01:00',
                        '2026-01-05T00:00:00+01:00',
                        '2026-01-09T00:00:00+01:00',
                        '2026-01-13T00:00:00+01:00',
                        '2026-01-17T00:00:00+01:00',
                        '2026-01-21T00:00:00+01:00',
                        '2026-01-25T00:00:00+01:00',
                        '2026-01-29T00:00:00+01:00',
                        '2026-02-02T00:00:00+01:00',
                        '2026-02-06T00:00:00+01:00',
                        '2026-02-10T00:00:00+01:00',
                        '2026-02-14T00:00:00+01:00',
                        '2026-02-18T00:00:00+01:00',
                        '2026-02-22T00:00:00+01:00',
                        '2026-02-26T00:00:00+01:00',
                        '2026-03-02T00:00:00+01:00',
                        '2026-03-06T00:00:00+01:00',
                        '2026-03-10T00:00:00+01:00',
                        '2026-03-14T00:00:00+01:00',
                        '2026-03-18T00:00:00+01:00',
                        '2026-03-22T00:00:00+01:00',
                        '2026-03-26T00:00:00+01:00',
                        '2026-03-30T00:00:00+02:00',
                        '2026-04-03T00:00:00+02:00',
                        '2026-04-07T00:00:00+02:00',
                        '2026-04-11T00:00:00+02:00',
                        '2026-04-15T00:00:00+02:00',
                        '2026-04-19T00:00:00+02:00',
                        '2026-04-23T00:00:00+02:00',
                        '2026-04-27T00:00:00+02:00',
                        '2026-05-01T00:00:00+02:00',
                        '2026-05-05T00:00:00+02:00',
                        '2026-05-09T00:00:00+02:00',
                        '2026-05-13T00:00:00+02:00',
                        '2026-05-17T00:00:00+02:00',
                        '2026-05-21T00:00:00+02:00',
                        '2026-05-25T00:00:00+02:00',
                        '2026-05-29T00:00:00+02:00',
                        '2026-06-02T00:00:00+02:00',
                        '2026-06-06T00:00:00+02:00',
                        '2026-06-10T00:00:00+02:00',
                        '2026-06-14T00:00:00+02:00',
                        '2026-06-18T00:00:00+02:00',
                        '2026-06-22T00:00:00+02:00',
                        '2026-06-26T00:00:00+02:00',
                        '2026-06-30T00:00:00+02:00',
                        '2026-07-04T00:00:00+02:00',
                        '2026-07-08T00:00:00+02:00',
                        '2026-07-12T00:00:00+02:00',
                        '2026-07-16T00:00:00+02:00',
                        '2026-07-20T00:00:00+02:00',
                        '2026-07-24T00:00:00+02:00',
                        '2026-07-28T00:00:00+02:00',
                      ],
                    },
                    {
                      species: 'Capsicum chinense',
                      id: '01a2380d-a17c-7431-b956-d5a59b6e3e4e',
                      name: 'Ghost Pepper / Naga Jolokia',
                      clima: 'Csa',
                      seedingSeason: 'winter',
                      seedingInit: 'jan',
                      seedingEnd: 'mar',
                      hasSeedBed: true,
                      hasThinning: false,
                      harvestSeason: 'spring',
                      harvestInit: 'jul',
                      harvestEnd: 'sep',
                      daysToHarvest: '210',
                      // every 4 days
                      wateringDays: [
                        '2026-01-01T00:00:00+01:00',
                        '2026-01-05T00:00:00+01:00',
                        '2026-01-09T00:00:00+01:00',
                        '2026-01-13T00:00:00+01:00',
                        '2026-01-17T00:00:00+01:00',
                        '2026-01-21T00:00:00+01:00',
                        '2026-01-25T00:00:00+01:00',
                        '2026-01-29T00:00:00+01:00',
                        '2026-02-02T00:00:00+01:00',
                        '2026-02-06T00:00:00+01:00',
                        '2026-02-10T00:00:00+01:00',
                        '2026-02-14T00:00:00+01:00',
                        '2026-02-18T00:00:00+01:00',
                        '2026-02-22T00:00:00+01:00',
                        '2026-02-26T00:00:00+01:00',
                        '2026-03-02T00:00:00+01:00',
                        '2026-03-06T00:00:00+01:00',
                        '2026-03-10T00:00:00+01:00',
                        '2026-03-14T00:00:00+01:00',
                        '2026-03-18T00:00:00+01:00',
                        '2026-03-22T00:00:00+01:00',
                        '2026-03-26T00:00:00+01:00',
                        '2026-03-30T00:00:00+02:00',
                        '2026-04-03T00:00:00+02:00',
                        '2026-04-07T00:00:00+02:00',
                        '2026-04-11T00:00:00+02:00',
                        '2026-04-15T00:00:00+02:00',
                        '2026-04-19T00:00:00+02:00',
                        '2026-04-23T00:00:00+02:00',
                        '2026-04-27T00:00:00+02:00',
                        '2026-05-01T00:00:00+02:00',
                        '2026-05-05T00:00:00+02:00',
                        '2026-05-09T00:00:00+02:00',
                        '2026-05-13T00:00:00+02:00',
                        '2026-05-17T00:00:00+02:00',
                        '2026-05-21T00:00:00+02:00',
                        '2026-05-25T00:00:00+02:00',
                        '2026-05-29T00:00:00+02:00',
                        '2026-06-02T00:00:00+02:00',
                        '2026-06-06T00:00:00+02:00',
                        '2026-06-10T00:00:00+02:00',
                        '2026-06-14T00:00:00+02:00',
                        '2026-06-18T00:00:00+02:00',
                        '2026-06-22T00:00:00+02:00',
                        '2026-06-26T00:00:00+02:00',
                        '2026-06-30T00:00:00+02:00',
                        '2026-07-04T00:00:00+02:00',
                        '2026-07-08T00:00:00+02:00',
                        '2026-07-12T00:00:00+02:00',
                        '2026-07-16T00:00:00+02:00',
                        '2026-07-20T00:00:00+02:00',
                        '2026-07-24T00:00:00+02:00',
                        '2026-07-28T00:00:00+02:00',
                        '2026-08-01T00:00:00+02:00',
                        '2026-08-05T00:00:00+02:00',
                        '2026-08-09T00:00:00+02:00',
                        '2026-08-13T00:00:00+02:00',
                        '2026-08-17T00:00:00+02:00',
                        '2026-08-21T00:00:00+02:00',
                        '2026-08-25T00:00:00+02:00',
                        '2026-08-29T00:00:00+02:00',
                        '2026-09-02T00:00:00+02:00',
                        '2026-09-06T00:00:00+02:00',
                        '2026-09-10T00:00:00+02:00',
                        '2026-09-14T00:00:00+02:00',
                        '2026-09-18T00:00:00+02:00',
                        '2026-09-22T00:00:00+02:00',
                        '2026-09-26T00:00:00+02:00',
                      ],
                    },
                    {
                      species: 'Solanum lycopersicum',
                      id: '01a2380d-a17c-7aad-bee9-6ebd824be25c',
                      name: 'Tomate Green Zebra',
                      clima: 'Csa',
                      seedingSeason: 'winter',
                      seedingInit: 'feb',
                      seedingEnd: 'may',
                      hasSeedBed: true,
                      hasThinning: false,
                      harvestSeason: 'summer',
                      harvestInit: 'jun',
                      harvestEnd: 'sep',
                      daysToHarvest: '150',
                      // every 6 days
                      wateringDays: [
                        '2026-02-01T00:00:00+01:00',
                        '2026-02-07T00:00:00+01:00',
                        '2026-02-13T00:00:00+01:00',
                        '2026-02-19T00:00:00+01:00',
                        '2026-02-25T00:00:00+01:00',
                        '2026-03-03T00:00:00+01:00',
                        '2026-03-09T00:00:00+01:00',
                        '2026-03-15T00:00:00+01:00',
                        '2026-03-21T00:00:00+01:00',
                        '2026-03-27T00:00:00+01:00',
                        '2026-04-02T00:00:00+02:00',
                        '2026-04-08T00:00:00+02:00',
                        '2026-04-14T00:00:00+02:00',
                        '2026-04-20T00:00:00+02:00',
                        '2026-04-26T00:00:00+02:00',
                        '2026-05-02T00:00:00+02:00',
                        '2026-05-08T00:00:00+02:00',
                        '2026-05-14T00:00:00+02:00',
                        '2026-05-20T00:00:00+02:00',
                        '2026-05-26T00:00:00+02:00',
                        '2026-06-01T00:00:00+02:00',
                        '2026-06-07T00:00:00+02:00',
                        '2026-06-13T00:00:00+02:00',
                        '2026-06-19T00:00:00+02:00',
                        '2026-06-25T00:00:00+02:00',
                        '2026-07-01T00:00:00+02:00',
                        '2026-07-07T00:00:00+02:00',
                        '2026-07-13T00:00:00+02:00',
                        '2026-07-19T00:00:00+02:00',
                        '2026-07-25T00:00:00+02:00',
                        '2026-07-31T00:00:00+02:00',
                        '2026-08-06T00:00:00+02:00',
                        '2026-08-12T00:00:00+02:00',
                        '2026-08-18T00:00:00+02:00',
                        '2026-08-24T00:00:00+02:00',
                        '2026-08-30T00:00:00+02:00',
                        '2026-09-05T00:00:00+02:00',
                        '2026-09-11T00:00:00+02:00',
                        '2026-09-17T00:00:00+02:00',
                        '2026-09-23T00:00:00+02:00',
                      ],
                    },
                  ],
                };

                // TODO: test 1 crop overlap year
                const MOCK_AGENDA2: AgendaViewDto = {
                  id: '01a2398f-fadd-7d1e-a8e8-0d1522612f6f',
                  created: '2026-12-03T01:41:06.909614+00:00',
                  name: 'Agenda TEST Fall Csa',
                  municipalityName: 'Barcelona',
                  seedingSeason: 'fall',
                  clima: 'Csa',
                  crops: [
                    {
                      species: 'Daucus Carota',
                      id: '01a2380d-a17c-7bb5-847d-4c7b91a65e0c',
                      name: 'Zanahoria Forrajera Morada',
                      clima: 'Csa',
                      seedingSeason: 'fall',
                      seedingInit: 'oct',
                      seedingEnd: 'nov',
                      hasSeedBed: false,
                      hasThinning: true,
                      harvestSeason: 'winter',
                      harvestInit: 'feb',
                      harvestEnd: 'mar',
                      daysToHarvest: '150',
                      wateringDays: [
                        '2026-10-01T00:00:00+02:00',
                        '2026-10-03T00:00:00+02:00',
                        '2026-10-05T00:00:00+02:00',
                        '2026-10-07T00:00:00+02:00',
                        '2026-10-09T00:00:00+02:00',
                        '2026-10-11T00:00:00+02:00',
                        '2026-10-13T00:00:00+02:00',
                        '2026-10-15T00:00:00+02:00',
                        '2026-10-17T00:00:00+02:00',
                        '2026-10-19T00:00:00+02:00',
                        '2026-10-21T00:00:00+02:00',
                        '2026-10-23T00:00:00+02:00',
                        '2026-10-25T00:00:00+02:00',
                        '2026-10-27T00:00:00+01:00',
                        '2026-10-29T00:00:00+01:00',
                        '2026-10-31T00:00:00+01:00',
                        '2026-11-02T00:00:00+01:00',
                        '2026-11-04T00:00:00+01:00',
                        '2026-11-06T00:00:00+01:00',
                        '2026-11-08T00:00:00+01:00',
                        '2026-11-10T00:00:00+01:00',
                        '2026-11-12T00:00:00+01:00',
                        '2026-11-14T00:00:00+01:00',
                        '2026-11-16T00:00:00+01:00',
                        '2026-11-18T00:00:00+01:00',
                        '2026-11-20T00:00:00+01:00',
                        '2026-11-22T00:00:00+01:00',
                        '2026-11-24T00:00:00+01:00',
                        '2026-11-26T00:00:00+01:00',
                        '2026-11-28T00:00:00+01:00',
                        '2026-11-30T00:00:00+01:00',
                        '2026-12-02T00:00:00+01:00',
                        '2026-12-04T00:00:00+01:00',
                        '2026-12-06T00:00:00+01:00',
                        '2026-12-08T00:00:00+01:00',
                        '2026-12-10T00:00:00+01:00',
                        '2026-12-12T00:00:00+01:00',
                        '2026-12-14T00:00:00+01:00',
                        '2026-12-16T00:00:00+01:00',
                        '2026-12-18T00:00:00+01:00',
                        '2026-12-20T00:00:00+01:00',
                        '2026-12-22T00:00:00+01:00',
                        '2026-12-24T00:00:00+01:00',
                        '2026-12-26T00:00:00+01:00',
                        '2026-12-28T00:00:00+01:00',
                        '2026-12-30T00:00:00+01:00',
                        '2027-01-01T00:00:00+01:00',
                        '2027-01-03T00:00:00+01:00',
                        '2027-01-05T00:00:00+01:00',
                        '2027-01-07T00:00:00+01:00',
                        '2027-01-09T00:00:00+01:00',
                        '2027-01-11T00:00:00+01:00',
                        '2027-01-13T00:00:00+01:00',
                        '2027-01-15T00:00:00+01:00',
                        '2027-01-17T00:00:00+01:00',
                        '2027-01-19T00:00:00+01:00',
                        '2027-01-21T00:00:00+01:00',
                        '2027-01-23T00:00:00+01:00',
                        '2027-01-25T00:00:00+01:00',
                        '2027-01-27T00:00:00+01:00',
                        '2027-01-29T00:00:00+01:00',
                        '2027-01-31T00:00:00+01:00',
                        '2027-02-02T00:00:00+01:00',
                        '2027-02-04T00:00:00+01:00',
                        '2027-02-06T00:00:00+01:00',
                        '2027-02-08T00:00:00+01:00',
                        '2027-02-10T00:00:00+01:00',
                        '2027-02-12T00:00:00+01:00',
                        '2027-02-14T00:00:00+01:00',
                        '2027-02-16T00:00:00+01:00',
                        '2027-02-18T00:00:00+01:00',
                        '2027-02-20T00:00:00+01:00',
                        '2027-02-22T00:00:00+01:00',
                        '2027-02-24T00:00:00+01:00',
                        '2027-02-26T00:00:00+01:00',
                        '2027-02-28T00:00:00+01:00',
                        '2027-03-02T00:00:00+01:00',
                        '2027-03-04T00:00:00+01:00',
                        '2027-03-06T00:00:00+01:00',
                        '2027-03-08T00:00:00+01:00',
                        '2027-03-10T00:00:00+01:00',
                        '2027-03-12T00:00:00+01:00',
                        '2027-03-14T00:00:00+01:00',
                        '2027-03-16T00:00:00+01:00',
                        '2027-03-18T00:00:00+01:00',
                        '2027-03-20T00:00:00+01:00',
                        '2027-03-22T00:00:00+01:00',
                        '2027-03-24T00:00:00+01:00',
                        '2027-03-26T00:00:00+01:00',
                        '2027-03-28T00:00:00+01:00',
                      ],
                    },
                  ],
                };

                // this.agenda.set(MOCK_AGENDA2); // FIXME: remove MOCK
                this.agenda.set({
                  id: dto.id,
                  created: new Date(dto.created).toISOString(), // ~today
                  name: dto.name,
                  municipalityName: dto.municipalityName,
                  seedingSeason: this._capitalize(dto.seedingSeason),
                  clima: dto.clima,
                  crops: dto.crops,
                });
              }),
            )
            .subscribe(); // 1-time susbs
        }),
      )
      .subscribe();
  }

  // sets 'currentWeekMonday'
  private _setWeekMonday(): void {
    const today: Date = structuredClone(this.today); // e.g. today Wed 28, or Sun 8
    const dayIdx: number = today.getUTCDay(); // e.g. Wed is index 3 of 7, Sun is 0 <- [Sun..Sat]
    const dayIdxAdjustment: number = dayIdx === 0 ? -6 : 1;
    const dayOfMonthAsTime: number = today.getUTCDate() - dayIdx + dayIdxAdjustment;
    // e.g.

    // Wed 28 - 3 + (day === 0 ? -6 : 1)
    // Sat 25     + (  3 === 0 ? -6 : 1)
    // Sat 25     + 1
    // Mon 26

    // Sun 8  - 0 + (day === 0 ? -6 : 1)
    // Sun 8      + (  0 === 0 ? -6 : 1)
    // Sat 8      - 6
    // Mon 2

    today.setUTCDate(dayOfMonthAsTime); // mutate clone to update only its month day
    today.setUTCHours(0, 0, 0, 0); // mutate clone to flat UTC Time to 0 so it neglects hour:min:sec comparisons
    this.currentWeekMonday.set(today);
  }

  // days in Agenda View grid must render after 'currentWeekMonday'
  private _renderWeekGrid() {
    const daysAfterWeekMonday: Date[] = [];

    for (let i = 0; i < 7; i++) {
      daysAfterWeekMonday.push(this._daysAfterMonday(i));
    }

    this.currentWeekGrid.set(daysAfterWeekMonday);
  }

  // planning is future -> +int
  private _daysAfterMonday(days: number): Date {
    if (days < 0) throw new Error('ERROR: Added days must be positive or 0.');
    const afterMonday = structuredClone(this.currentWeekMonday()!);
    afterMonday.setUTCDate(afterMonday.getUTCDate() + days);
    return afterMonday;
  }

  // nav to other week grids
  protected resetWeekMonday(slide: 'prev' | 'next') {
    // setTimeout(() => {
    const monday = structuredClone(this.currentWeekMonday()!);
    monday.setUTCDate(monday.getUTCDate() + (slide === 'prev' ? -7 : 7));
    this.currentWeekMonday.set(monday);
    this._renderWeekGrid();
    // }, 250);
  }

  // protected getCurrentWeekTasks(day: Date): GardenTaskRender[] {
  protected getCurrentWeekTasks(day: Date): any {
    // CropDo from API already share same Clima
    const _tasks: Omit<GardenTask, 'order'>[] = [];

    this.agenda()!.crops.forEach((crop) => {
      const _seedingInit: number = MONTHS.get(crop.seedingInit) ?? -1;
      const _seedingEnd: number = MONTHS.get(crop.seedingEnd) ?? -1;
      const seedingInit = new Date(this.today.getUTCFullYear(), _seedingInit, 1);
      const seedingEnd = new Date(this.today.getUTCFullYear(), _seedingEnd, 28);
      const harvestInit = new Date(this.today.getUTCFullYear(), _seedingInit - 1, 1);
      const harvestEnd = new Date(this.today.getUTCFullYear(), _seedingEnd - 1, 28);
      harvestInit.setUTCDate(harvestInit.getUTCDate() + Number.parseInt(crop.daysToHarvest)); // mutate
      harvestEnd.setUTCDate(harvestEnd.getUTCDate() + Number.parseInt(crop.daysToHarvest)); // mutate

      if (_seedingInit * _seedingEnd < 0) throw new RangeError('Seeding out of range.');

      // seeding -> seedbed, thinning
      if (crop.hasSeedBed)
        _tasks.push({
          action: 'seedbed',
          dateInit: seedingInit,
          dateEnd: seedingEnd,
          crops: [crop],
        });

      if (crop.hasThinning)
        _tasks.push({
          action: 'thinning',
          dateInit: seedingInit,
          dateEnd: seedingEnd,
          crops: [crop],
        });

      if (lateOrSameDateTime(day, seedingInit) && earlyOrSameDateTime(day, seedingEnd))
        _tasks.push({
          action: 'seeding',
          dateInit: seedingInit,
          dateEnd: seedingEnd,
          crops: [crop],
        });

      // harvest
      if (lateOrSameDateTime(day, harvestInit) && earlyOrSameDateTime(day, harvestEnd)) {
        console.warn('harvest');
        _tasks.push({
          action: 'harvest',
          dateInit: harvestInit,
          dateEnd: harvestEnd,
          crops: [crop],
        });
      }

      // wateringDays
      if (crop.wateringDays.length > 0) {
        _tasks.push({
          action: 'irrigation',
          dateInit: seedingInit,
          dateEnd: harvestEnd,
          crops: [crop],
        });
      }
    });

    const renderableTasks: GardenTaskRender[] = [];

    const seedings: CropWildcard = {
      order: 0,
      action: 'seeding',
      crops: new Set(),
    };
    const seedbeds: CropWildcard = {
      order: 1,
      action: 'seedbed',
      crops: new Set(),
    };
    const thinnings: CropWildcard = {
      order: 2,
      action: 'thinning',
      crops: new Set(),
    };
    const harvests: CropWildcard = {
      order: 3,
      action: 'harvest',
      crops: new Set(),
    };
    const irrigations: CropWildcard = {
      order: 4,
      action: 'irrigation',
      crops: new Set(),
    };

    // 'dateInit' & 'dateEnd' limit the scope for rendering certain action for all crops of the agenda
    _tasks
      .filter(
        (task) => lateOrSameDateTime(day, task.dateInit) && earlyOrSameDateTime(day, task.dateEnd),
      )
      .forEach((task) => {
        const taskedCrops: CropDataSrc[] = task.crops.map((crop) => ({
          id: crop.id,
          name: crop.name,
        }));

        if (task.action === 'seeding') seedings.crops.add(...taskedCrops);
        else if (task.action === 'seedbed') seedbeds.crops.add(...taskedCrops);
        else if (task.action === 'thinning') thinnings.crops.add(...taskedCrops);
        else if (task.action === 'harvest') harvests.crops.add(...taskedCrops);
        else if (task.action === 'irrigation') {
          const wateringDays: number[] = task.crops
            .map((crop) => crop.wateringDays.map((d) => new Date(d).getTime()))
            .flat(1);

          // if day matches a watering day, add affected crop to irrigate
          const wateredCrops: Array<CropDataSrc | null> = task.crops
            .map((crop) =>
              wateringDays.includes(day.getTime())
                ? { id: crop.id, name: crop.name }
                : ({} as CropDataSrc),
            )
            .flat(1);

          irrigations.crops.add(...wateredCrops);
        }
      });

    // FIXME: API devuelve watering days bien. Pero al inpas de la "current week", la UI deja de pintar riego

    // mutate
    seedings.crops = Array.from(seedings.crops);
    seedbeds.crops = Array.from(seedbeds.crops);
    thinnings.crops = Array.from(thinnings.crops);
    harvests.crops = Array.from(harvests.crops);
    irrigations.crops = Array.from(irrigations.crops);

    renderableTasks.push(seedings);
    renderableTasks.push(seedbeds);
    renderableTasks.push(thinnings);
    renderableTasks.push(harvests);
    renderableTasks.push(irrigations);

    return renderableTasks.filter((task) => task.crops.length > 0);
  }

  // UI utils

  protected areCropsEmpty(crops: CropDataSrc[]): boolean {
    return crops.every((crop) => Object.keys(crop).length === 0);
  }

  protected isCropEmpty(crop: CropDataSrc): boolean {
    return Object.keys(crop).length === 0;
  }

  protected isCurrentWeek(): boolean {
    const currentWeekSunday: Date = structuredClone(this.currentWeekMonday()!);
    const dayOfMonthAsTime: number = currentWeekSunday.getDate() + 6;
    currentWeekSunday.setUTCDate(dayOfMonthAsTime); // mutate clone to update only its month day
    return this.today >= this.currentWeekMonday()! && this.today <= currentWeekSunday;
  }

  protected getIcon(action: GardenAction): GardenIcon {
    return this.icons[action];
  }

  protected getColor(action: GardenAction): string {
    return this.colors[action];
  }

  protected back() {
    setTimeout(() => this._router.navigate(['agendas']), 250);
  }

  protected backToCurrentWeek() {
    setTimeout(() => {
      this._setWeekMonday();
      this._renderWeekGrid();
    }, 250);
  }

  // AUX
  private _capitalize(text: string): string {
    return text[0].toUpperCase() + text.slice(1, text.length).toLowerCase();
  }
}
