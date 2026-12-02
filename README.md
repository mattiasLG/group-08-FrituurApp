# group-08-FrituurApp

## Backend implementeren

Voor Kitchen/Tickets: [implementatiehandleiding per laag en bestand](backend/Tickets/README.md).

## Frontend op een andere pc

Na het clonen of pullen start je de klantwebsite vanuit de repository:

```sh
cd frontend/customer-app
npm ci
npm start
```

Open vervolgens <http://localhost:4200/>. Gebruik dezelfde stappen in
`frontend/kitchen-app` (poort 4201) of `frontend/admin-app` (poort 4202) voor de
andere apps. Installeer de dependencies met `npm ci` wanneer de lockfile verandert.

De drie apps delen de stijl en assets in [`frontend/design`](frontend/design/README.md).
De hero, productfoto's, burgerfotovarianten en lettertypes horen bij de repository.
Je hoeft hiervoor geen bestanden uit een andere pc of een lokale referentiemap te kopiëren.
