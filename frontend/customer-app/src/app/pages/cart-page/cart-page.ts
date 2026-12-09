import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { LanguageService } from '../../i18n/language.service';
import { CartService } from '../../cart/cart.service';
import { BURGER_OPTIONS, burgerPhoto } from '../../menu/burger-options';
import { appUrl } from '../../layout/app-links';
import { browseMenu } from '../../layout/menu-navigation';

@Component({
  selector: 'app-cart-page',
  imports: [TranslatePipe],
  template: `
    <section class="content cart-page" aria-labelledby="cart-page-title">
      <div class="cart-page-heading">
        <p class="eyebrow">DORVÉ · FRITURE</p>
        <h1 id="cart-page-title">{{ 'cart.title' | t }}</h1>
        <p>{{ 'home.pickup' | t }}</p>
      </div>
      <div class="cart-page-layout">
        @if (cart.lines().length) {
          <div class="cart-page-items">
            @for (line of cart.lines(); track line.key) {
              <article class="cart-page-item">
                <img
                  [src]="photoFor(line.product, line.removedIngredients)"
                  [alt]="i18n.text(line.product.name)"
                />
                <div class="cart-item-details">
                  <h2>{{ i18n.text(line.product.name) }}</h2>
                  @if (line.portion) {
                    <p>{{ 'portion.' + line.portion | t }}</p>
                  }
                  @if (line.removedIngredients.length) {
                    <p class="cart-exclusions">
                      {{ 'burger.without' | t }}
                      {{ omitted(line.product.id, line.removedIngredients) }}
                    </p>
                  }
                  <span>{{ i18n.money(line.unitCents) }}</span>
                  <div class="cart-quantity-controls">
                    <button
                      type="button"
                      [attr.aria-label]="
                        ('a11y.decreaseQuantity' | t) + ' ' + i18n.text(line.product.name)
                      "
                      (click)="cart.changeQuantity(line.key, -1)"
                    >
                      −
                    </button>
                    <span>{{ line.quantity }}</span>
                    <button
                      type="button"
                      [disabled]="line.quantity >= 20 || line.quantity >= line.product.stock"
                      [attr.aria-label]="
                        ('a11y.increaseQuantity' | t) + ' ' + i18n.text(line.product.name)
                      "
                      (click)="cart.changeQuantity(line.key, 1)"
                    >
                      +
                    </button>
                  </div>
                </div>
                <div class="cart-item-amount">
                  <button
                    type="button"
                    class="cart-remove"
                    [attr.aria-label]="('common.remove' | t) + ' ' + i18n.text(line.product.name)"
                    (click)="cart.remove(line.key)"
                  >
                    ×</button
                  ><strong>{{ i18n.money(line.quantity * line.unitCents) }}</strong>
                </div>
              </article>
            }
            <a class="ghost" [href]="appUrl('customer', '/')" (click)="browseMenu($event)">
              {{ 'cart.continue' | t }}
            </a>
          </div>
        } @else {
          <div class="cart-page-empty">
            <svg viewBox="0 0 80 80" aria-hidden="true">
              <path d="M17 25h46l-4 43H21l-4-43ZM29 28V19a11 11 0 0 1 22 0v9" />
            </svg>
            <h2>{{ 'cart.empty' | t }}</h2>
            <p>{{ 'cart.emptyHint' | t }}</p>
            <a class="primary" [href]="appUrl('customer', '/')" (click)="browseMenu($event)">
              {{ 'home.browse' | t }}
            </a>
          </div>
        }
        <aside class="cart-summary" aria-labelledby="cart-summary-title">
          <p class="eyebrow" id="cart-summary-title">{{ 'cart.summary' | t }}</p>
          <div class="cart-summary-line">
            <span>{{ 'product.quantity' | t }}</span
            ><span>{{ cart.count() }}</span>
          </div>
          <div class="cart-summary-line cart-summary-total">
            <strong>{{ 'cart.totalInclVat' | t }}</strong
            ><strong>{{ i18n.money(cart.totalCents()) }}</strong>
          </div>
          @for( vat of cart.vatBreakdown(); track vat.rate) {
            <div class="cart-summary-line">
              <span>
                {{ 'cart.includedVat' | t}} ({{ vat.rate }}%)
              </span>
              <span>{{ i18n.money(vat.vatCents)}}</span>
            </div>
          } 
          <button type="button" class="primary full" disabled>{{ 'cart.checkout' | t }}</button>
        </aside>
      </div>
    </section>
  `,
})
export class CartPage {
  private readonly router = inject(Router);
  protected readonly cart = inject(CartService);
  protected readonly i18n = inject(LanguageService);
  protected readonly appUrl = appUrl;
  protected readonly photoFor = burgerPhoto;
  protected browseMenu(event: MouseEvent): Promise<void> {
    return browseMenu(this.router, event);
  }
  protected omitted(productId: string, removed: readonly string[]): string {
    return (BURGER_OPTIONS[productId] ?? [])
      .filter((option) => removed.includes(option.id))
      .map((option) => this.i18n.text(option.name))
      .join(', ');
  }
}
