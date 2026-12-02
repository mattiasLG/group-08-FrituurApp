import { DEMO_INGREDIENTS } from './demo-ingredients';
import { MANUFACTURER_INFORMATION } from './food-information';
import { PRODUCTS } from './products';

describe('product food information', () => {
  it('provides exactly one bilingual ingredient list for every menu product', () => {
    const listedIds = [
      ...Object.keys(MANUFACTURER_INFORMATION),
      ...Object.keys(DEMO_INGREDIENTS),
    ].sort();
    expect(listedIds).toEqual(PRODUCTS.map((product) => product.id).sort());

    for (const product of PRODUCTS) {
      const ingredients =
        MANUFACTURER_INFORMATION[product.id]?.composition ?? DEMO_INGREDIENTS[product.id];
      expect(ingredients?.nl.trim(), product.id).toBeTruthy();
      expect(ingredients?.en.trim(), product.id).toBeTruthy();
    }
  });

  it('keeps declared allergens separate from possible traces on each label', () => {
    for (const info of Object.values(MANUFACTURER_INFORMATION)) {
      expect(info?.source).toMatch(/^https:\/\//);
      for (const allergen of info?.mayContain ?? []) {
        expect(info?.allergens).not.toContain(allergen);
      }
    }
  });
});
