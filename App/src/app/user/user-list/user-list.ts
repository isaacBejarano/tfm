import { ScrollingModule } from '@angular/cdk/scrolling';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';

import { ResponsiveService } from '@shared/services/responsive.service';
import { cdkAutoHeight } from '@shared/utils/cdk-virtualscroll.util';
import { checkGuidv7 } from '@shared/utils/params.util';
import { UserDto } from '@user/user-dto.type';
import { UserService } from '@user/user.service';

@Component({
  selector: 'app-user-list',
  templateUrl: './user-list.html',
  imports: [ScrollingModule],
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
export class UserList implements OnInit {
  // DI
  private readonly _router = inject(Router);
  private readonly _userSrv = inject(UserService);
  private readonly _responsiveSrv = inject(ResponsiveService);

  // CTRL
  ////

  protected readonly cdkAutoHeight = cdkAutoHeight;
  protected readonly users = signal<UserDto[]>([]);
  protected readonly cdkHeightResponsive = signal<number>(0);
  private readonly _breakpoint = this._responsiveSrv.breakpoint;

  ngOnInit(): void {
    // mobile first
    if (this._responsiveSrv.expect(this._breakpoint.sx).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(550);
    else if (this._responsiveSrv.expect(this._breakpoint.md).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(735);
    else if (this._responsiveSrv.expect(this._breakpoint.big).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(660);
    else if (this._responsiveSrv.expect(this._breakpoint.k2).equalOrGreaterThanVieport())
      this.cdkHeightResponsive.set(810);

    this._loadUserList();
  }

  protected profile(id: string) {
    checkGuidv7(id);
    setTimeout(() => this._router.navigate(['users', id]), 250);
  }

  // AUX

  private _loadUserList() {
    this._userSrv
      .profileList()
      .pipe(tap((items) => this.users.set(items)))
      .subscribe(); // 1-time subs
  }
}
