# Gedeelde vormgeving en assets

Alle drie de Angular-apps gebruiken `atelier.css` en dezelfde definitieve assets:

- `assets/dorve/hero.webp`: heroafbeelding.
- `assets/dorve/menu/`: 52 productfoto's.
- `assets/dorve/variants/`: 46 burgerfoto's voor de ingrediëntenkeuzes.
- `assets/fonts/`: de drie lettertypebestanden.
- `photo-prompts.json`: prompts en relatieve bestandspaden voor de gegenereerde foto's.

Deze bestanden worden door Git meegenomen. `npm start`, `npm run build`,
`npm run watch` en `npm test` kopiëren ze automatisch naar `.generated-assets`
in de betreffende app. Angular serveert die kopie onder `/assets`. De kopie
blijft genegeerd door Git; `frontend/design/assets` is de bron.

Bewaar nieuwe definitieve foto's hier en verwijs ernaar met een URL zoals
`/assets/dorve/menu/fries.webp`. Voer in een al draaiende app `npm run sync:assets`
uit na het aanpassen van foto's of lettertypes. Gebruik de npm-scripts om de
app te starten of bouwen, zodat de assets ook na een verse clone klaarstaan.

De scrollanimatie staat in
`../customer-app/src/app/pages/menu-page/menu-page.ts`, met de bijbehorende CSS
in `atelier.css`. Lenis staat in de `package.json` en `package-lock.json` van de
klantapp en wordt geïnstalleerd met `npm ci`. Bij de systeemvoorkeur voor minder
beweging worden de animaties bewust uitgeschakeld.

De oude mappen `public/assets/local/` bevatten alleen lokaal bewaarde
referentiestudies. Ze blijven genegeerd door Git en worden niet in de builds
opgenomen. De website is er niet van afhankelijk.
