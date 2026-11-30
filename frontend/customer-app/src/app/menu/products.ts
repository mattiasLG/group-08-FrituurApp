import { LocalizedText } from '../i18n/language';

export type ProductCategory = 'fries' | 'snacks' | 'burgers' | 'drinks' | 'sauces';

export interface Product {
  id: string;
  name: LocalizedText;
  description: LocalizedText;
  category: ProductCategory;
  priceCents: number;
  stock: number;
  available: boolean;
  allergens: string[];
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
];

/** Shown when a product photo is missing or fails to load. */
export const PLACEHOLDER_IMAGE = '/assets/products/placeholder.svg';

/** Freely licensed photos that are part of the repo (see public/photo-credits.html). */
const FREE_PHOTOS = [
  'fries',
  'loaded',
  'burger',
  'bicky',
  'frikandel',
  'cola',
  'water',
  'sauce-ketchup',
];

/**
 * Manufacturer photos may not be published in this public repo. Put them locally in
 * public/assets/local/ (git-ignored); otherwise the placeholder is shown.
 */
function image(id: string): string {
  if (FREE_PHOTOS.includes(id)) return `/assets/products/${id}.jpg`;
  if (id === 'croquette') return '/assets/local/croquette.png';
  if (id.startsWith('sauce-')) return `/assets/local/${id}.webp`;
  return `/assets/local/${id}.jpg`;
}

function snack(
  id: string,
  name: LocalizedText,
  description: LocalizedText,
  priceCents: number,
  allergens: string[] = ['unknown'],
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

const SAUCES: { id: string; name: LocalizedText; priceCents: number; stock: number; allergens: string[] }[] = [
  { id: 'mayo', name: { nl: 'Mayonaise', en: 'Mayonnaise' }, priceCents: 100, stock: 80, allergens: ['egg', 'mustard'] },
  { id: 'andalouse', name: { nl: 'Andalouse', en: 'Andalouse' }, priceCents: 120, stock: 50, allergens: ['egg', 'mustard'] },
  { id: 'tartare', name: { nl: 'Tartaar', en: 'Tartare' }, priceCents: 150, stock: 20, allergens: ['egg', 'mustard'] },
  { id: 'ketchup', name: { nl: 'Tomatenketchup', en: 'Tomato ketchup' }, priceCents: 100, stock: 80, allergens: ['unknown'] },
  { id: 'curry', name: { nl: 'Currysaus', en: 'Curry sauce' }, priceCents: 100, stock: 80, allergens: ['egg', 'mustard'] },
  { id: 'samourai', name: { nl: 'Samourai', en: 'Samurai sauce' }, priceCents: 120, stock: 60, allergens: ['egg', 'mustard'] },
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
  {
    id: 'burger',
    name: { nl: 'Bosrand cheeseburger', en: 'Bosrand cheeseburger' },
    description: {
      nl: 'Rundburger op een broodje met kaas, sla en burgersaus.',
      en: 'Beef burger in a bun with cheese, lettuce and burger sauce.',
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
    name: { nl: 'Cola · 33 cl', en: 'Cola · 33 cl' },
    description: { nl: 'Een gekoeld blikje cola.', en: 'A chilled can of cola.' },
    category: 'drinks',
    priceCents: 250,
    stock: 60,
    available: true,
    allergens: ['unknown'],
    image: image('cola'),
  },
  {
    id: 'water',
    name: { nl: 'Plat water · 50 cl', en: 'Still water · 50 cl' },
    description: { nl: 'Een gekoeld flesje plat water.', en: 'A chilled bottle of still water.' },
    category: 'drinks',
    priceCents: 220,
    stock: 40,
    available: true,
    allergens: ['unknown'],
    image: image('water'),
  },
  ...SAUCES.map(
    (sauce): Product => ({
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
    }),
  ),
];
