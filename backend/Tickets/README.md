# Kitchen / Tickets: implementatiehandleiding

Dit document beschrijft wat jullie zelf moeten programmeren voor de Kitchen-bounded context. In de code heet die context **Tickets**. Behoud daarom `backend/Tickets` en de namespaces `FrituurApp.Tickets.*`; maak daarnaast geen tweede `Kitchen`-backendmodule.

De vijf projecten bestaan al, maar bevatten bij het schrijven van deze handleiding alleen hun `.csproj`. De bestanden hieronder zijn dus **voorgestelde nieuwe bestanden**, tenzij anders vermeld.

## 1. Scope en GitHub-issues

| Onderdeel      | Issue                                                             | Resultaat                                                |
| -------------- | ----------------------------------------------------------------- | -------------------------------------------------------- |
| Domain         | [#16](https://github.com/mattiasLG/group-08-FrituurApp/issues/16) | Ticketaggregate, orderregels, statussen en domeinevents. |
| Application    | [#17](https://github.com/mattiasLG/group-08-FrituurApp/issues/17) | Ticket maken na betaling, openen, sluiten en opvragen.   |
| Infrastructure | [#23](https://github.com/mattiasLG/group-08-FrituurApp/issues/23) | PostgreSQL/EF Core, HTTP-endpoints en messaging.         |

De hoofdflow wordt:

```mermaid
sequenceDiagram
    participant P as Payments
    participant K as Tickets
    participant UI as Keukeninterface
    participant O as Orders
    P->>K: PaymentSucceeded + orderregelsnapshot
    K->>K: Maak precies één Waiting-ticket
    UI->>K: Open ticket
    K->>K: Waiting → Preparing
    K-->>O: TicketStatusChanged: Preparing
    UI->>K: Close ticket
    K->>K: Preparing → Done
    K-->>O: TicketStatusChanged: Done
```

Tickets beheert de bereiding. Orders beheert de klantbestelling. Payments bevestigt de betaling. Tickets berekent geen prijzen of btw en past geen voorraad aan.

## 2. Eerst afstemmen met het team

Deze afspraken zijn nodig voordat de hele flow kan werken. De genoemde integratiecontracten bestaan momenteel nog niet.

| Afspraak                              | Eigenaar                          | Wat moet worden afgesproken?                                                      |
| ------------------------------------- | --------------------------------- | --------------------------------------------------------------------------------- |
| `PaymentSucceededIntegrationEvent`    | Payments                          | Publiceren na een bevestigde betaling; Tickets schrijft de consumer.              |
| Orderregelsnapshot                    | Orders + Payments                 | Geef ook aantallen, vertalingen, porties, opties en weggelaten ingrediënten door. |
| `TicketStatusChangedIntegrationEvent` | Tickets                           | Tickets publiceert; Orders schrijft een consumer voor de klantstatus.             |
| Eventtransport                        | Communication + betrokken modules | Spreek af hoe berichten worden verzonden, herhaald en bevestigd.                  |
| Webhost en autorisatie                | Backendteam                       | Koppel Tickets aan de gezamenlijke ASP.NET Core-host en een staff-policy.         |

**Bestaande statusbotsing:** `backend/Orders/Domain/Entities/Order.cs` bevat `CompleteOrder()`, dat de order nu op `Done` zet en daarna `PaymentRequestedEvent` aanmaakt. `SetOrderStatus()` laat vervolgens geen overgang van `Done` naar `Preparing` toe. Laat het Orders-team dit aanpassen: een betaalverzoek mag niet betekenen dat de keuken al klaar is. Omzeil dit niet door vanuit Tickets rechtstreeks de Orders-database te wijzigen.

`OrderItem` bewaart momenteel nog geen gekozen portie, extra opties of weggelaten ingrediënten. Orders moet die gegevens eerst als snapshot bewaren. De keuken mag bijvoorbeeld `zonder sla` niet afleiden uit de actuele productcatalogus.

## 3. Projectverwijzingen en modulegrenzen

Voeg de volgende `ProjectReference`-verwijzingen toe aan de bestaande projecten:

| Project                  | Verwijst naar                                                               |
| ------------------------ | --------------------------------------------------------------------------- |
| `Tickets/Domain`         | Geen andere projectlagen.                                                   |
| `Tickets/Shared`         | Geen Domain/Application/Infrastructure. Alleen eenvoudige contracttypen.    |
| `Tickets/Application`    | `Tickets/Domain`, `Tickets/Shared`, `Payments/Shared`.                      |
| `Tickets/Infrastructure` | `Tickets/Domain`, `Tickets/Application`, `Tickets/Shared`, `Communication`. |
| `Tickets/Main`           | `Tickets/Application`, `Tickets/Infrastructure`.                            |
| `Orders/Application`     | Aanvullend `Tickets/Shared`, voor het verwerken van keukenstatussen.        |

Gebruik geen verwijzing van Tickets naar `Orders/Domain` of `Payments/Domain`. Andere contexts communiceren via hun publieke `Shared`-contracten. Een `OrderId` op een ticket is een verwijzing, geen gedeelde aggregate.

Voor Application kun je `backend/Orders/Application/DependencyInjection.cs` als voorbeeld gebruiken. Voeg daar de DI-abstractions-package toe zoals in de bestaande Application-projecten. Infrastructure heeft EF Core, de Npgsql-provider en, voor de endpoints, een framework reference naar `Microsoft.AspNetCore.App` nodig. Kies onderling compatibele pakketversies passend bij jullie `net10.0`-projecten.

## 4. Domain programmeren — issue #16

Alle paden in deze tabel beginnen bij `backend/Tickets/Domain/`. Gebruik één publiek top-level type per bestand.

| Bestand                               | Wat programmeer je?                                                                                            |
| ------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| `Entities/AggregateRoot.cs`           | Events verzamelen, `Raise()` en `ClearDomainEvents()`. Volg de bestaande Orders-conventie.                     |
| `Entities/Ticket.cs`                  | Aggregate met `Create()`, `Open()` en `Close()`; private setters en een alleen-lezen itemcollectie.            |
| `ValueObjects/TicketItem.cs`          | Onveranderlijke regel met product-id, naam, aantal en bereidingskeuzes.                                        |
| `ValueObjects/LocalizedText.cs`       | Eigen NL/EN-value object met Nederlandse fallback; geen import uit Orders.Domain.                              |
| `Enums/Language.cs`                   | Taalcodes voor het lokale value object.                                                                        |
| `Enums/TicketStatus.cs`               | `Waiting`, `Preparing`, `Done`.                                                                                |
| `Events/IDomainEvent.cs`              | Dezelfde `OccurredOnUtc`-conventie als Orders.                                                                 |
| `Events/TicketCreatedEvent.cs`        | Event bij een nieuw ticket.                                                                                    |
| `Events/TicketStatusChangedEvent.cs`  | Ticket-id, order-id, nieuwe status, versie en tijdstip.                                                        |
| `Exceptions/TicketDomainException.cs` | Ongeldige domeinacties herkenbaar afhandelen.                                                                  |
| `Repositories/ITicketRepository.cs`   | `GetByIdAsync`, `GetByOrderIdAsync`, `GetAllAsync`, `AddAsync`, `UpdateAsync`; overal een `CancellationToken`. |

### Gegevens op `Ticket`

- `Id`, `OrderId`, `PaymentId`: niet-lege `Guid`-waarden.
- `Items`: minimaal één regel; iedere regel heeft een naam en een positief aantal.
- `Status`: bij creatie `Waiting`.
- `CreatedAtUtc`, `StartedAtUtc`, `CompletedAtUtc`: gebruik UTC; start- en eindtijd zijn aanvankelijk leeg.
- `Version`: begint op `0` en stijgt bij iedere echte statuswijziging.
- Optioneel `RequestedPickupAtUtc` en een menselijk leesbaar ordernummer als Orders die al aanlevert. Maak het ordernummer niet zelf opnieuw aan.

Bewaar op een `TicketItem` de naam in NL/EN, hoeveelheid en de gekozen portie, extra opties, weggelaten ingrediënten en eventuele bereidingsopmerking. Maak defensieve kopieën van collecties, zodat invoer achteraf de snapshot niet kan veranderen. Bewaar geen betaalkaartgegevens of volledig klantprofiel op een ticket.

Geef iedere regel een stabiel `LineNumber` binnen het ticket. Hetzelfde product mag op twee regels voorkomen met verschillende keuzes, bijvoorbeeld twee burgers waarvan slechts één zonder sla. Gebruik `ProductId` dus niet als unieke regelsleutel; valideer wel dat regelnummers binnen één ticket uniek zijn.

### Gedrag en overgangen

| Actie         | Huidige status  | Resultaat                                                  |
| ------------- | --------------- | ---------------------------------------------------------- |
| `Create(...)` | Nog geen ticket | `Waiting`, versie `0`, één `TicketCreatedEvent`.           |
| `Open()`      | `Waiting`       | `Preparing`, starttijd invullen, versie `1`, status-event. |
| `Open()`      | `Preparing`     | Geef dezelfde toestand terug, zonder nieuw event.          |
| `Open()`      | `Done`          | Weiger de overgang.                                        |
| `Close()`     | `Preparing`     | `Done`, eindtijd invullen, versie `2`, status-event.       |
| `Close()`     | `Done`          | Geef dezelfde toestand terug, zonder nieuw event.          |
| `Close()`     | `Waiting`       | Weiger: een wachtend ticket moet eerst geopend worden.     |

Deze herhaalbaarheid voorkomt dat een dubbele klik twee status-events veroorzaakt. Annuleren, heropenen en gesplitste tickets vallen buiten deze eerste versie en vragen later afzonderlijke businessregels.

## 5. Application programmeren — issue #17

Alle paden hieronder beginnen bij `backend/Tickets/Application/`.

| Bestand(en)                                                                                                 | Verantwoordelijkheid                                                                                           |
| ----------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| `DTOs/TicketDto.cs`, `DTOs/TicketItemDto.cs`                                                                | Gegevens voor de keukeninterface, inclusief de actuele `Version`.                                              |
| `Common/TicketMappings.cs`                                                                                  | Aggregate naar DTO; publiceer geen EF-entiteiten.                                                              |
| `UseCases/CreateTicketFromPayment/CreateTicketFromPaymentCommand.cs` en `CreateTicketFromPaymentUseCase.cs` | Maak een Waiting-ticket uit een bevestigd betalingsbericht.                                                    |
| `UseCases/OpenTicket/OpenTicketCommand.cs` en `OpenTicketUseCase.cs`                                        | Zoek ticket, controleer versie, roep `Open()` aan en sla op.                                                   |
| `UseCases/CloseTicket/CloseTicketCommand.cs` en `CloseTicketUseCase.cs`                                     | Zoek ticket, controleer versie, roep `Close()` aan en sla op.                                                  |
| `UseCases/GetAllTickets/GetAllTicketsQuery.cs` en `GetAllTicketsUseCase.cs`                                 | Optioneel filter op status, met begrensde paginering.                                                          |
| `UseCases/GetTicketById/GetTicketByIdQuery.cs` en `GetTicketByIdUseCase.cs`                                 | Eén ticket ophalen.                                                                                            |
| `Ports/ITicketsUnitOfWork.cs`                                                                               | Eén transactie voor aggregate, inboxregistratie en outboxberichten.                                            |
| `Ports/ITicketInbox.cs`                                                                                     | `IsProcessedAsync` en `MarkProcessedAsync` voor ontvangen event-id's; registratie commit samen met het ticket. |
| `Ports/ITicketOutbox.cs`                                                                                    | Integratie-events klaarzetten voor verzending, binnen dezelfde transactie.                                     |
| `Exceptions/TicketNotFoundException.cs`                                                                     | Ontbrekend ticket.                                                                                             |
| `Exceptions/TicketConflictException.cs`                                                                     | Verouderde versie of conflicterende opdracht.                                                                  |
| `DependencyInjection.cs`                                                                                    | `AddTicketsApplication()` registreert de use cases.                                                            |

### Aanmaken na betaling

1. De messaging-consumer valideert het contract en geeft het door aan `CreateTicketFromPaymentUseCase`.
2. Controleer of `EventId` al verwerkt is en of er al een ticket voor `OrderId` bestaat.
3. Maak bij een eerste geldig bericht het ticket uit de meegeleverde snapshot.
4. Bewaar ticket en inboxregistratie in één transactie; bevestig het bericht pas na de commit.
5. Een herhaald identiek bericht levert hetzelfde ticket op. Een afwijkende snapshot voor een bestaande order vraagt een expliciet fout-/correctiepad; overschrijf het bestaande ticket niet.

De unieke database-index op `OrderId` moet ook twee gelijktijdige berichten afvangen. Alleen eerst `GetByOrderIdAsync()` aanroepen beschermt niet tegen zo'n race.

Maak geen publiek klantendpoint waarmee de browser een bestelling zelf als betaald kan aanbieden. De betaalbevestiging komt via de vertrouwde backendkoppeling.

### Openen en sluiten

Laat commands `TicketId` en `ExpectedVersion` bevatten. Bij een al bereikte doelstatus geef je de actuele DTO terug zonder nieuw event. Controleer anders de versie, voer de domeinactie uit en bewaar ticket plus statusbericht atomair. Haal de klok bijvoorbeeld via de ingebouwde `TimeProvider` op, zodat tijdstippen testbaar zijn.

## 6. Shared-contracten en koppeling met andere contexts

### Inkomend bericht: Payments → Tickets

Spreek dit voorgestelde contract af in `backend/Payments/Shared/IntegrationEvents/PaymentSucceededIntegrationEvent.cs`:

| Veld                   | Betekenis                                                                           |
| ---------------------- | ----------------------------------------------------------------------------------- |
| `EventId`              | Uniek bericht-id voor deduplicatie.                                                 |
| `PaymentId`, `OrderId` | Koppeling met de bevestigde betaling en order.                                      |
| `PaidAtUtc`            | Tijdstip van de bevestigde betaling.                                                |
| `Items`                | Onveranderlijke orderregels met product-id, NL/EN-naam, aantal en bereidingskeuzes. |
| `RequestedPickupAtUtc` | Optioneel, volgens de afspraak met Orders.                                          |

De regelsnapshot kan als apart `PaidOrderItemSnapshot`-record in Payments.Shared staan. Gebruik eenvoudige typen zoals `Guid`, `DateTimeOffset`, strings en dictionaries met `nl`/`en` als sleutels. Importeer daarvoor geen Tickets- of Orders-domeinmodel.

### Uitgaand bericht: Tickets → Orders

Maak `backend/Tickets/Shared/IntegrationEvents/TicketStatusChangedIntegrationEvent.cs` met `EventId`, `TicketId`, `OrderId`, `Status`, `Version` en `OccurredAtUtc`. Gebruik voor `Status` vaste contractwaarden `Preparing` en `Done`; map ze expliciet naar de eigen enum van de ontvangende context.

Maak in Tickets.Infrastructure `Messaging/Consumers/PaymentSucceededConsumer.cs`. Het Orders-team maakt aan zijn kant een `TicketStatusChangedConsumer`, die via de eigen Application-laag de orderstatus bijwerkt.

| Tickets-status          | Bestaande Orders-status                                     |
| ----------------------- | ----------------------------------------------------------- |
| `Waiting`               | Order blijft `Pending`; geen statuswijzigingsbericht nodig. |
| `Preparing`, versie `1` | `Preparing`.                                                |
| `Done`, versie `2`      | `Done`.                                                     |

Bewaar de laatste verwerkte keukenversie in Orders. Duplicaten en oudere versies mogen de status niet terugzetten. Komt versie `2` vóór versie `1`, stel die verwerking uit en probeer opnieuw: `Pending → Done` is nu geen toegestane overgang. Een bericht is pas verwerkt nadat de orderupdate is opgeslagen. Stem met Orders ook de afhandeling van een reeds geannuleerde bestelling af.

## 7. Infrastructure programmeren — issue #23

Alle paden hieronder beginnen bij `backend/Tickets/Infrastructure/`.

| Bestand/map                                             | Wat programmeer je?                                                                |
| ------------------------------------------------------- | ---------------------------------------------------------------------------------- |
| `Persistence/TicketsDbContext.cs`                       | Eigen EF Core-context en schema `tickets`.                                         |
| `Persistence/Configurations/TicketConfiguration.cs`     | Aggregate, unieke `OrderId` en concurrency-token.                                  |
| `Persistence/Configurations/TicketItemConfiguration.cs` | Regels en hun onveranderlijke naam-/optiesnapshot.                                 |
| `Persistence/Repositories/TicketRepository.cs`          | Implementatie van `ITicketRepository`; queries en tracking bewust kiezen.          |
| `Persistence/TicketsUnitOfWork.cs`                      | Transactie en `SaveChangesAsync`; repositories committen niet elk afzonderlijk.    |
| `Persistence/DesignTime/TicketsDbContextFactory.cs`     | Context voor de migratietools, met dezelfde providerconfiguratie als runtime.      |
| `Persistence/Migrations/`                               | EF-migraties, inclusief indexen.                                                   |
| `Messaging/Consumers/PaymentSucceededConsumer.cs`       | Inkomend contract naar de aanmaak-use-case vertalen.                               |
| `Messaging/InboxMessage.cs`                             | Verwerkte bericht-id's bewaren voor herlevering na een herstart.                   |
| `Messaging/TicketInbox.cs`                              | Implementatie van `ITicketInbox`, zonder afzonderlijke commit.                     |
| `Messaging/OutboxMessage.cs`, `TicketOutbox.cs`         | Statusberichten in dezelfde database-transactie bewaren.                           |
| `Messaging/TicketsOutboxDispatcher.cs`                  | Nog niet verzonden berichten publiceren en bij tijdelijke fouten opnieuw proberen. |
| `Endpoints/TicketEndpoints.cs`                          | Minimal API-routegroep; alleen use cases aanroepen.                                |
| `Endpoints/ChangeTicketStatusRequest.cs`                | Request met `ExpectedVersion`.                                                     |
| `DependencyInjection.cs`                                | `AddTicketsInfrastructure()` registreert EF, repository, transacties en messaging. |

### Database en betrouwbaarheid

- Gebruik PostgreSQL met de Npgsql EF Core-provider, zoals issue #23 vraagt.
- Maak ten minste `tickets.tickets`, `tickets.ticket_items`, `tickets.inbox_messages` en `tickets.outbox_messages`.
- Gebruik een unieke index op `tickets.tickets.OrderId` en een unieke sleutel voor ontvangen `EventId`'s.
- Bewaar de enum als expliciet gekozen string of integer; wijzig bestaande waarden later niet stilzwijgend.
- Configureer `Version` als optimistic concurrency-token. Vang `DbUpdateConcurrencyException` af en geef een conflict terug in plaats van de andere wijziging te overschrijven.
- Een lokaal `TicketId` mag een foreign key hebben; maak geen database-FK naar de tabellen van een andere context.
- Bewaar ticketstatus en uitgaand bericht atomair. Anders kan een crash een opgeslagen status zonder verzonden bericht opleveren.
- Verstuur statusberichten per ticket in versievolgorde. Als versie `1` niet verzonden raakt, verstuur versie `2` voor dat ticket nog niet. Andere tickets mogen wel verder.
- De dispatcher mag na een crash opnieuw publiceren. Daarom moet ook de ontvanger dedupliceren.
- Laat fouten bij database of transport herlevering mogelijk maken; bevestig een mislukt inkomend bericht niet als verwerkt. Voor ongeldige berichten is een zichtbaar fout-/dead-letterpad nodig.

De transportinterface kan bijvoorbeeld in `backend/Communication/IIntegrationEventPublisher.cs` komen. Dat bestand bestaat nog niet: stem de naam, envelop en bevestigingssemantiek af met het backendteam. De outbox lost geen ontbrekende broker of consumerregistratie op.

### HTTP-contract

Gebruik als voorgestelde routegroep `/api/kitchen/tickets`:

| Methode en URL                                              | Use case                                           |
| ----------------------------------------------------------- | -------------------------------------------------- |
| `GET /api/kitchen/tickets?status=Waiting&offset=0&limit=50` | Lijst/filter; zonder status alle tickets opvragen. |
| `GET /api/kitchen/tickets/{id}`                             | Ticketdetails.                                     |
| `POST /api/kitchen/tickets/{id}/open`                       | Start bereiding.                                   |
| `POST /api/kitchen/tickets/{id}/close`                      | Markeer als klaar.                                 |

De POST-body is bijvoorbeeld `{ "expectedVersion": 0 }`. Geef bij succes `200` met de actuele `TicketDto` terug, zodat de interface meteen de nieuwe versie krijgt. Sorteer lijsten voorspelbaar op `CreatedAtUtc` en daarna `Id`; begrens `limit`, bijvoorbeeld op maximaal 100.

| Situatie                                           | HTTP-resultaat                                         |
| -------------------------------------------------- | ------------------------------------------------------ |
| Ongeldige statusfilter, body, versie of paginering | `400`, met Problem Details.                            |
| Niet aangemeld                                     | `401`.                                                 |
| Wel aangemeld, geen keuken-/adminbevoegdheid       | `403`.                                                 |
| Ticket bestaat niet                                | `404`.                                                 |
| Verouderde versie of ongeldige statusovergang      | `409`; interface haalt de actuele toestand opnieuw op. |

Beveilig de volledige routegroep met een policy, bijvoorbeeld `KitchenStaff`, die de host registreert voor keukenpersoneel en admins. Een verborgen knop in Angular is geen autorisatie. Voeg geen onbeveiligd productie-endpoint toe om betaling te simuleren.

## 8. Main-project en gezamenlijke host

Maak `backend/Tickets/Main/TicketsModule.cs` als samenstellingspunt met bijvoorbeeld `AddTickets(...)` en `MapTicketsEndpoints(...)`. Dit roept de registratiemethoden van Application en Infrastructure aan.

`backend/Main/FrituurApp.Main.csproj` is momenteel nog een class library en heeft geen `Program.cs`. Er is dus nog geen gezamenlijke HTTP-host die deze endpoints kan uitvoeren. Spreek met het backendteam af dat die host een ASP.NET Core-webproject wordt en Tickets.Main aanroept. Maak niet ongemerkt een tweede zelfstandige Kitchen-webserver naast de afgesproken modulaire monoliet.

De host moet de DI-registratie, endpointmapping, authenticatie/autorisatie, foutafhandeling, consumerregistratie en achtergrond-dispatcher verbinden. Gebruik een connection string `Tickets`, bijvoorbeeld aangeleverd via `ConnectionStrings__Tickets`; zet geen echte credentials in Git.

## 9. Tests die je moet maken

Maak drie testprojecten onder `backend/Tickets/`: `FrituurApp.Tickets.Domain.Tests`, `FrituurApp.Tickets.Application.Tests` en `FrituurApp.Tickets.Infrastructure.Tests`. Volg voor de testprojectconfiguratie het bestaande Orders-testproject en voeg de nieuwe projecten toe aan `FrituurApp.slnx`.

| Testbestand                                                            | Controleer                                                                                                                                                                 |
| ---------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Domain: `TicketTests.cs`                                               | Geldige creatie, lege ids, geen regels, ongeldige aantallen, defensieve snapshots, geldige en ongeldige overgangen, tijdstippen, versies en exact één event per wijziging. |
| Application: `CreateTicketFromPaymentUseCaseTests.cs`                  | Eerste betaling maakt ticket; herlevering maakt geen tweede; falende opslag bevestigt niets.                                                                               |
| Application: `OpenTicketUseCaseTests.cs`, `CloseTicketUseCaseTests.cs` | Ontbrekend ticket, correcte overgang, dubbele opdracht, versieconflict en outboxbericht.                                                                                   |
| Application: `GetAllTicketsUseCaseTests.cs`                            | Statusfilter, sortering en paginering.                                                                                                                                     |
| Infrastructure: `TicketRepositoryTests.cs`                             | Round-trip van de complete snapshot, unieke OrderId, gelijktijdige creatie en echte EF-concurrencyconflicten.                                                              |
| Infrastructure: `TicketMessagingTests.cs`                              | Inbox/outbox na een herstart, transportfout en herhaling zonder dubbele tickets/statuswijzigingen.                                                                         |
| Infrastructure: `TicketsApiTests.cs`                                   | GET/POST-contracten, validatie, `401`, `403`, `404`, `409` en bevoegd gebruik. Vereist de gezamenlijke webhost.                                                            |

Gebruik voor de database-integratietests een geïsoleerde PostgreSQL-testdatabase. Een EF InMemory-test bewijst niet dat PostgreSQL-indexen, transacties en concurrency werken.

Na het maken van de testprojecten, vanuit de repository-root:

```powershell
dotnet sln FrituurApp.slnx add backend/Tickets/FrituurApp.Tickets.Domain.Tests/FrituurApp.Tickets.Domain.Tests.csproj
dotnet sln FrituurApp.slnx add backend/Tickets/FrituurApp.Tickets.Application.Tests/FrituurApp.Tickets.Application.Tests.csproj
dotnet sln FrituurApp.slnx add backend/Tickets/FrituurApp.Tickets.Infrastructure.Tests/FrituurApp.Tickets.Infrastructure.Tests.csproj
dotnet restore FrituurApp.slnx
dotnet build FrituurApp.slnx --configuration Release
dotnet test FrituurApp.slnx --configuration Release
```

Zodra de gezamenlijke host, projectverwijzingen, EF-tooling en connection string zijn ingericht:

```powershell
dotnet ef migrations add InitialTickets --project backend/Tickets/Infrastructure --startup-project backend/Main --context TicketsDbContext --output-dir Persistence/Migrations
dotnet ef database update --project backend/Tickets/Infrastructure --startup-project backend/Main --context TicketsDbContext
```

Voer migraties bewust uit op de bedoelde ontwikkel-/testdatabase.

## 10. Daarna de bestaande keukeninterface koppelen

Dit is frontendwerk boven op de bounded context:

| Bestand                                                                       | Aanpassing                                                            |
| ----------------------------------------------------------------------------- | --------------------------------------------------------------------- |
| Nieuw: `frontend/kitchen-app/src/app/tickets/ticket.ts`                       | Type voor het API-contract.                                           |
| Nieuw: `frontend/kitchen-app/src/app/tickets/ticket-api.service.ts`           | GET, open en close via Angular `HttpClient`.                          |
| Bestaand: `frontend/kitchen-app/src/app/app.config.ts`                        | `provideHttpClient()` en de afgesproken API-/authconfiguratie.        |
| Bestaand: `frontend/kitchen-app/src/app/pages/kitchen-page/kitchen-page.ts`   | Lijst laden, filteren, acties en loading/error-state.                 |
| Bestaand: `frontend/kitchen-app/src/app/pages/kitchen-page/kitchen-page.html` | Tickets, aantallen, porties, opties en weggelaten ingrediënten tonen. |
| Bestaand: `frontend/kitchen-app/src/app/i18n/nl.ts` en `en.ts`                | Statussen en foutmeldingen vertalen.                                  |

Dit sluit aan bij [#24](https://github.com/mattiasLG/group-08-FrituurApp/issues/24), [#70](https://github.com/mattiasLG/group-08-FrituurApp/issues/70), [#71](https://github.com/mattiasLG/group-08-FrituurApp/issues/71), [#72](https://github.com/mattiasLG/group-08-FrituurApp/issues/72) en [#80](https://github.com/mattiasLG/group-08-FrituurApp/issues/80). Begin met ophalen/verversen. Voeg polling of de afgesproken realtimekoppeling daarna toe, met cleanup wanneer de pagina sluit. Friteusetimers, batching en ETA zijn aparte uitbreidingen en geen voorwaarde om het eerste ticket te kunnen bereiden.

## 11. Werkvolgorde en klaar-criteria

1. Stem de betaalde orderregelsnapshot, statusbotsing in Orders en gezamenlijke host af.
2. Programmeer Domain en de domeintests; begin met `TicketStatus`, `TicketItem` en `Ticket`.
3. Programmeer Application met fake repositories/outbox in de tests.
4. Maak EF-mapping, repository, inbox/outbox en migraties.
5. Verbind de betaalconsumer, statuspublicatie en Orders-consumer.
6. Koppel HTTP, autorisatie en de gezamenlijke host.
7. Test tegen PostgreSQL en koppel de keukeninterface.

- [ ] Een bevestigde betaling maakt precies één Waiting-ticket, ook na herlevering of een race.
- [ ] Een keukenmedewerker kan `Waiting → Preparing → Done` uitvoeren.
- [ ] Een dubbele klik maakt geen extra status-event.
- [ ] Snapshotkeuzes zoals `groot` en `zonder sla` blijven behouden.
- [ ] De klantorder volgt de keukenstatus zonder terug te springen.
- [ ] Tickets en nog te verwerken berichten overleven een herstart.
- [ ] Gelijktijdige wijzigingen overschrijven elkaar niet stilzwijgend.
- [ ] Klanten kunnen de keukenendpoints niet gebruiken.
- [ ] Tests, migraties en startinstructies werken met de afgesproken host.

## Technische bronnen

- [Npgsql EF Core-provider](https://www.npgsql.org/efcore/): PostgreSQL-provider en DI-configuratie.
- [EF Core optimistic concurrency](https://learn.microsoft.com/en-us/ef/core/saving/concurrency): concurrency-tokens en conflictafhandeling.
- [EF Core migratieprojecten](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/projects): samenhang tussen context, migraties en startup-project.
