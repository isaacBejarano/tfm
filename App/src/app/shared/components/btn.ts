import { Component, input } from '@angular/core';
import { RouterLinkWithHref } from '@angular/router';
import { NavLink } from './nav-link';

@Component({
  selector: 'app-btn',
  imports: [RouterLinkWithHref],
  template: `
    <button
      [routerLink]="route()"
      [aria-label]="ariaLabel()"
      [class]="css()"
      (click)="onClick($event)"
      [type]="type()"
      [disabled]="disabled()"
    >
      <span>
        {{ label() }}
      </span>
      <ng-content></ng-content>
    </button>
  `,
})
export class Btn extends NavLink {
  readonly disabled = input<boolean>(false);
}
