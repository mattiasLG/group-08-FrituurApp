import { Component, inject } from '@angular/core';
import { LanguageService } from '../../i18n/language.service';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { PRODUCTS, Product } from '../../menu/products';

/**
 * Design of the admin dashboard with the seed products.
 * Reports, search, paging and changing availability are separate issues
 * (#31, #33, #76, #79); those controls are shown but not wired up yet.
 */
@Component({
  selector: 'app-admin-page',
  imports: [TranslatePipe],
  templateUrl: './admin-page.html',
})
export class AdminPage {
  protected readonly i18n = inject(LanguageService);
  protected readonly products = PRODUCTS;
  protected readonly availableCount = PRODUCTS.filter((product) => product.available).length;
  protected readonly lowStockCount = PRODUCTS.filter(
    (product) => product.available && this.isLowStock(product),
  ).length;

  protected isLowStock(product: Product): boolean {
    return product.stock < 10;
  }
}
