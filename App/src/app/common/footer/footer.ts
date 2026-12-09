import { Component } from '@angular/core';
import { NavLink } from '../../shared/components/nav-link';

@Component({
  imports: [NavLink],
  selector: 'app-footer',
  template: `
    <footer
      class="bg-mist-950/50 border border-mist-900/75 text-[min(10dvw,12px)] 2xl:text-[min(10dvw,1rem)]"
    >
      <nav class="pt-3 flex flex-wrap md:gap-2 md:justify-center items-center">
        <app-nav-link label="Política de Protección de Datos" route="rgpd" [css]="btnGray" />
        <app-nav-link label="Política de Cookies" route="cookies" [css]="btnGray" />
        <app-nav-link label="Propiedad Intelectual" route="copyright" [css]="btnGray" />
      </nav>

      <small class="py-2 block text-center text-mauve-400">
        Copyright (c) {{ year }} Kübello
      </small>
    </footer>
  `,
})
export class Footer {
  protected readonly btnGray: string =
    'block ' + NavLink.style('gray', 'transparent', 'normal', ['raise']); // DUMMY

  protected readonly year: string = new Date().getFullYear().toString();
}
