import { LocalizedText } from '../i18n/language';

export type Allergen =
  | 'gluten'
  | 'crustaceans'
  | 'egg'
  | 'fish'
  | 'peanuts'
  | 'soy'
  | 'milk'
  | 'nuts'
  | 'celery'
  | 'mustard'
  | 'sesame'
  | 'sulphites'
  | 'lupin'
  | 'molluscs';

interface ManufacturerInformation {
  source: string;
  composition: LocalizedText;
  // Only allergens explicitly supported by this source. An omitted list means unknown.
  allergens?: readonly Allergen[];
}

/** Published information for the named standard products, separate from the Dorvé recipes. */
export const MANUFACTURER_INFORMATION: Readonly<Record<string, ManufacturerInformation | undefined>> =
  {
    bicky: {
      source: 'https://bicky.be/nl/burgersb2b/bicky-original/',
      composition: {
        nl: 'Kip en varkensvlees met kruiden, een sesambroodje, augurk, krokante ui en drie sauzen.',
        en: 'Seasoned chicken and pork, a sesame bun, pickles, crispy onions and three sauces.',
      },
      allergens: ['gluten', 'egg', 'mustard', 'sesame'],
    },
    karmeliet: {
      source: 'https://www.tripelkarmeliet.com/nl/faq',
      composition: {
        nl: 'Gebrouwen met gerst, tarwe en haver.',
        en: 'Brewed with barley, wheat and oats.',
      },
      allergens: ['gluten'],
    },
    hoegaarden: {
      source: 'https://www.hoegaarden.com/beer',
      composition: {
        nl: 'Belgisch witbier op basis van tarwe.',
        en: 'Belgian wheat beer.',
      },
      allergens: ['gluten'],
    },
    cola: {
      source: 'https://www.coca-cola.com/be/nl/brands/coca-cola',
      composition: {
        nl: 'Bruiswater, suiker, karamelkleurstof, fosforzuur, aroma’s en cafeïne.',
        en: 'Carbonated water, sugar, caramel colouring, phosphoric acid, flavourings and caffeine.',
      },
    },
    water: {
      source: 'https://www.acquapanna.com/intl/50-cl-glass-water-bottle',
      composition: { nl: 'Plat natuurlijk mineraalwater.', en: 'Still natural mineral water.' },
    },
    'sparkling-water': {
      source: 'https://www.sanpellegrino.com/water/50-cl-glass-bottle',
      composition: {
        nl: 'Natuurlijk mineraalwater met koolzuur.',
        en: 'Carbonated natural mineral water.',
      },
    },
  };
