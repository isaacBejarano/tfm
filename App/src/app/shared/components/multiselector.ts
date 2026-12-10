import { ScrollingModule } from '@angular/cdk/scrolling';
import { Component, input, output, signal } from '@angular/core';
import { FieldTree, form } from '@angular/forms/signals';
import { cdkAutoHeight } from '@shared/utils/cdk-virtualscroll.util';
import { checkGuidv7 } from '@shared/utils/params.util';

@Component({
  selector: 'app-multi-selector',
  imports: [ScrollingModule],
  template: `
    <!-- Virtual Scroll (won't work with native <select>) -->
    <!-- selector -->
    <button
      type="button"
      class="w-full p-1 flex justify-between cursor-pointer rounded-sm hover:bg-stone-500/15 text-amber-200/75"
      [class]="cssSelector()"
      (click)="toggleSelector()"
    >
      <span class="block"> {{ label() }}: {{ this.idsToArray().length }} </span>
      <span
        class="block -rotate-90"
        [class]="{
          'rotate-90': dropdown(),
        }"
      >
        <svg
          class="size-5 fill-current"
          viewBox="0 0 100 100"
          [aria-label]="iconDropdownArialabel()"
        >
          <use xlink:href="svg/icon-sprite.xml#icon-arrow-back" />
        </svg>
      </span>
    </button>

    <!-- options -->
    @if (dropdown()) {
      <cdk-virtual-scroll-viewport
        class="mt-1.5"
        [itemSize]="25"
        [minBufferPx]="10"
        [maxBufferPx]="15"
        [style.height.px]="cdkAutoHeight(datasrc(), 25, 275, 25)"
      >
        <ol class="bg-stone-900/50" [class]="cssOptions()">
          <li
            class="h-[25px] px-2 flex items-center cursor-pointer rounded-sm hover:bg-stone-500/15 text-mauve-200 hover:text-amber-200/75 active:text-amber-200"
            *cdkVirtualFor="let option of datasrc()"
            [attr.aria-label]="isSelectable(option.id)"
          >
            <button class="w-full flex gap-0.5" type="button" (click)="setOption(option.id)">
              <span class="block mr-1"> {{ option.name }} </span>
              <svg
                class="block size-5 fill-green-500"
                viewBox="0 0 100 100"
                [class.hidden]="!isSelected(option.id)"
                aria-label="Icono de visto verde"
              >
                <use xlink:href="svg/icon-sprite.xml#icon-check" />
              </svg>
            </button>
          </li>
        </ol>
      </cdk-virtual-scroll-viewport>
    }
  `,
  styles: `
    /* Firefox */
    cdk-virtual-scroll-viewport {
      scrollbar-width: auto; /* auto | thin | none */
      scrollbar-color: var(--color-stone-600) var(--color-stone-900); /* thumb track */
    }

    cdk-virtual-scroll-viewport:hover {
      scrollbar-color: var(--color-stone-500) var(--color-stone-900);
    }

    /* Chromium */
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
export class MultiOptionSelector {
  // I/O
  readonly label = input.required<string>();
  readonly iconDropdownArialabel = input.required<string>();
  readonly cssSelector = input.required<string>();
  readonly cssOptions = input.required<string>();
  readonly field = input.required<FieldTree<string | number, string>>();
  readonly datasrc = input.required<{ name: string; id: string }[]>();
  readonly uncomputableIds = input<string[]>([]);
  readonly $selectionId = output<string>();

  // DUMMY FORM
  private readonly _selector = signal<{ ids: Set<string> }>({ ids: new Set() });
  protected readonly formSelector = form(this._selector);

  // DUMMY CTRL
  ////

  protected dropdown = signal(false);

  protected toggleSelector() {
    this.dropdown.update((s) => !s);
  }

  protected cdkAutoHeight = cdkAutoHeight;

  protected setOption(id: string) {
    checkGuidv7(id);

    const selected = this.datasrc().find((m) => m.id === id);
    if (!selected) return;

    // toggle selection
    if (this.formSelector.ids().value().has(selected.id))
      this.formSelector.ids().value().delete(selected.id);
    else this.formSelector.ids().controlValue().add(id);

    this.$selectionId.emit(this.idsToArray().toString());
  }

  // AUX

  protected isSelectable(id: string): string {
    checkGuidv7(id);
    return `${this.formSelector.ids().value().has(id) ? 'Deselección' : 'Selección'} de opción.`;
  }

  protected isSelected(id: string): boolean {
    checkGuidv7(id);
    return this.idsToArray().includes(id);
  }

  protected idsToArray(): string[] {
    return Array.from(this.formSelector.ids().value());
  }
}
