import { CommonModule } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { filter, map, tap } from 'rxjs';

import { AgendaViewDto, CropDto } from '@agenda/agenda-dto.type';
import { GardenAction, GardenIcon } from '@agenda/agenda-model.type';
import { AgendaService } from '@agenda/agenda.service';
import { Btn } from '@app/shared/components/btn';
import { MONTHS } from '@shared/constants/months';
import { LanguageService } from '@shared/services/lang.service';
import { earlyOrSameDate, lateOrSameDate, sameDate } from '@shared/utils/date.util';
import { checkGuidv7 } from '@shared/utils/params.util';
import { Season } from './agenda.enum';

type GardenTask = {
  order: number;
  action: GardenAction;
  dateInit: Date;
  dateEnd: Date;
  crops: CropDto[];
};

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

  protected readonly sameDate = sameDate; // Utils
  protected readonly today = new Date();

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
    seeding: 'text-lime-300',
    irrigation: 'text-sky-300',
    harvest: 'text-amber-300',
    seedbed: 'text-orange-300',
    thinning: 'text-green-300',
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
          // flat today's UTC Time before Agenda & currentWeekMonday & _renderWeekGrid setting!
          this.today.setHours(0, 0, 0, 0); // mutate to flat UTC Time to 0 so it neglects hour:min:sec comparisons
          this._setWeekMonday();
          this._renderWeekGrid();

          checkGuidv7(agendaId);
          this._agendaSrv
            .agenda(agendaId)
            .pipe(
              tap((dto) => {
                const MOCK_AGENDA1: AgendaViewDto = {
                  id: '01a22f01-2799-7571-9115-9385240e4cfb',
                  created: '2026-12-01T00:28:54.553436+00:00',
                  name: 'AGENDA 2030',
                  municipalityName: 'Abadía',
                  waterBalanceIdx: 22.64,
                  seedingSeason: this._capitalize('fall'),
                  clima: 'Csa',
                  crops: [
                    {
                      species: 'Daucus Carota',
                      name: 'Zanahoria Forrajera Morada',
                      clima: 'Csa',
                      seedingSeason: 'fall',
                      seedingInit: 'oct',
                      seedingEnd: 'nov',
                      hasSeedBed: true,
                      hasThinning: true,
                      harvestSeason: 'winter',
                      harvestInit: 'feb',
                      harvestEnd: 'mar',
                      daysToHarvest: '150',
                      waterDeficit: '2',
                    },
                    {
                      species: 'Solanum lycopersicum',
                      name: 'Tomate Green Zebra',
                      clima: 'Csa',
                      seedingSeason: 'fall',
                      seedingInit: 'nov',
                      seedingEnd: 'dec',
                      hasSeedBed: true,
                      hasThinning: true,
                      harvestSeason: 'winter',
                      harvestInit: 'jan',
                      harvestEnd: 'feb',
                      daysToHarvest: '90',
                      waterDeficit: '5',
                    },
                  ],
                };

                this.agenda.set(MOCK_AGENDA1);

                // TODO: this.agenda.set({
                //   id: dto.id,
                //   created: new Date(dto.created).toISOString(), // ~today
                //   name: dto.name,
                //   municipalityName: dto.municipalityName,
                //   seedingSeason: this._capitalize(dto.seedingSeason),
                //   clima: dto.clima,
                //   crops: dto.crops,
                // });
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
    const dayIdx: number = today.getDay(); // e.g. Wed is index 3 of 7, Sun is 0 <- [Sun..Sat]
    const dayIdxAdjustment: number = dayIdx === 0 ? -6 : 1;
    const dayOfMonthAsTime: number = today.getDate() - dayIdx + dayIdxAdjustment;
    // e.g.

    // Wed 28 - 3 + (day === 0 ? -6 : 1)
    // Sat 25     + (  3 === 0 ? -6 : 1)
    // Sat 25     + 1
    // Mon 26

    // Sun 8  - 0 + (day === 0 ? -6 : 1)
    // Sun 8      + (  0 === 0 ? -6 : 1)
    // Sat 8      - 6
    // Mon 2

    today.setDate(dayOfMonthAsTime); // mutate clone to update only its month day
    today.setHours(0, 0, 0, 0); // mutate clone to flat UTC Time to 0 so it neglects hour:min:sec comparisons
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
    afterMonday.setDate(afterMonday.getDate() + days);
    return afterMonday;
  }

  // nav to other week grids
  protected resetWeekMonday(slide: 'prev' | 'next') {
    // setTimeout(() => {
    const monday = structuredClone(this.currentWeekMonday()!);
    monday.setDate(monday.getDate() + (slide === 'prev' ? -7 : 7));
    this.currentWeekMonday.set(monday);
    this._renderWeekGrid();
    // }, 100);
  }

  protected getCurrentWeekTasks(day: Date): Omit<GardenTask, 'dateInit' | 'dateEnd'>[] {
    const _day = new Date(day); // clone!

    // e.g. crops
    // "01a224e8-dd78-7ed1-9656-e79106a67b8d"	"1,05"	"Csa"	"Capsicum annuum"	      "winter"	"jan"	"mar"	true	false	"spring"	"may"	"jun"	"150"	"4"	"2026-11-29 01:26:10.552432+00"
    // "01a224e8-dd78-7fd0-9cda-76b79d8a8324"	"1,15"	"Csa"	"Solanum lycopersicum"	"winter"	"feb"	"may"	true	false	"summer"	"jun"	"sep"	"150"	"6"	"2026-11-29 01:26:10.552448+00"

    // all crops share same Actions, Clima... except seeding, harvest, watering!
    const tasks: Omit<GardenTask, 'order'>[] = [];
    this.agenda()!.crops.forEach((crop, i) => {
      const currentMonthIdx: number = this.today.getMonth();
      const _seedingInit: number = MONTHS.get(crop.seedingInit) ?? -1;
      const _seedingEnd: number = MONTHS.get(crop.seedingEnd) ?? -1;
      const seedingInit = structuredClone(new Date(this.today.getFullYear(), _seedingInit, 1));
      const seedingEnd = structuredClone(new Date(this.today.getFullYear(), _seedingEnd, 28));
      const harvestInit = structuredClone(new Date(this.today.getFullYear(), _seedingInit, 1));
      const harvestEnd = structuredClone(new Date(this.today.getFullYear(), _seedingEnd, 28));
      harvestInit.setDate(harvestInit.getDate() + Number.parseInt(crop.daysToHarvest)); // mutate
      harvestEnd.setDate(harvestEnd.getDate() + Number.parseInt(crop.daysToHarvest)); // mutate

      if (_seedingInit * _seedingEnd < 0) throw new RangeError('Seeding out of range.');

      // seeding -> seedbed, thinning
      if (crop.hasSeedBed)
        tasks.push({
          action: 'seedbed',
          dateInit: seedingInit,
          dateEnd: seedingEnd,
          crops: [crop],
        });
      if (crop.hasThinning)
        tasks.push({
          action: 'thinning',
          dateInit: seedingInit,
          dateEnd: seedingEnd,
          crops: [crop],
        });
      if (lateOrSameDate(day, seedingInit) && earlyOrSameDate(day, seedingEnd))
        tasks.push({
          action: 'seeding',
          dateInit: seedingInit,
          dateEnd: seedingEnd,
          crops: [crop],
        });

      // harvest
      if (lateOrSameDate(day, harvestInit) && earlyOrSameDate(day, harvestEnd)) {
        tasks.push({
          action: 'harvest',
          dateInit: harvestInit,
          dateEnd: harvestEnd,
          crops: [crop],
        });
      }
      // TODO: irrigations
    });

    const renderableTasks: Omit<GardenTask, 'dateInit' | 'dateEnd'>[] = tasks
      .filter((task) => lateOrSameDate(day, task.dateInit) && earlyOrSameDate(day, task.dateEnd))
      .map((task, i) => ({
        order: i,
        action: task.action,
        crops: task.crops,
      }));

    console.table(renderableTasks);
    return renderableTasks;

    // // action: seeding
    // seedingSeason: string; // RED
    // seedingInit: string;
    // seedingEnd: string;
    // hasSeedBed: boolean; // badge
    // hasThinning: boolean; // badge
    // // action: harvest
    // harvestSeason: string; // GREEN
    // harvestInit: string;
    // harvestEnd: string;
    // daysToHarvest: string;
    // // action: irrigation
    // irrigation: string; // BLUE
  }

  // UI utils

  protected isCurrentWeek(): boolean {
    const currentWeekSunday: Date = structuredClone(this.currentWeekMonday()!);
    const dayOfMonthAsTime: number = currentWeekSunday.getDate() + 6;
    currentWeekSunday.setDate(dayOfMonthAsTime); // mutate clone to update only its month day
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
