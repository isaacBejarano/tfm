import { ScrollingModule } from '@angular/cdk/scrolling';
import { Component, input, output, signal } from '@angular/core';
import { FieldTree, form } from '@angular/forms/signals';
import { checkGuidv7 } from '@shared/utils/params.util';
import { cdkAutoHeight } from '../utils/cdk-virtualscroll.util';

@Component({
  selector: 'app-selector',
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
      <span class="block"> {{ slectedName() }} </span>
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
          >
            <button class="w-full flex gap-0.5" type="button" (click)="setOption(option.id)">
              <span class="block mr-1"> {{ option.name }} </span>

              @if (isUncomputableId(option.id)) {
                <svg
                  class="block size-5 fill-yellow-500"
                  viewBox="0 0 100 100"
                  aria-label="Icono de aviso"
                >
                  <use xlink:href="svg/icon-sprite.xml#icon-info" />
                </svg>
              } @else if (isInvalidOption()) {
                <svg
                  class="block size-5 fill-sky-500"
                  [class.hidden]="!isSelected(option.id)"
                  viewBox="0 0 100 100"
                  aria-label="Icono de información"
                >
                  <use xlink:href="svg/icon-sprite.xml#icon-info" />
                </svg>
              } @else {
                <svg
                  class="block size-5 fill-green-500"
                  viewBox="0 0 100 100"
                  [class.hidden]="!isSelected(option.id)"
                  aria-label="Icono de seleccionado"
                >
                  <use xlink:href="svg/icon-sprite.xml#icon-check" />
                </svg>
              }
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
export class OptionSelector {
  // I/O
  readonly iconDropdownArialabel = input.required<string>();
  readonly cssSelector = input.required<string>();
  readonly cssOptions = input.required<string>();
  readonly field = input.required<FieldTree<string | number, string>>();
  readonly datasrc = input.required<{ name: string; id: string }[]>();
  readonly uncomputableIds = input<string[]>([]);
  readonly isInvalidOption = input<boolean>(false);
  readonly $selectionId = output<string>();

  // DUMMY FORM
  private readonly _selector = signal<{ id: string }>({ id: '' });
  protected readonly formSelector = form(this._selector);
  protected readonly slectedName = signal('');

  // DUMMY CTRL
  ////

  protected dropdown = signal(false);

  protected toggleSelector() {
    this.dropdown.update((s) => !s);
  }

  protected cdkAutoHeight = cdkAutoHeight;

  protected setOption(id: string) {
    checkGuidv7(id);

    if (this.isUncomputableId(id)) {
      this.formSelector.id().value.set('');
      this.slectedName.set('');
      this.$selectionId.emit(this.formSelector.id().value());
      this.toggleSelector();
      return;
    }

    const name = this.datasrc().find((m) => m.id === id)?.name ?? '';
    this.slectedName.set(name);
    this.formSelector.id().value.set(id);
    this.$selectionId.emit(this.formSelector.id().value());
    this.toggleSelector();
  }

  // AUX

  protected isSelected(id: string): boolean {
    checkGuidv7(id);
    return this.formSelector.id().value() === id;
  }

  protected isUncomputableId(id: string): boolean {
    checkGuidv7(id);
    return this.uncomputableIds().includes(id);
  }
}

/*
STEP 1: Check ALL ISSUES
FIXME:
STEP 2: Check ACC TREE
STEP 3: Chek TAB
STEP 4: COMMIT + SCREENSHOTS DE NETLIFY

Tip: alarga los pixeles de altura para el sceenshot!

access-tree-home-public

access-tree-home-login-form-invalid
access-tree-home-login-form-valid

access-tree-home-signup-form-invalid
access-tree-home-signup-form-valid

access-tree-cookies // FIXME: + issues again from NETLIFY
access-tree-copyright // FIXME: + issues again from NETLIFY
TODO:
access-tree-rgpd // FIXME: + issues again from NETLIFY

access-tree-home-private-as-user
access-tree-home-private-as-admin

access-tree-user-list
access-tree-user-profile-view-as-admin
access-tree-user-profile-edit-as-admin-invalid
access-tree-user-profile-edit-as-admin-valid

access-tree-user-profile-view-as-user
access-tree-user-profile-edit-as-user-invalid
access-tree-user-profile-edit-as-user-valid

access-tree-agenda-list-empty
access-tree-agenda-new-invalid-1
access-tree-agenda-new-invalid-2

access-tree-agenda-new-valid
access-tree-agenda-list
access-tree-agenda-vista

*/
