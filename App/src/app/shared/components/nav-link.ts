import { Component, input, output } from '@angular/core';
import { RouterLinkWithHref } from '@angular/router';
import { Btn } from './btn';

type BtnOrLinkColor = 'gray' | 'rose' | 'blue' | 'green' | 'red';
type BtnOrLinkLook = 'pill' | 'outline' | 'transparent';
type BtnOrLinkShape = 'big' | 'circle' | 'normal' | 'slim';
type BtnOrLinkFX = 'raise' | 'fade' | '3d-rose' | '3d-blue' | '3d-gray' | '3d-green' | '3d-red';

@Component({
  selector: 'app-nav-link',
  imports: [RouterLinkWithHref],
  template: `
    <a
      href="javascript:void(0)"
      [routerLink]="route()"
      [aria-label]="ariaLabel()"
      [class]="css()"
      (click)="onClick($event)"
    >
      <span>
        {{ label() }}
      </span>
      <ng-content></ng-content>
    </a>
  `,
})
export class NavLink {
  // I/O
  protected readonly $click = output<void>();
  readonly type = input<'button' | 'submit'>('button');
  readonly ariaLabel = input<string>(); // for links without text (e.g. with icons only)
  readonly label = input<string>();
  readonly route = input<string>();
  readonly css = input<string>();

  // DUMMY
  ////

  protected onClick(e: Event) {
    e.stopPropagation();
    this.$click.emit();
  }

  static readonly borderColors = {
    gray: 'border-mauve-500/50',
    rose: 'border-rose-500/50',
    blue: 'border-blue-500/50',
    red: 'border-red-500/50',
    green: 'border-green-500/50',
  };

  static style(
    color: BtnOrLinkColor,
    look: BtnOrLinkLook = 'outline',
    shape: BtnOrLinkShape = 'normal',
    effects: BtnOrLinkFX[] = ['raise'],
    responsive?: {
      md?: {
        shape: BtnOrLinkShape;
        look: BtnOrLinkLook;
      };
    },
  ): string {
    const colors = {
      gray: `${Btn.borderColors['gray']} hover:border-mauve-500 hover:shadow-mauve-500 hover:shadow-sm active:text-white text-mist-300 hover:text-mist-200`,
      rose: `${Btn.borderColors['rose']} border-rose-500/50 hover:border-rose-500 hover:shadow-rose-500 hover:shadow-sm active:text-rose-500`,
      blue: `${Btn.borderColors['blue']} border-blue-500/50 hover:border-blue-500 hover:shadow-blue-500 hover:shadow-sm active:text-blue-500`,
      green: `${Btn.borderColors['green']} hover:border-green-500 hover:shadow-green-500 hover:shadow-sm active:text-green-500`,
      red: `${Btn.borderColors['red']} hover:border-red-500 hover:shadow-red-500 hover:shadow-sm active:text-red-500`,
    };

    const looks = {
      pill: 'border rounded-full',
      outline: 'border rounded-xl',
      transparent: 'border-none rounded-xl',
      // ...
    };
    const looksMd = {
      pill: 'md:border md:rounded-full',
      outline: 'md:border md:rounded-xl',
      transparent: 'md:border-none md:rounded-full',
      // ...
    };

    const shapes = {
      big: 'px-5 py-4',
      circle: 'p-3',
      normal: 'px-3 py-2',
      slim: 'px-2 py-1',
      // ...
    };
    const shapesMd = {
      big: 'md:px-5 md:py-4',
      circle: 'md:p-3',
      normal: 'md:px-3 md:py-2',
      slim: 'md:px-2 md:py-1',
      // ...
    };

    const effectAssoc = [
      ['raise', 'transition-all duration-250 hover:-translate-y-0.5'], // hover
      ['fade', 'transition-all duration-250 animate-[fade-in_1.5s_ease-in_1s_normal_backwards]'],
      [
        '3d-rose',
        'shadow-sm inset-shadow-[0_1px_0_#ffffff46,0_-2px_0_rgb(0_0_0_/_50%),0_8px_20px_-6px_#851631]',
      ],
      [
        '3d-blue',
        'shadow-sm inset-shadow-[0_1px_0_#ffffff46,0_-2px_0_rgb(0_0_0_/_50%),0_8px_20px_-6px_#1b4688]',
      ],
      [
        '3d-gray',
        'shadow-sm inset-shadow-[0_1px_0_#ffffff46,0_-2px_0_rgb(0_0_0_/_50%),0_8px_20px_-6px_#79697b]',
      ],
      [
        '3d-green',
        'shadow-sm inset-shadow-[0_1px_0_#ffffff46,0_-2px_0_rgb(0_0_0_/_50%),0_8px_20px_-6px_#00c951]',
      ],
      [
        '3d-red',
        'shadow-sm inset-shadow-[0_1px_0_#ffffff46,0_-2px_0_rgb(0_0_0_/_50%),0_8px_20px_-6px_#fb2c36]',
      ],
      // none...
    ];

    const fxToString: string = effects
      .map((fx) => effectAssoc.find((assoc) => assoc[0] === fx))
      .map((assoc) => (assoc ? assoc[1] : ''))
      .join(' ');

    const responsiveMd = responsive?.md
      ? `${shapesMd[responsive.md.shape]} ${looksMd[responsive.md.look]}`
      : '';

    return `cursor-pointer ${colors[color]} ${looks[look]} ${shapes[shape]} ${fxToString} ${responsiveMd}`;
  }
}
