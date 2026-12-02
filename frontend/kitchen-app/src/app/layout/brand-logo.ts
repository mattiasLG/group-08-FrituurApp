import { Component } from '@angular/core';

/** Original Dorvé monogram: an open D with three rising golden-cut lines. */
@Component({
  selector: 'app-brand-logo',
  template: `
    <span class="brand-lockup" aria-hidden="true">
      <svg class="brand-symbol" viewBox="0 0 64 64" fill="none">
        <path d="M23 8h8c17 0 25 9 25 24S48 56 31 56h-8" stroke="currentColor" stroke-width="1.4" />
        <path
          d="M28 16h3c12 0 17 6 17 16s-5 16-17 16h-3"
          stroke="currentColor"
          stroke-width="1.4"
        />
        <path d="M10 23v18M16 16v32M22 12v40" stroke="currentColor" stroke-width="2.4" />
      </svg>
      <span class="brand-wordmark"
        ><span class="brand-name">Dorvé</span><span class="brand-caption">FRITURE</span></span
      >
    </span>
  `,
  styles: ':host { display: inline-flex; }',
})
export class BrandLogo {}
