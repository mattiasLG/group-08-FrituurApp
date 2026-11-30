import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '../../i18n/translate.pipe';

/** Design of "My orders". Loading real orders is a separate issue (#46-#47, #68). */
@Component({
  selector: 'app-orders-page',
  imports: [RouterLink, TranslatePipe],
  template: `
    <section class="content">
      <div class="section-heading">
        <div>
          <p class="eyebrow">BOSRAND · {{ 'nav.orders' | t }}</p>
          <h1>{{ 'nav.orders' | t }}</h1>
        </div>
        <button type="button" class="ghost">↻ {{ 'common.refresh' | t }}</button>
      </div>
      <div class="order-list">
        <div class="empty-state">
          <p>{{ 'order.none' | t }}</p>
          <a class="ghost" routerLink="/">{{ 'home.browse' | t }}</a>
        </div>
      </div>
    </section>
  `,
})
export class OrdersPage {}
