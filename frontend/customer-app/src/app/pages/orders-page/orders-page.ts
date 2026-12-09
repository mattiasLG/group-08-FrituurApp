import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { appUrl } from '../../layout/app-links';
import { browseMenu } from '../../layout/menu-navigation';
import { TranslatePipe } from '../../i18n/translate.pipe';

/** Design of "My orders". Loading real orders is a separate issue (#46-#47, #68). */
@Component({
  selector: 'app-orders-page',
  imports: [TranslatePipe],
  template: `
    <section class="content orders-page">
      <div class="section-heading">
        <div>
          <p class="eyebrow">DORVÉ · {{ 'nav.orders' | t }}</p>
          <h1>{{ 'nav.orders' | t }}</h1>
        </div>
        <button type="button" class="ghost">↻ {{ 'common.refresh' | t }}</button>
      </div>
      <div class="order-list">
        <div class="empty-state">
          <p>{{ 'order.none' | t }}</p>
          <a class="ghost" [href]="appUrl('customer', '/')" (click)="browseMenu($event)">
            {{ 'home.browse' | t }}
          </a>
        </div>
      </div>
    </section>
  `,
})
export class OrdersPage {
  private readonly router = inject(Router);
  protected readonly appUrl = appUrl;

  protected browseMenu(event: MouseEvent): Promise<void> {
    return browseMenu(this.router, event);
  }
}
