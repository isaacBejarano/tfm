import { Component, inject, input, Signal } from '@angular/core';

import { Router } from '@angular/router';
import { AppPathFragments } from '@app/app.routes';
import { AuthFormType } from '@app/auth/auth-form/auth-form.type';
import { Btn } from '@app/shared/components/btn';
import { NavLink } from '@shared/components/nav-link';
import { Store, StoreService } from '@shared/services/store.service';

@Component({
  imports: [NavLink, Btn],
  selector: 'app-header',
  templateUrl: './header.html',
})
export class Header {
  // I/O
  readonly legend = input.required<string>();

  // DI
  private readonly _storeSrv = inject(StoreService);
  private readonly _router = inject(Router);

  // CTRL
  ////

  protected readonly btnRose: string = NavLink.style(
    'rose',
    'pill',
    'big',
    ['raise', 'fade', '3d-rose'],
    {
      md: {
        shape: 'normal',
        look: 'outline',
      },
    },
  );
  protected readonly btnBlue: string = NavLink.style(
    'blue',
    'pill',
    'big',
    ['raise', 'fade', '3d-blue'],
    {
      md: {
        shape: 'normal',
        look: 'outline',
      },
    },
  );
  protected readonly btnGreen: string = NavLink.style(
    'green',
    'pill',
    'big',
    ['raise', 'fade', '3d-green'],
    {
      md: {
        shape: 'normal',
        look: 'outline',
      },
    },
  );

  readonly store: Signal<Store> = this._storeSrv.state;

  toggleAuthForms(state: AuthFormType) {
    this._storeSrv.setState('formAuth', state);
  }

  logout() {
    this._storeSrv.resetAll();
    setTimeout(() => this._router.navigate(['']), 250);
  }

  routeTo(path: AppPathFragments, id?: string): string {
    return id ? `${path}/${id}` : path;
  }

  clearHome() {
    this._storeSrv.setState('formAuth', '');
    setTimeout(() => this._router.navigate(['']), 250);
  }
}
