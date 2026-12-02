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
  mayContain?: readonly Allergen[];
  exampleLabel?: true;
}

function label(
  source: string,
  nl: string,
  en: string,
  allergens?: readonly Allergen[],
  mayContain?: readonly Allergen[],
): ManufacturerInformation {
  return { source, composition: { nl, en }, allergens, mayContain };
}

function exampleLabel(information: ManufacturerInformation): ManufacturerInformation {
  return { ...information, exampleLabel: true };
}

/** Published information for the named standard products, separate from the Dorvé recipes. */
export const MANUFACTURER_INFORMATION: Readonly<
  Record<string, ManufacturerInformation | undefined>
> = {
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
  frikandel: exampleLabel(
    label(
      'https://www.mora.be/snacks/mmm-frikandel-4000g',
      'Kip, water, varkensspek, tarwepaneermeel met gist, ui, zout, specerijen, dextrose, glucosestroop en aroma’s.',
      'Chicken, water, pork fat, wheat breadcrumbs with yeast, onion, salt, spices, dextrose, glucose syrup and flavourings.',
      ['gluten'],
    ),
  ),
  viandel: exampleLabel(
    label(
      'https://www.mora.be/snacks/viandel-2700g',
      'Kip, varkensspek, water, tarwe- en roggebloem, paneermeel, ui, plantaardige olie, zetmeel, kruiden en plantaardig eiwit met soja en tarwe.',
      'Chicken, pork fat, water, wheat and rye flour, breadcrumbs, onion, vegetable oil, starch, seasonings and a vegetable protein extract with soya and wheat.',
      ['gluten', 'soy', 'celery'],
      ['sesame'],
    ),
  ),
  kipcorn: exampleLabel(
    label(
      'https://www.mora.be/snacks/kipkorn-2880g',
      'Kip, cornflakes met gerstemout, plantaardige olie, tarwepaneermeel, tarwe-, soja- en roggemeel, kippencollageen, melkbestanddelen en kruiden.',
      'Chicken, cornflakes with barley malt, vegetable oil, wheat breadcrumbs, wheat, soya and rye flour, chicken collagen, milk ingredients and seasonings.',
      ['gluten', 'soy', 'milk'],
      ['egg'],
    ),
  ),
  pikanto: exampleLabel(
    label(
      'https://www.mora.be/snacks/gehaktstaaf-pikanto-3600g',
      'Kip, varkensspek en -vlees, water, tarwepaneermeel, koolzaadolie, ui, chili, soja-eiwit, melasse en kruiden.',
      'Chicken, pork fat and meat, water, wheat breadcrumbs, rapeseed oil, onion, chilli, soya protein, molasses and seasonings.',
      ['gluten', 'soy'],
    ),
  ),
  carrero: exampleLabel(
    label(
      'https://www.mora.be/snacks/carrero-2100g',
      'Kip, varkensspek, tarwepaneermeel, ui, selderij, prei, paprika, knoflook, sambal, ketjap en specerijen.',
      'Chicken, pork fat, wheat breadcrumbs, onion, celery, leek, pepper, garlic, sambal, sweet soy sauce and spices.',
      ['gluten', 'soy', 'celery'],
      ['egg'],
    ),
  ),
  ragoezi: exampleLabel(
    label(
      'https://www.mora.be/snacks/ragoezi-3000g',
      'Kip, ham, prei, wortel en champignon in een ragout met tarwebloem, weipoeder, gelatine en soja-eiwit, met tarwepaneermeel.',
      'Chicken, ham, leek, carrot and mushroom in a ragout with wheat flour, whey powder, gelatine and soya protein, coated in wheat breadcrumbs.',
      ['gluten', 'egg', 'soy', 'milk', 'celery'],
      ['peanuts'],
    ),
  ),
  sitostick: exampleLabel(
    label(
      'https://www.jumbo.com/producten/sitostick-de-originele-2-stuks-250-g-608100TRA',
      'Kip, kalkoen, ui, tarwe- en roggebloem, water, plantaardige olie, maïszetmeel, soja-eiwit en kruiden met selderij.',
      'Chicken, turkey, onion, wheat and rye flour, water, vegetable oil, maize starch, soya protein and seasonings with celery.',
      ['gluten', 'soy', 'celery'],
    ),
  ),
  lucifer: exampleLabel(
    label(
      'https://www.mora.be/snacks/lucifer-1900g',
      'Kip, tarwe-, soja- en roggebloem, cornflakes met gerstemout, paneermeel, plantaardige olie, sambal, wei- en melkeiwit, ui, knoflook en selderij.',
      'Chicken, wheat, soya and rye flour, cornflakes with barley malt, breadcrumbs, vegetable oil, sambal, whey and milk protein, onion, garlic and celery.',
      ['gluten', 'soy', 'milk', 'celery'],
      ['egg'],
    ),
  ),
  'cola-zero': label(
    'https://www.coca-cola.com/be/nl/brands/coca-cola-zero-sugar',
    'Bruiswater, karamelkleurstof, fosforzuur, aspartaam, acesulfaam-K, enzymatisch geproduceerde steviolglycosiden, aroma’s, cafeïne en natriumcitraten. Bevat een bron van fenylalanine.',
    'Carbonated water, caramel colouring, phosphoric acid, aspartame, acesulfame K, enzymatically produced steviol glycosides, flavourings, caffeine and sodium citrates. Contains a source of phenylalanine.',
  ),
  fanta: label(
    'https://www.coca-cola.com/be/nl/brands/fanta',
    'Bruiswater, suiker, sinaasappelsap uit concentraat, citroenzuur, natriumcitraten, kaliumsorbaat, aroma’s, ascorbinezuur, wortelconcentraat en guargom.',
    'Carbonated water, sugar, orange juice from concentrate, citric acid, sodium citrates, potassium sorbate, flavourings, ascorbic acid, carrot concentrate and guar gum.',
  ),
  sprite: label(
    'https://www.coca-cola.com/be/nl/brands/sprite',
    'Bruiswater, suiker, citroenzuur, wijnsteenzuur, citroen-limoenaroma en natriumcitraten.',
    'Carbonated water, sugar, citric acid, tartaric acid, lemon-lime flavouring and sodium citrates.',
  ),
  tonic: exampleLabel(
    label(
      'https://fever-tree.com/nl-be/products/premium-indian-tonic-water',
      'Bruisend tonicwater met kinine en natuurlijke aroma’s, waaronder olie van bittere sinaasappelschil.',
      'Carbonated tonic water with quinine and natural flavourings, including bitter orange peel oil.',
    ),
  ),
  'ritchie-orange': label(
    'https://www.drinkritchie.com/product-orange/',
    'Bruiswater, rietsuiker, sinaasappel- en citroensap uit concentraat, natuurlijke aroma’s, bètacaroteen, pectine en johannesbroodpitmeel.',
    'Carbonated water, cane sugar, orange and lemon juice from concentrate, natural flavourings, beta-carotene, pectin and locust bean gum.',
  ),
  'ritchie-lemon': label(
    'https://www.drinkritchie.com/fr/product-citron/',
    'Bruiswater, citroen- en frambozensap uit concentraat, rietsuiker, natuurlijke aroma’s, bètacaroteen, extract van paarse zoete aardappel en cellulose.',
    'Carbonated water, lemon and raspberry juice from concentrate, cane sugar, natural flavourings, beta-carotene, purple sweet potato extract and cellulose.',
  ),
  stella: label(
    'https://www.carrefour.be/fr/belgium-premium-lager-canette-25-cl/06658130.html',
    'Water, gerstemout, maïs en hop.',
    'Water, barley malt, maize and hops.',
    ['gluten'],
  ),
  victoria: label(
    'https://www.victoriabeer.be/nl/faq',
    'Blond bier gebrouwen met gerst of gerstemout. De brouwer vermeldt gluten.',
    'Blond beer brewed with barley or barley malt. The brewer identifies gluten.',
    ['gluten'],
  ),
  'hoegaarden-rosee': label(
    'https://www.solucious.be/tech-fiche/98937/pdf?_locale=nl',
    'Witbier met gerstemout en tarwe, fruit met frambozen, natuurlijk frambozenaroma, suiker en zoetstoffen.',
    'Wheat beer with barley malt and wheat, fruit including raspberries, natural raspberry flavouring, sugar and sweeteners.',
    ['gluten'],
  ),
  'sauce-andalouse': exampleLabel(
    label(
      'https://dl.be/product/andalouse-saus/',
      'Koolzaadolie, tomatenpuree, eigeel, glucosestroop, azijn, mosterd, suiker, citroensapconcentraat, knoflook, zout, kruiden en specerijen.',
      'Rapeseed oil, tomato purée, egg yolk, glucose syrup, vinegar, mustard, sugar, lemon juice concentrate, garlic, salt, herbs and spices.',
      ['egg', 'mustard', 'celery', 'gluten'],
    ),
  ),
  'sauce-mayo': exampleLabel(
    label(
      'https://dl.be/product/mayonaise-met-ei_professioneel/',
      'Koolzaadolie, eigeel, azijn, water, mosterd met mosterdzaad, suiker, zout, antioxidant E385 en aroma.',
      'Rapeseed oil, egg yolk, vinegar, water, mustard made with mustard seed, sugar, salt, antioxidant E385 and flavouring.',
      ['egg', 'mustard'],
    ),
  ),
  'sauce-ketchup': exampleLabel(
    label(
      'https://dl.be/fr/product/tomato-ketchup/',
      'Tomatenpuree uit concentraat, suiker, azijn, dextrose, appelsapconcentraat, gemodificeerd zetmeel, zout, specerijen en aroma.',
      'Tomato purée from concentrate, sugar, vinegar, dextrose, apple juice concentrate, modified starch, salt, spices and flavouring.',
    ),
  ),
  'sauce-curry': exampleLabel(
    label(
      'https://dl.be/product/curry-saus/',
      'Koolzaadolie, water, eigeel, azijn, mosterd, suiker, curry, zout, kruiden, knoflook, guargom, xanthaangom en carotenen.',
      'Rapeseed oil, water, egg yolk, vinegar, mustard, sugar, curry, salt, herbs, garlic, guar gum, xanthan gum and carotenes.',
      ['egg', 'mustard'],
    ),
  ),
  'sauce-samourai': exampleLabel(
    label(
      'https://dl.be/product/samourai-saus/',
      'Koolzaadolie, water, eigeel, azijn, mosterd, suiker, zout, gedroogde rode paprika, chilipeper, cayennepeper, aroma en xanthaangom.',
      'Rapeseed oil, water, egg yolk, vinegar, mustard, sugar, salt, dried red pepper, chilli, cayenne pepper, flavouring and xanthan gum.',
      ['egg', 'mustard'],
    ),
  ),
};
