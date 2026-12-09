import { LocalizedText } from '../i18n/language';
import { Product } from './products';

export interface BurgerOption {
  id: string;
  name: LocalizedText;
}
export const BURGER_OPTIONS: Readonly<Record<string, readonly BurgerOption[] | undefined>> = {
  burger: [
    { id: 'cheese', name: { nl: 'Cheddar', en: 'Cheddar' } },
    { id: 'lettuce', name: { nl: 'Sla', en: 'Lettuce' } },
    { id: 'tomato', name: { nl: 'Tomaat', en: 'Tomato' } },
    { id: 'burger-sauce', name: { nl: 'Burgersaus', en: 'Burger sauce' } },
  ],
  bicky: [
    { id: 'yellow-sauce', name: { nl: 'Gele saus', en: 'Yellow sauce' } },
    { id: 'red-sauce', name: { nl: 'Rode saus', en: 'Red sauce' } },
    { id: 'white-sauce', name: { nl: 'Witte saus', en: 'White sauce' } },
    { id: 'crispy-onions', name: { nl: 'Krokante uitjes', en: 'Crispy onions' } },
    { id: 'pickles', name: { nl: 'Augurk', en: 'Pickles' } },
  ],
};

export function burgerPhoto(product: Product, removed: readonly string[] = []): string {
  const ids = [...new Set(removed)]
    .filter((id) => BURGER_OPTIONS[product.id]?.some((option) => option.id === id))
    .sort();
  return product.category === 'burgers' && ids.length
    ? `/assets/dorve/variants/${product.id}--without-${ids.join('-')}.webp`
    : product.image;
}
