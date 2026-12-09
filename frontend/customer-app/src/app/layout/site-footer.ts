import { Component } from '@angular/core';
import { TranslatePipe } from '../i18n/translate.pipe';
import { appUrl } from './app-links';
import { BrandLogo } from './brand-logo';

@Component({
  selector: 'app-site-footer',
  imports: [TranslatePipe, BrandLogo],
  template: `
    <footer class="dorve-footer">
      <div class="footer-top">
        <div>
          <p class="eyebrow">DORVÉ · FRITURE</p>
          <h2>{{ 'footer.tagline' | t }}</h2>
        </div>
        <a
          class="footer-menu-link"
          [href]="appUrl('customer', '/')"
          (click)="scrollToCatalog($event)"
          >{{ 'home.browse' | t }}</a
        >
      </div>
      <div class="footer-columns">
        <div class="footer-about">
          <a class="brand" [href]="appUrl('customer', '/')" aria-label="Dorvé"
            ><app-brand-logo
          /></a>
          <p>{{ 'footer.about' | t }}</p>
        </div>
        <div class="footer-links">
          <p class="eyebrow">{{ 'footer.explore' | t }}</p>
          <a [href]="appUrl('customer', '/')">{{ 'nav.menu' | t }}</a>
          <a [href]="appUrl('customer', '/cart')">{{ 'nav.cart' | t }}</a>
          <a [href]="appUrl('customer', '/orders')">{{ 'nav.orders' | t }}</a>
        </div>
        <div class="footer-promise">
          <p class="eyebrow">{{ 'footer.ourWay' | t }}</p>
          <p>{{ 'footer.promise' | t }}</p>
          <span>{{ 'home.pickup' | t }}</span>
        </div>
      </div>
      <div class="footer-wordmark" aria-hidden="true">DORVÉ</div>
      <div class="footer-bottom">
        <span>© 2026 DORVÉ</span
        ><a [href]="appUrl('customer', '/photo-credits.html')">{{ 'footer.photoCredits' | t }}</a>
      </div>
    </footer>
  `,
  styles: ':host { display: contents; }',
})
export class SiteFooter {
  protected readonly appUrl = appUrl;

  protected scrollToCatalog(event: MouseEvent): void {
    const firstCategory = document.querySelector<HTMLButtonElement>('#catalog .choice');
    if (!firstCategory) return;

    event.preventDefault();
    firstCategory.focus({ preventScroll: true });
    firstCategory.click();
  }
}
