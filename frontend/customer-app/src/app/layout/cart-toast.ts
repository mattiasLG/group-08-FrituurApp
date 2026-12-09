import { Component, DestroyRef, effect, inject, signal, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router } from '@angular/router';
import { filter, map } from 'rxjs';
import { CartService } from '../cart/cart.service';
import { LanguageService } from '../i18n/language.service';
import { TranslatePipe } from '../i18n/translate.pipe';

/** How long the confirmation stays visible. */
const VISIBLE_MS = 4000;

/**
 * Short, non-blocking confirmation after adding a product ("2× Burger added · View cart").
 * It disappears by itself, pauses while hovered or focused, and is not shown on the cart page.
 */
@Component({
  selector: 'app-cart-toast',
  imports: [TranslatePipe],
  template: `
    <div class="cart-toast-region">
      @if (visible() && cart.lastAddition(); as addition) {
        <div
          class="cart-toast"
          (mouseenter)="pause()"
          (mouseleave)="resume()"
          (focusin)="pause()"
          (focusout)="resume()"
        >
          <span class="cart-toast-check" aria-hidden="true">✓</span>
          <p>
            <b>{{ addition.quantity }}× {{ i18n.text(addition.product.name) }}</b>
            {{ 'cart.toastAdded' | t }}
          </p>
          <button type="button" class="cart-toast-link" (click)="openCart()">
            {{ 'cart.view' | t }}
          </button>
          <button
            type="button"
            class="cart-toast-close"
            [attr.aria-label]="'common.close' | t"
            (click)="hide()"
          >
            ×
          </button>
        </div>
      }
    </div>
    <div class="cart-toast-status sr-only" role="status" aria-live="polite" aria-atomic="true">
      @if (visible() && cart.lastAddition(); as addition) {
        {{ addition.quantity }}× {{ i18n.text(addition.product.name) }} {{ 'cart.toastAdded' | t }}
      }
    </div>
  `,
})
export class CartToast {
  private readonly router = inject(Router);
  protected readonly cart = inject(CartService);
  protected readonly i18n = inject(LanguageService);
  protected readonly visible = signal(false);
  private timer?: ReturnType<typeof setTimeout>;
  private shownId = 0;

  private readonly onCartPage = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      map(() => this.router.url.startsWith('/cart')),
    ),
    { initialValue: false },
  );

  constructor() {
    // Every new addition (new id) shows the toast again and restarts the timer.
    effect(() => {
      const addition = this.cart.lastAddition();
      const onCartPage = this.onCartPage();
      untracked(() => {
        if (onCartPage) this.hide();
        else if (addition && addition.id !== this.shownId) {
          this.shownId = addition.id;
          this.show();
        }
      });
    });
    inject(DestroyRef).onDestroy(() => clearTimeout(this.timer));
  }

  protected pause(): void {
    clearTimeout(this.timer);
  }

  protected resume(): void {
    this.startTimer();
  }

  protected hide(): void {
    clearTimeout(this.timer);
    this.visible.set(false);
  }

  protected openCart(): void {
    this.hide();
    // Open the cart at the top, also when the menu used its own smooth scrolling.
    void this.router
      .navigateByUrl('/cart')
      .then(() => window.scrollTo({ top: 0, behavior: 'instant' }));
  }

  private show(): void {
    this.visible.set(true);
    this.startTimer();
  }

  private startTimer(): void {
    clearTimeout(this.timer);
    this.timer = setTimeout(() => this.visible.set(false), VISIBLE_MS);
  }
}
