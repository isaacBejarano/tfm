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
      [class]="css()"
      (click)="toggleSelector()"
    >
      <span class="block"> {{ form.selection().controlValue() }} </span>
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
        class="h-[125px]"
        [itemSize]="25"
        [minBufferPx]="25"
        [maxBufferPx]="30"
      >
        <ol class="border border-mauve-500/50">
          <li
            class="h-[25px] px-2 cursor-pointer rounded-sm hover:bg-stone-500/15 text-mauve-200 hover:text-amber-200/75 active:text-amber-200"
            *cdkVirtualFor="let option of datasrc()"
            (click)="setOption(option.name)"
          >
            {{ option.name }}
          </li>
        </ol>
      </cdk-virtual-scroll-viewport>
    }
  `,
})
export class OptionSelector {
  // I/O
  readonly css = input.required<string>();
  readonly field = input.required<FieldTree<string | number, string>>();
  readonly datasrc = input.required<{ name: string }[]>();
  readonly $selection = output<string>();

  // DUMMY FORM
  private readonly _selector = signal<{ selection: string }>({ selection: '' });
  protected readonly form = form(this._selector);

  // DUMMY
  ////

  protected dropdown = signal(false);

  protected toggleSelector() {
    this.dropdown.update((s) => !s);
  }

  protected setOption(v: string) {
    this.form['selection']().controlValue.set(v);
    this.toggleSelector();
    this.$selection.emit(this.form.selection().value());
  }
}
