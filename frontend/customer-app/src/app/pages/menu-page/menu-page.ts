import { Component, inject } from '@angular/core';
import { LanguageService } from '../../i18n/language.service';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { CATEGORIES, PLACEHOLDER_IMAGE, PRODUCTS, Product } from '../../menu/products';

/**
 * Design of the menu page with the seed products.
 * Search, filters, product configuration and the basket are separate issues
 * (#55, #56, #57-#59, #12, #13); their controls are shown but not wired up yet.
 */
@Component({
  selector: 'app-menu-page',
  imports: [TranslatePipe],
  templateUrl: './menu-page.html',
})
export class MenuPage {
  protected readonly i18n = inject(LanguageService);
  protected readonly products = PRODUCTS;
  protected readonly categories = CATEGORIES;
  protected readonly people = 4;

  protected isSoldOut(product: Product): boolean {
    return !product.available || product.stock < 1;
  }

  /** Snacks, sauces and drinks are product shots on a plain background. */
  protected isPackshot(product: Product): boolean {
    return ['snacks', 'sauces', 'drinks'].includes(product.category);
  }

  /** Fries, burgers and snacks are configured in a dialog; drinks and sauces are added directly. */
  protected needsConfiguration(product: Product): boolean {
    return !['drinks', 'sauces'].includes(product.category);
  }

  protected buttonLabelKey(product: Product): string {
    if (this.isSoldOut(product)) return 'product.soldOut';
    return this.needsConfiguration(product) ? 'product.choose' : 'product.quickAdd';
  }

  /** Falls back to the placeholder when a (local-only) photo is missing. */
  protected showPlaceholder(event: Event): void {
    const image = event.target as HTMLImageElement;
    if (!image.src.endsWith(PLACEHOLDER_IMAGE)) image.src = PLACEHOLDER_IMAGE;
  }
}
