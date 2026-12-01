import { DOCUMENT } from '@angular/common';
import { inject, Service, signal } from '@angular/core';

@Service()
export class ResponsiveService {
  readonly doc = inject(DOCUMENT); // DI

  readonly breakpoint = {
    sx: 390, // iPhone12
    md: 768, // iPad
    big: 1536, // big
    k2: 2560, // 2K
  };

  private readonly _width = signal<number>(0);

  expect(w: number): this {
    Number.isInteger(w)
      ? this._width.set(w)
      : console.error('ERROR - viewport must be an integer.');

    return this; // builder
  }

  equalOrGreaterThanVieport(): boolean | void {
    const viewport = this.doc.defaultView?.visualViewport;
    return viewport
      ? this._width() >= parseInt(viewport?.width.toFixed(0), 10)
      : console.error('ERROR - Responsive layout.');
  }
}
