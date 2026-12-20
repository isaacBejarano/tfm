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
  protected readonly currentWeekMonday = signal<Date>(new Date());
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
  protected readonly btnCurrentWeek: string = Btn.style(
    'green',
    'pill',
    'normal',
    ['raise', '3d-green'],
    {
      md: {
        look: 'outline',
        shape: 'slim',
      },
    },
  );
  protected readonly btnBack: string = Btn.style('green', 'pill', 'equal', ['raise'], {
    md: {
      look: 'transparent',
      shape: 'equal',
    },
  });
  protected readonly btnWeekNav: string = Btn.style(
    'gray',
    'pill',
    'normal',
    ['raise', '3d-gray'],
    {
      md: {
        look: 'outline',
        shape: 'slim',
      },
    },
  );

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
          this.today.setHours(1, 0, 0, 0); // mutate to flat UTC Time to 1AM to neglect hour:min:sec:ms comparisons
          this.backToCurrentWeek();

          checkGuidv7(agendaId);
          this._agendaSrv
            .agenda(agendaId)
            .pipe(
              tap((dto) => {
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

  protected backToCurrentWeek() {
    setTimeout(() => {
      this._setWeekMonday();
      this._renderWeekGrid();
    }, 250);
  }

  // sets Current Week Monday
  private _setWeekMonday(): void {
    const clonedMonday = new Date(this.today); // e.g. today Wed 28, or Sun 8
    // clonedMonday.setHours(1); // mutate <- avoid today's 00:00 as yesterday!
    const dayIdx: number = clonedMonday.getUTCDay(); // e.g. Wed is index 3 of 7, Sun is 0 <- [Sun..Sat] is [0..6]
    const dayIdxAdjustment: number = dayIdx === 0 ? -6 : 1;
    const dayOfMonthAsTime: number = clonedMonday.getUTCDate() - dayIdx + dayIdxAdjustment;
    // e.g.

    // Wed 28 - 3 + (day === 0 ? -6 : 1)
    // Sat 25     + (  3 === 0 ? -6 : 1)
    // Sat 25     + 1
    // Mon 26

    // Sun 8  - 0 + (day === 0 ? -6 : 1)
    // Sun 8      + (  0 === 0 ? -6 : 1)
    // Sat 8      - 6
    // Mon 2

    clonedMonday.setUTCDate(dayOfMonthAsTime); // mutate clone to update only its month day
    // clonedMonday.setHours(0); // mutate <- now that 'dayOfMonthAsTime' was calculated, set today as 00:00
    this.currentWeekMonday.set(clonedMonday);
  }

  // nav to other week grids
  protected resetWeekMonday(slide: 'prev' | 'next') {
    const clonedMonday = new Date(this.currentWeekMonday());
    const dayOfMonthAsTime: number = clonedMonday.getUTCDate() + (slide === 'prev' ? -7 : 7);
    clonedMonday.setUTCDate(dayOfMonthAsTime);
    this.currentWeekMonday.set(clonedMonday);
    this._renderWeekGrid();
  }

  // days in Agenda View to render after Current Week Monday
  private _renderWeekGrid() {
    const currentWeekDays: Date[] = [];

    for (let i = 0; i < 7; i++) {
      const afterMonday = new Date(this.currentWeekMonday());
      afterMonday.setUTCDate(afterMonday.getUTCDate() + i);
      currentWeekDays.push(afterMonday);
    }

    this.currentWeekGrid.set(currentWeekDays);
  }

  protected getCurrentWeekTasks(day: Date): any {
    // CropDo from API already share same Clima
    const _tasks: Array<
      Omit<GardenTask, 'order' | 'crops'> & {
        crops: [
          {
            id: string;
            name: string;
            wateringDays?: string[];
          },
        ];
      }
    > = [];

    this.agenda()!.crops.forEach((crop) => {
      const _seedingMonthInit: number = MONTHS.get(crop.seedingInit) ?? -1; // oct
      const _seedingMonthEnd: number = MONTHS.get(crop.seedingEnd) ?? -1; // nov
      if (_seedingMonthInit * _seedingMonthEnd < 0) throw new RangeError('Seeding out of range.');

      const _harvestMonthInit: number = MONTHS.get(crop.harvestInit) ?? -1;
      const _harvestMonthEnd: number = MONTHS.get(crop.harvestEnd) ?? -1;
      if (_harvestMonthInit * _harvestMonthEnd < 0) throw new RangeError('Seeding out of range.');

      // seeding range
      const seedingDateInit = new Date(this.today.getUTCFullYear(), _seedingMonthInit, 1); // 2026/10/01
      const seedingDateEnd = new Date(this.today.getUTCFullYear(), _seedingMonthEnd, 28); // 2026/11/28

      // harvest overlaped year?
      const clonedDasysToHarvestInit = new Date(seedingDateInit);
      const clonedDasysToHarvestEnd = new Date(seedingDateEnd);
      // mutate
      clonedDasysToHarvestInit.setUTCDate(
        clonedDasysToHarvestInit.getUTCDate() + Number.parseInt(crop.daysToHarvest),
      );
      clonedDasysToHarvestEnd.setUTCDate(
        clonedDasysToHarvestEnd.getUTCDate() + Number.parseInt(crop.daysToHarvest),
      );

      // harvest range
      const harvestDateInit = new Date(
        clonedDasysToHarvestInit.getUTCFullYear(),
        _harvestMonthInit,
        1,
      );
      const harvestDateEnd = new Date(
        clonedDasysToHarvestEnd.getUTCFullYear(),
        _harvestMonthEnd,
        28,
      );

      // mutate <- avoid that day's 00:00 as yesterday!
      seedingDateInit.setHours(1);
      seedingDateEnd.setHours(1);
      harvestDateInit.setHours(1);
      harvestDateEnd.setHours(1);

      // seedbed
      if (crop.hasSeedBed)
        _tasks.push({
          action: 'seedbed',
          dateInit: seedingDateInit,
          dateEnd: seedingDateEnd,
          crops: [{ id: crop.id, name: crop.name }],
        });

      // thinning
      if (crop.hasThinning)
        _tasks.push({
          action: 'thinning',
          dateInit: seedingDateInit,
          dateEnd: seedingDateEnd,
          crops: [{ id: crop.id, name: crop.name }],
        });

      // seeding
      if (lateOrSameDateTime(day, seedingDateInit) && earlyOrSameDateTime(day, seedingDateEnd))
        _tasks.push({
          action: 'seeding',
          dateInit: seedingDateInit,
          dateEnd: seedingDateEnd,
          crops: [{ id: crop.id, name: crop.name }],
        });

      // harvest
      if (lateOrSameDateTime(day, harvestDateInit) && earlyOrSameDateTime(day, harvestDateEnd))
        _tasks.push({
          action: 'harvest',
          dateInit: harvestDateInit,
          dateEnd: harvestDateEnd,
          crops: [{ id: crop.id, name: crop.name }],
        });

      // irrigation
      if (crop.wateringDays.length > 0)
        _tasks.push({
          action: 'irrigation',
          dateInit: seedingDateInit,
          dateEnd: harvestDateEnd,
          crops: [{ id: crop.id, name: crop.name, wateringDays: crop.wateringDays }],
        });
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
            .map((crop) => crop.wateringDays!.map((d) => new Date(d).getTime()))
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
    const currentWeekSunday = new Date(this.currentWeekMonday());
    const dayOfMonthAsTime: number = currentWeekSunday.getDate() + 6;
    currentWeekSunday.setUTCDate(dayOfMonthAsTime); // mutate clone to update only its month day
    return this.today >= this.currentWeekMonday() && this.today <= currentWeekSunday;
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

  private _capitalize(text: string): string {
    return text[0].toUpperCase() + text.slice(1, text.length).toLowerCase();
  }
}
