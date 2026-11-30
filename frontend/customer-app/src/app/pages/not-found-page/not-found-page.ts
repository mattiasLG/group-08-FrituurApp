import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '../../i18n/translate.pipe';

/**
 * Shown for every unknown URL. The URL stays in the address bar (no silent redirect),
 * so it is clear what went wrong, and there is a clear way back.
 */
@Component({
  selector: 'app-not-found-page',
  imports: [RouterLink, TranslatePipe],
  template: `
    <section class="content not-found">
      <div class="section-heading">
        <div>
          <p class="eyebrow">404</p>
          <h1>{{ 'notFound.title' | t }}</h1>
        </div>
      </div>
      <div class="empty-state">
        <p>{{ 'notFound.hint' | t }}</p>
        <a class="ghost" routerLink="/">{{ 'notFound.back' | t }}</a>
      </div>
    </section>
  `,
})
export class NotFoundPage {}
