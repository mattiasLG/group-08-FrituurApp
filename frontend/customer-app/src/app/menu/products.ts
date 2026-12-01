import { LocalizedText } from '../i18n/language';
import type { Allergen } from './food-information';

type DemoAllergens = readonly (Allergen | 'unknown')[];

export type ProductCategory = 'fries' | 'snacks' | 'burgers' | 'drinks' | 'alcohol' | 'sauces';

export interface Product {
  id: string;
  name: LocalizedText;
  description: LocalizedText;
  category: ProductCategory;
  priceCents: number;
  stock: number;
  available: boolean;
  /** Illustrative seed data, not a supplier declaration. */
  allergens: DemoAllergens;
  image: string;
}

/** Category order used by the menu filters (`all` = no filter). */
export const CATEGORIES: readonly ('all' | ProductCategory)[] = [
  'all',
  'fries',
  'snacks',
  'burgers',
  'sauces',
  'drinks',
  'alcohol',
];

/** Shown when a product photo is missing or fails to load. */
export const PLACEHOLDER_IMAGE = '/assets/products/placeholder.svg';

/**
 * Original Dorvé menu photography, generated individually for every product.
 * Shared assets are versioned in frontend/design/assets and prepared by npm scripts.
 */
function image(id: string): string {
  return `/assets/dorve/menu/${id}.webp`;
}

function snack(
  id: string,
  name: LocalizedText,
  description: LocalizedText,
  priceCents: number,
  allergens: DemoAllergens = ['unknown'],
  stock = 40,
): Product {
  return {
    id,
    name,
    description,
    category: 'snacks',
    priceCents,
    stock,
    available: true,
    allergens,
    image: image(id),
  };
}

function beverage(
  id: string,
  name: LocalizedText,
  description: LocalizedText,
  priceCents: number,
  category: 'drinks' | 'alcohol' = 'drinks',
): Product {
  return {
    id,
    name,
    description,
    category,
    priceCents,
    stock: 40,
    available: true,
    allergens: ['unknown'],
    image: image(id),
  };
}

function friesSpecial(
  id: string,
  name: LocalizedText,
  description: LocalizedText,
  priceCents: number,
): Product {
  return {
    id,
    name,
    description,
    priceCents,
    category: 'fries',
    stock: 30,
    available: true,
    allergens: ['unknown'],
    image: image(id),
  };
}

const SAUCES: {
  id: string;
  name: LocalizedText;
  priceCents: number;
  stock: number;
  allergens: DemoAllergens;
}[] = [
  {
    id: 'mayo',
    name: { nl: 'Mayonaise', en: 'Mayonnaise' },
    priceCents: 100,
    stock: 80,
    allergens: ['egg', 'mustard'],
  },
  {
    id: 'andalouse',
    name: { nl: 'Andalouse', en: 'Andalouse' },
    priceCents: 120,
    stock: 50,
    allergens: ['egg', 'mustard'],
  },
  {
    id: 'tartare',
    name: { nl: 'Tartaar', en: 'Tartare' },
    priceCents: 150,
    stock: 20,
    allergens: ['egg', 'mustard'],
  },
  {
    id: 'ketchup',
    name: { nl: 'Tomatenketchup', en: 'Tomato ketchup' },
    priceCents: 100,
    stock: 80,
    allergens: ['unknown'],
  },
  {
    id: 'curry',
    name: { nl: 'Currysaus', en: 'Curry sauce' },
    priceCents: 100,
    stock: 80,
    allergens: ['egg', 'mustard'],
  },
  {
    id: 'samourai',
    name: { nl: 'Samourai', en: 'Samurai sauce' },
    priceCents: 120,
    stock: 60,
    allergens: ['egg', 'mustard'],
  },
];

/** Seed menu: illustrative products and prices, ported from the prototype (PrototypeMenu.cs). */
export const PRODUCTS: readonly Product[] = [
  {
    id: 'fries',
    name: { nl: 'Verse frietjes', en: 'Belgian fries' },
    description: {
      nl: 'Dubbel gebakken frietjes. Kies je formaat en eventueel een sausje.',
      en: 'Twice-fried Belgian fries. Choose your size and an optional sauce.',
    },
    category: 'fries',
    priceCents: 320,
    stock: 80,
    available: true,
    allergens: ['unknown'],
    image: image('fries'),
  },
  {
    id: 'loaded',
    name: { nl: 'Friet stoofvlees', en: 'Fries with beef stew' },
    description: {
      nl: 'Een portie friet met warm stoofvlees. Stoofvleessaus inbegrepen.',
      en: 'A serving of fries topped with warm beef stew. Stew sauce included.',
    },
    category: 'fries',
    priceCents: 850,
    stock: 18,
    available: true,
    allergens: ['gluten', 'mustard'],
    image: image('loaded'),
  },
  friesSpecial(
    'julientje',
    { nl: 'Julientje', en: 'Julientje' },
    {
      nl: 'Frietjes met viandel, stoofvleessaus, mayonaise, krokante uitjes en satékruiden.',
      en: 'Fries with sliced viandel, beef-stew gravy, mayonnaise, crispy onions and satay seasoning.',
    },
    1050,
  ),
  friesSpecial(
    'romboutje',
    { nl: 'Romboutje', en: 'Romboutje' },
    {
      nl: 'Frietjes met Mexicano, stoofvleessaus, ui-currysaus, krokante uitjes en satékruiden.',
      en: 'Fries with sliced Mexicano, beef-stew gravy, onion curry sauce, crispy onions and satay seasoning.',
    },
    1050,
  ),
  friesSpecial(
    'bicky-fries',
    { nl: 'Bicky frietjes', en: 'Bicky fries' },
    {
      nl: 'Frietjes met burgerstukjes, drie sauzen, augurk en krokante uitjes.',
      en: 'Fries with burger pieces, three sauces, pickles and crispy onions.',
    },
    990,
  ),
  friesSpecial(
    'cheddar-bacon-fries',
    { nl: 'Cheddar & bacon', en: 'Cheddar & bacon' },
    {
      nl: 'Frietjes met warme cheddar, krokant spek, jalapeño en bieslook.',
      en: 'Fries with warm cheddar, crispy bacon, jalapeño and chives.',
    },
    950,
  ),
  friesSpecial(
    'truffle-fries',
    { nl: 'Truffel & parmezaan', en: 'Truffle & parmesan' },
    {
      nl: 'Frietjes met truffelmayonaise, geraspte parmezaan en peterselie.',
      en: 'Fries with truffle mayonnaise, grated parmesan and parsley.',
    },
    890,
  ),
  friesSpecial(
    'veggie-fries',
    { nl: 'Veggie special', en: 'Veggie special' },
    {
      nl: 'Frietjes met geroosterde paprika, kikkererwten, lente-ui en frisse kruidensaus.',
      en: 'Fries with roasted peppers, chickpeas, spring onion and herb sauce.',
    },
    920,
  ),
  {
    id: 'burger',
    name: { nl: 'Dorvé cheeseburger', en: 'Dorvé cheeseburger' },
    description: {
      nl: 'Rundburger op een broodje met cheddar, sla, tomaat en burgersaus.',
      en: 'Beef burger in a bun with cheddar, lettuce, tomato and burger sauce.',
    },
    category: 'burgers',
    priceCents: 750,
    stock: 25,
    available: true,
    allergens: ['gluten', 'milk', 'egg', 'sesame'],
    image: image('burger'),
  },
  {
    id: 'bicky',
    name: { nl: 'Bicky burger', en: 'Bicky burger' },
    description: {
      nl: 'De klassieker met drie sauzen, krokante uitjes en augurk. Pas je toppings aan.',
      en: 'The classic with three sauces, crispy onions and pickles. Customise your toppings.',
    },
    category: 'burgers',
    priceCents: 480,
    stock: 30,
    available: true,
    allergens: ['gluten', 'egg', 'mustard', 'sesame'],
    image: image('bicky'),
  },
  {
    id: 'stoofburger',
    name: { nl: 'Dorvé Stoofburger', en: 'Dorvé Beef Stew Burger' },
    description: {
      nl: 'Dorvé-special met langzaam gegaard rundstoofvlees, ingelegde rode ui en krokante uitjes op een geroosterd broodje.',
      en: 'Dorvé special with slow-braised beef, pickled red onion and crispy onions on a toasted bun.',
    },
    category: 'burgers',
    priceCents: 890,
    stock: 15,
    available: true,
    allergens: ['gluten', 'mustard'],
    image: image('stoofburger'),
  },
  snack(
    'croquette',
    { nl: 'Kaaskroketten · 2 stuks', en: 'Cheese croquettes · 2 pieces' },
    {
      nl: 'Twee krokante kroketten met zachte kaasvulling.',
      en: 'Two crispy croquettes with a soft cheese filling.',
    },
    450,
    ['gluten', 'milk', 'egg'],
    4,
  ),
  snack(
    'frikandel',
    { nl: 'Frikandel', en: 'Frikandel' },
    {
      nl: '1 stuk. De vertrouwde curryworst, vers uit de frituur.',
      en: '1 piece. The classic Belgian chip-shop sausage.',
    },
    250,
    ['gluten', 'soy'],
    50,
  ),
  snack(
    'viandel',
    { nl: 'Viandel', en: 'Viandel' },
    {
      nl: '1 stuk. Een kruidige vleessnack in een krokant jasje.',
      en: '1 piece. A seasoned meat snack with a crisp coating.',
    },
    320,
  ),
  snack(
    'kipcorn',
    { nl: 'Kipcorn', en: 'Kipcorn' },
    {
      nl: '1 stuk. Malse kipsnack met een krokante cornflakeskorst.',
      en: '1 piece. Chicken in a crunchy cornflake coating.',
    },
    330,
  ),
  snack(
    'pikanto',
    { nl: 'Pikanto', en: 'Pikanto' },
    {
      nl: '1 stuk. Een pittige gehaktstaaf voor de liefhebbers.',
      en: '1 piece. A spicy minced-meat snack.',
    },
    340,
  ),
  snack(
    'carrero',
    { nl: 'Carrero', en: 'Carrero' },
    {
      nl: '1 stuk. Een stevige, gekruide vleessnack.',
      en: '1 piece. A hearty seasoned meat snack.',
    },
    380,
  ),
  snack(
    'ragoezi',
    { nl: 'Ragoezi', en: 'Ragoezi' },
    {
      nl: '1 stuk. Krokant vanbuiten, smeuïge ragout vanbinnen.',
      en: '1 piece. Crisp outside with a creamy ragout filling.',
    },
    390,
  ),
  snack(
    'sitostick',
    { nl: 'Sitostick', en: 'Sitostick' },
    {
      nl: '1 spies. Een krokante snack op een stokje.',
      en: '1 skewer. A crispy snack on a stick.',
    },
    420,
  ),
  snack(
    'boulet',
    { nl: 'Boulet', en: 'Meatball' },
    {
      nl: '1 stuk. Een hartige gehaktbal uit de frituur.',
      en: '1 piece. A hearty deep-fried meatball.',
    },
    320,
  ),
  snack(
    'nuggets',
    { nl: 'Kipnuggets · 6 stuks', en: 'Chicken nuggets · 6 pieces' },
    {
      nl: 'Zes hapklare kipnuggets om te dippen.',
      en: 'Six bite-sized chicken nuggets, ready for dipping.',
    },
    450,
  ),
  snack(
    'kipfingers',
    { nl: 'Kipfingers · 6 stuks', en: 'Chicken fingers · 6 pieces' },
    {
      nl: 'Zes krokante kipfingers. Lekker met een apart sausje.',
      en: 'Six crispy chicken fingers. Great with a dip on the side.',
    },
    450,
  ),
  snack(
    'bamischijf',
    { nl: 'Bamischijf', en: 'Bami noodle snack' },
    {
      nl: '1 stuk. Kruidige bami in een krokante paneerlaag.',
      en: '1 piece. Seasoned noodles in a crispy breadcrumb coating.',
    },
    310,
  ),
  snack(
    'kaassouffle',
    { nl: 'Kaassoufflé', en: 'Cheese soufflé snack' },
    {
      nl: '1 stuk. Een krokant deegkussentje met gesmolten kaas.',
      en: '1 piece. Crispy pastry with a melted cheese filling.',
    },
    290,
    ['gluten', 'milk'],
  ),
  snack(
    'loempia',
    { nl: 'Loempia', en: 'Spring roll' },
    {
      nl: '1 grote loempia met een hartige vulling.',
      en: '1 large spring roll with a savoury filling.',
    },
    490,
  ),
  snack(
    'lucifer',
    { nl: 'Lucifer', en: 'Lucifer' },
    {
      nl: '1 stuk. Een pittige kipsnack met een vurige toets.',
      en: '1 piece. A spicy chicken snack with a fiery kick.',
    },
    360,
  ),
  snack(
    'cheesebites',
    { nl: 'Chili cheese nuggets · 6 stuks', en: 'Chili cheese nuggets · 6 pieces' },
    {
      nl: 'Zes krokante hapjes met kaas en chili.',
      en: 'Six crispy bites with cheese and chilli.',
    },
    460,
  ),
  {
    id: 'cola',
    name: { nl: 'Coca-Cola Original · 33 cl', en: 'Coca-Cola Original · 33 cl' },
    description: {
      nl: 'Coca-Cola Original, gekoeld geserveerd.',
      en: 'Coca-Cola Original, served chilled.',
    },
    category: 'drinks',
    priceCents: 250,
    stock: 60,
    available: true,
    allergens: ['unknown'],
    image: image('cola'),
  },
  {
    id: 'water',
    name: { nl: 'Acqua Panna · 50 cl', en: 'Acqua Panna · 50 cl' },
    description: {
      nl: 'Italiaans plat mineraalwater, gekoeld in een glazen fles.',
      en: 'Italian still mineral water, chilled in a glass bottle.',
    },
    category: 'drinks',
    priceCents: 220,
    stock: 40,
    available: true,
    allergens: ['unknown'],
    image: image('water'),
  },
  beverage(
    'cola-zero',
    { nl: 'Coca-Cola Zero · 33 cl', en: 'Coca-Cola Zero · 33 cl' },
    { nl: 'Cola zonder suiker, gekoeld geserveerd.', en: 'Sugar-free cola, served chilled.' },
    250,
  ),
  beverage(
    'fanta',
    { nl: 'Fanta Orange · 33 cl', en: 'Fanta Orange · 33 cl' },
    { nl: 'Sprankelende sinaasappelfrisdrank.', en: 'Sparkling orange soft drink.' },
    250,
  ),
  beverage(
    'sprite',
    { nl: 'Sprite · 33 cl', en: 'Sprite · 33 cl' },
    { nl: 'Frisse citroen-limoenlimonade.', en: 'Refreshing lemon-lime soda.' },
    250,
  ),
  beverage(
    'apple-juice',
    { nl: 'Appelsap · 25 cl', en: 'Apple juice · 25 cl' },
    { nl: 'Een glas fris appelsap.', en: 'A refreshing glass of apple juice.' },
    280,
  ),
  beverage(
    'iced-tea',
    { nl: 'Homemade iced tea · 30 cl', en: 'Homemade iced tea · 30 cl' },
    {
      nl: 'Verfrissende ijsthee, geserveerd met ijs.',
      en: 'Refreshing iced tea, served over ice.',
    },
    390,
  ),
  beverage(
    'tonic',
    { nl: 'Fever-Tree tonic · 20 cl', en: 'Fever-Tree tonic · 20 cl' },
    {
      nl: 'Een frisse tonic met een zachte bittere toets.',
      en: 'Refreshing tonic with a gently bitter finish.',
    },
    320,
  ),
  beverage(
    'sparkling-water',
    { nl: 'S.Pellegrino · 50 cl', en: 'S.Pellegrino · 50 cl' },
    { nl: 'Gekoeld bruisend mineraalwater.', en: 'Chilled sparkling mineral water.' },
    250,
  ),
  beverage(
    'ritchie-orange',
    { nl: 'Ritchie Orange · 27,5 cl', en: 'Ritchie Orange · 27.5 cl' },
    {
      nl: 'Belgische sinaasappellimonade met een vleugje vanille.',
      en: 'Belgian orange lemonade with a hint of vanilla.',
    },
    350,
  ),
  beverage(
    'ritchie-lemon',
    { nl: 'Ritchie Lemon · 27,5 cl', en: 'Ritchie Lemon · 27.5 cl' },
    {
      nl: 'Belgische citroenlimonade met een vleugje framboos.',
      en: 'Belgian lemon lemonade with a hint of raspberry.',
    },
    350,
  ),
  beverage(
    'stella',
    { nl: 'Stella Artois · 25 cl', en: 'Stella Artois · 25 cl' },
    { nl: 'Een frisse Belgische pils.', en: 'A refreshing Belgian lager.' },
    320,
    'alcohol',
  ),
  beverage(
    'karmeliet',
    { nl: 'Tripel Karmeliet · 33 cl', en: 'Tripel Karmeliet · 33 cl' },
    {
      nl: 'Een Belgische tripel met een vol, zacht karakter.',
      en: 'A Belgian tripel with a full, mellow character.',
    },
    480,
    'alcohol',
  ),
  beverage(
    'hoegaarden',
    { nl: 'Hoegaarden · 25 cl', en: 'Hoegaarden · 25 cl' },
    {
      nl: 'Belgisch witbier, fris en zacht gekruid.',
      en: 'Belgian wheat beer, refreshing and gently spiced.',
    },
    350,
    'alcohol',
  ),
  beverage(
    'victoria',
    { nl: 'Victoria · 33 cl', en: 'Victoria · 33 cl' },
    { nl: 'Een karaktervol blond Belgisch bier.', en: 'A characterful Belgian blonde beer.' },
    420,
    'alcohol',
  ),
  beverage(
    'hoegaarden-rosee',
    { nl: 'Hoegaarden Rosée · 25 cl', en: 'Hoegaarden Rosée · 25 cl' },
    {
      nl: 'Een fruitig rosébier met een frisse afdronk.',
      en: 'A fruity rosé beer with a refreshing finish.',
    },
    380,
    'alcohol',
  ),
  beverage(
    'red-wine',
    { nl: 'Rode huiswijn · glas', en: 'House red wine · glass' },
    { nl: 'Een glas soepel rode huiswijn.', en: 'A glass of smooth house red wine.' },
    550,
    'alcohol',
  ),
  beverage(
    'white-wine',
    { nl: 'Witte huiswijn · glas', en: 'House white wine · glass' },
    { nl: 'Een glas frisse witte huiswijn.', en: 'A glass of refreshing house white wine.' },
    550,
    'alcohol',
  ),
  beverage(
    'rose-wine',
    { nl: 'Rosé huiswijn · glas', en: 'House rosé wine · glass' },
    { nl: 'Een glas gekoelde rosé huiswijn.', en: 'A chilled glass of house rosé wine.' },
    550,
    'alcohol',
  ),
  beverage(
    'gin-tonic',
    { nl: 'Gin-tonic', en: 'Gin and tonic' },
    {
      nl: 'Gin met tonic, ijs en een frisse garnituur.',
      en: 'Gin with tonic, ice and a fresh garnish.',
    },
    850,
    'alcohol',
  ),
  ...SAUCES.map((sauce): Product => ({
    id: `sauce-${sauce.id}`,
    name: sauce.name,
    description: {
      nl: 'Een apart potje saus. Voeg toe bij je frietjes of snack.',
      en: 'A separate pot of sauce. Add it to your fries or snack.',
    },
    category: 'sauces',
    priceCents: sauce.priceCents,
    stock: sauce.stock,
    available: true,
    allergens: sauce.allergens,
    image: image(`sauce-${sauce.id}`),
  })),
];
