import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink } from '@angular/router';
import { filter, map } from 'rxjs';
import { CartService } from '../cart/cart.service';
import { LanguageService } from '../i18n/language.service';
import { TranslatePipe } from '../i18n/translate.pipe';

/**
 * Bar at the bottom of the screen on phones while the cart has items.
 * Hidden on larger screens (CSS) and on the cart page itself.
 */
@Component({
  selector: 'app-mobile-cart-bar',
  imports: [RouterLink, TranslatePipe],
  template: `
    @if (cart.count() && !onCartPage()) {
      <a class="mobile-cart-bar" routerLink="/cart">
        <span
          >{{ 'nav.cart' | t }} · <b>{{ cart.count() }}</b></span
        >
        <b>{{ i18n.money(cart.totalCents()) }} →</b>
      </a>
    }
  `,
  styles: ':host { display: contents; }',
})
export class MobileCartBar {
  private readonly router = inject(Router);
  protected readonly cart = inject(CartService);
  protected readonly i18n = inject(LanguageService);
  protected readonly onCartPage = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      map(() => this.router.url.startsWith('/cart')),
    ),
    { initialValue: false },
  );
}
