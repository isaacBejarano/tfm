import { ScrollingModule } from '@angular/cdk/scrolling';
import { Component, input, output, signal } from '@angular/core';
import { FieldTree, form } from '@angular/forms/signals';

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
        class="mt-1.5 h-[250px]"
        [itemSize]="25"
        [minBufferPx]="10"
        [maxBufferPx]="12"
      >
        <ol [class]="cssOptions()">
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
  // I/O
  readonly cssSelector = input.required<string>();
  readonly cssOptions = input.required<string>();
  readonly field = input.required<FieldTree<string | number, string>>();
  readonly datasrc = input.required<{ name: string; id: string }[]>();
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

  protected setOption(v: string) {
    this.formSelector.id().value.set(v);
    this.toggleSelector();
    const slectedName =
      this.datasrc().find((m) => m.id === this.formSelector.id().value())?.name ?? '';
    this.slectedName.set(slectedName);
    this.$selectionId.emit(this.formSelector.id().value());
  }
}
