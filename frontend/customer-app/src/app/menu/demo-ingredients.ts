import { LocalizedText } from '../i18n/language';

const example = (nl: string, en: string): LocalizedText => ({ nl, en });

/** Suggested compositions for the demo. These are not Dorvé recipes or supplier labels. */
export const DEMO_INGREDIENTS: Readonly<Record<string, LocalizedText | undefined>> = {
  fries: example('Aardappelen, frituurolie en zout.', 'Potatoes, frying oil and salt.'),
  loaded: example(
    'Frietjes met rundstoofvlees, ui, donker bier, runderbouillon, mosterd, tijm en laurier.',
    'Fries with beef stew, onion, dark beer, beef stock, mustard, thyme and bay leaf.',
  ),
  julientje: example(
    'Frietjes, Viandel, stoofvleessaus, mayonaise, krokante uitjes en satékruiden.',
    'Fries, Viandel, beef-stew gravy, mayonnaise, crispy onions and satay seasoning.',
  ),
  romboutje: example(
    'Frietjes, Mexicano, stoofvleessaus, ui-currysaus, krokante uitjes en satékruiden.',
    'Fries, Mexicano, beef-stew gravy, onion curry sauce, crispy onions and satay seasoning.',
  ),
  'bicky-fries': example(
    'Frietjes, Bicky-burgerstukjes, gele, rode en witte Bicky-saus, augurk en krokante uitjes.',
    'Fries, Bicky burger pieces, yellow, red and white Bicky sauces, pickles and crispy onions.',
  ),
  'cheddar-bacon-fries': example(
    'Frietjes, cheddarsaus (cheddar, melk en boter), krokant spek, jalapeño en bieslook.',
    'Fries, cheddar sauce (cheddar, milk and butter), crispy bacon, jalapeño and chives.',
  ),
  'truffle-fries': example(
    'Frietjes, truffelmayonaise (mayonaise en truffeltapenade), Parmezaanse kaas en peterselie.',
    'Fries, truffle mayonnaise (mayonnaise and truffle tapenade), Parmesan and parsley.',
  ),
  'veggie-fries': example(
    'Frietjes, geroosterde paprika, kikkererwten, lente-ui en kruidensaus van yoghurt, citroen en peterselie.',
    'Fries, roasted peppers, chickpeas, spring onion and a yoghurt, lemon and parsley sauce.',
  ),
  burger: example(
    'Tarwebroodje, rundvlees, cheddar, sla, tomaat en burgersaus (mayonaise, ketchup en mosterd).',
    'Wheat bun, beef, cheddar, lettuce, tomato and burger sauce (mayonnaise, ketchup and mustard).',
  ),
  stoofburger: example(
    'Geroosterd tarwebroodje, rundstoofvlees (rundvlees, donker bier, runderbouillon, ui, mosterd, tijm en laurier), rode ui ingelegd in azijn met suiker en zout, en krokante uitjes (ui, tarwebloem en olie).',
    'Toasted wheat bun, beef stew (beef, dark beer, beef stock, onion, mustard, thyme and bay leaf), red onion pickled in vinegar with sugar and salt, and crispy onions (onion, wheat flour and oil).',
  ),
  croquette: example(
    'Kaas, melk, boter, tarwebloem, ei, paneermeel en nootmuskaat.',
    'Cheese, milk, butter, wheat flour, egg, breadcrumbs and nutmeg.',
  ),
  boulet: example(
    'Varkens- en rundergehakt, ui, ei, paneermeel, peterselie, zout en peper.',
    'Minced pork and beef, onion, egg, breadcrumbs, parsley, salt and pepper.',
  ),
  nuggets: example(
    'Kipfilet, tarwebloem, water, ei, paneermeel, zout en specerijen.',
    'Chicken breast, wheat flour, water, egg, breadcrumbs, salt and spices.',
  ),
  kipfingers: example(
    'Reepjes kipfilet, ei, tarwebloem, paneermeel, paprikapoeder en zout.',
    'Chicken breast strips, egg, wheat flour, breadcrumbs, paprika and salt.',
  ),
  bamischijf: example(
    'Tarwenoedels, prei, wortel, witte kool, ui, ketjap, sambal, tarwebloem en paneermeel.',
    'Wheat noodles, leek, carrot, white cabbage, onion, sweet soy sauce, sambal, wheat flour and breadcrumbs.',
  ),
  kaassouffle: example(
    'Deeg van tarwebloem en water, kaasvulling, paneermeel, olie en zout.',
    'Wheat flour and water pastry, cheese filling, breadcrumbs, oil and salt.',
  ),
  loempia: example(
    'Tarwedeeg, kip, witte kool, wortel, taugé, prei, sojasaus, knoflook en gember.',
    'Wheat wrapper, chicken, white cabbage, carrot, bean sprouts, leek, soy sauce, garlic and ginger.',
  ),
  cheesebites: example(
    'Cheddar, groene chili, tarwebloem, ei, paneermeel en zout.',
    'Cheddar, green chilli, wheat flour, egg, breadcrumbs and salt.',
  ),
  'apple-juice': example('Appelsap uit geperste appels.', 'Juice pressed from apples.'),
  'iced-tea': example(
    'Water, zwarte thee, citroensap, suiker en ijs.',
    'Water, black tea, lemon juice, sugar and ice.',
  ),
  'red-wine': example(
    'Wijn uit vergiste blauwe druiven. Controleer het etiket van de gekozen huiswijn voor toevoegingen, waaronder sulfieten.',
    'Wine from fermented red grapes. Check the selected house wine label for additions, including sulphites.',
  ),
  'white-wine': example(
    'Wijn uit vergist druivensap zonder schillen. Controleer het etiket van de gekozen huiswijn voor toevoegingen, waaronder sulfieten.',
    'Wine made by fermenting grape juice without the skins. Check the selected house wine label for additions, including sulphites.',
  ),
  'rose-wine': example(
    'Wijn uit vergist sap van blauwe druiven met kort schilcontact. Controleer het etiket van de gekozen huiswijn voor toevoegingen, waaronder sulfieten.',
    'Wine from fermented red grape juice with brief skin contact. Check the selected house wine label for additions, including sulphites.',
  ),
  'gin-tonic': example('Gin, tonic, limoen en ijs.', 'Gin, tonic water, lime and ice.'),
  'sauce-tartare': example(
    'Mayonaise, augurk, kappertjes, ui, peterselie en citroensap.',
    'Mayonnaise, pickles, capers, onion, parsley and lemon juice.',
  ),
};
