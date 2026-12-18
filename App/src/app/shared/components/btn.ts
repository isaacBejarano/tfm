import { Component, input } from '@angular/core';
import { RouterLinkWithHref } from '@angular/router';
import { NavLink } from './nav-link';

@Component({
  selector: 'app-btn',
  imports: [RouterLinkWithHref],
  template: `
    <button
      [type]="type()"
      [aria-label]="ariaLabel()"
      [disabled]="disabled()"
      [routerLink]="route()"
      [class]="css()"
      (click)="onClick($event)"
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
