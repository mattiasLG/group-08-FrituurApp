import { Component, inject } from '@angular/core';
import { LanguageService } from '../../i18n/language.service';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { appUrl } from '../../layout/app-links';
import { PRODUCTS } from '../../menu/products';

/**
 * Design of the kitchen board. Orders, batching, fryer timers and status updates are
 * separate issues (#24, #70-#72, #80); the board shows its empty state for now.
 */
@Component({
  selector: 'app-kitchen-page',
  imports: [TranslatePipe],
  templateUrl: './kitchen-page.html',
})
export class KitchenPage {
  protected readonly i18n = inject(LanguageService);
  protected readonly fryers = [1, 2, 3, 4];
  /** Only fried products can go in a fryer basket. */
  protected readonly fryerProducts = PRODUCTS.filter(
    (product) => product.category !== 'drinks' && product.category !== 'sauces',
  );
  protected readonly menuUrl = appUrl('customer', '/');
}
