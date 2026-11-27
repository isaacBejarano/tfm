import { ScrollingModule } from '@angular/cdk/scrolling';
import { Component, inject, input, output, signal } from '@angular/core';
import { FieldTree, form } from '@angular/forms/signals';
import { SnackbarService } from '@common/snackbar/snackbar.service';

@Component({
  selector: 'app-selector',
  imports: [ScrollingModule],
  template: `
    <!-- Virtual Scroll 5 items (won't work with native <select>) -->
    <!-- selector -->
    <div
      class="p-1 flex justify-between cursor-pointer rounded-sm hover:bg-stone-500/15 text-amber-200/75"
      [class]="cssSelector()"
      (click)="toggleSelector()"
    >
      <span class="block"> {{ slectedName() }} </span>
      <span
        class="block -rotate-90"
        [class]="{
          'rotate-90': dropdown(),
        }"
      >
        <svg class="size-5 fill-current" viewBox="0 0 100 100">
          <use xlink:href="svg/icon-sprite.xml#icon-arrow-back" />
        </svg>
      </span>
    </div>

    <!-- options -->
    @if (dropdown()) {
      <cdk-virtual-scroll-viewport
        class="mt-1.5 h-[275px]"
        [itemSize]="25"
        [minBufferPx]="10"
        [maxBufferPx]="15"
      >
        <ol [class]="cssOptions()">
          <!-- FIXME: add multioptin selector  where <li> is checkbox setMultiOption -->
          <li
            class="h-[25px] px-2 cursor-pointer rounded-sm hover:bg-stone-500/15 text-mauve-200 hover:text-amber-200/75 active:text-amber-200"
            *cdkVirtualFor="let option of datasrc()"
            (click)="setOption(option.id)"
          >
            {{ option.name }}
          </li>
        </ol>
      </cdk-virtual-scroll-viewport>
    }
  `,
  styles: `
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
export class OptionSelector {
  // DI
  private readonly _snackbarSrv = inject(SnackbarService);

  // I/O
  readonly cssSelector = input.required<string>();
  readonly cssOptions = input.required<string>();
  readonly field = input.required<FieldTree<string | number, string>>();
  readonly datasrc = input.required<{ name: string; id: string }[]>();
  readonly uncomputableIds = input<string[]>([]);
  readonly $selectionId = output<string>();

  // DUMMY FORM
  private readonly _selector = signal<{ id: string }>({ id: '' });
  protected readonly formSelector = form(this._selector);
  protected readonly slectedName = signal('');

  // DUMMY
  ////

  protected dropdown = signal(false);

  protected toggleSelector() {
    this.dropdown.update((s) => !s);
  }

  protected setOption(id: string) {
    const name = this.datasrc().find((m) => m.id === id)?.name ?? '';
    this.slectedName.set(name);

    if (this.uncomputableIds().includes(id)) {
      this._snackbarSrv
        .setIcon('icon-info')
        .setMsg(
          `Todavía no hay datos climáticos para '${this.slectedName()}'. Por favor, selecciona otro municipio colindante.`,
        )
        .notify()
        .during(4000);

      this.formSelector.id().controlValue.set('');
      this.$selectionId.emit(this.formSelector.id().value());
      return;
    }

    this.formSelector.id().controlValue.set(id);
    this.$selectionId.emit(this.formSelector.id().value());
    this.toggleSelector();
  }

  // TODO: setMultiOption()
}
