import { DOCUMENT, Component, Injector, afterNextRender, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  EMPTY,
  Observable,
  Subject,
  catchError,
  finalize,
  interval,
  merge,
  startWith,
  switchMap,
} from 'rxjs';
import { LanguageService } from '../../i18n/language.service';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { KITCHEN_API } from '../../tickets/kitchen-api.config';
import { Ticket } from '../../tickets/ticket';
import { TicketApi } from '../../tickets/ticket-api';
import { TicketPanel } from './ticket-panel/ticket-panel';

/** Meer dan 9 tegelijk wordt onleesbaar; de oudste open sluit dan automatisch. */
const MAX_OPEN_TICKETS = 9;
const MOBILE_BOARD_QUERY = '(max-width: 760px)';

/**
 * Keukenscherm: links alle open bestellingen, rechts de aangeklikte bestellingen in het groot.
 * Meerdere bestellingen kunnen tegelijk open staan; het raster past zich aan het aantal aan.
 */
@Component({
  selector: 'app-kitchen-page',
  imports: [TranslatePipe, TicketPanel],
  templateUrl: './kitchen-page.html',
  styleUrl: './kitchen-page.css',
})
export class KitchenPage {
  private readonly api = inject(TicketApi);
  private readonly document = inject(DOCUMENT);
  private readonly injector = inject(Injector);
  protected readonly i18n = inject(LanguageService);
  private readonly reload$ = new Subject<void>();

  protected readonly tickets = signal<Ticket[]>([]);
  protected readonly loading = signal(true);
  protected readonly loadError = signal(false);
  private readonly openIds = signal<string[]>([]);
  private readonly busyIds = signal<string[]>([]);
  private readonly now = signal(Date.now());

  protected readonly openSet = computed(() => new Set(this.openIds()));
  protected readonly busySet = computed(() => new Set(this.busyIds()));

  /** Open tickets in de volgorde waarin ze aangeklikt zijn. */
  protected readonly openTickets = computed(() => {
    const byId = new Map(this.tickets().map((ticket) => [ticket.id, ticket]));
    return this.openIds()
      .map((id) => byId.get(id))
      .filter((ticket): ticket is Ticket => ticket !== undefined);
  });

  /**
   * 1 → 1×1, 2 → 2×1, 3-4 → 2×2, 5-6 → 3×2, 7-9 → 3×3.
   * `scale` maakt de tekst groter naarmate er minder tickets open staan.
   */
  protected readonly layout = computed(() => {
    const count = this.openTickets().length;
    const columns = Math.max(1, Math.ceil(Math.sqrt(count)));
    const rows = Math.max(1, Math.ceil(count / columns));
    const scale = count <= 1 ? 1.5 : count === 2 ? 1.25 : count <= 4 ? 1.05 : count <= 6 ? 0.9 : 0.8;

    return {
      columns: `repeat(${columns}, minmax(0, 1fr))`,
      rows: `repeat(${rows}, minmax(0, 1fr))`,
      scale,
    };
  });

  constructor() {
    // Meteen laden, daarna elke refreshMs, en extra bij refresh().
    merge(interval(KITCHEN_API.refreshMs), this.reload$)
      .pipe(
        startWith(undefined),
        switchMap(() =>
          this.api.getActiveTickets().pipe(
            catchError(() => {
              this.loadError.set(true);
              this.loading.set(false);
              return EMPTY;
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((tickets) => this.showTickets(tickets));

    // Wachttijden ("3 min") elke 30 seconden bijwerken.
    interval(30_000)
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.now.set(Date.now()));
  }

  protected refresh(): void {
    this.reload$.next();
  }

  /** Klik in de lijst: open het ticket in het groot, of sluit het als het al open is. */
  protected toggle(ticket: Ticket): void {
    if (this.openSet().has(ticket.id)) {
      this.openIds.update((ids) => ids.filter((id) => id !== ticket.id));
      return;
    }

    this.openIds.update((ids) => [...ids, ticket.id].slice(-MAX_OPEN_TICKETS));
    if (this.document.defaultView?.matchMedia?.(MOBILE_BOARD_QUERY).matches) {
      afterNextRender(
        {
          write: () => {
            this.document.getElementById(`ticket-panel-${ticket.id}`)?.scrollIntoView({
              behavior: 'instant',
              block: 'start',
            });
          },
        },
        { injector: this.injector },
      );
    }
  }

  protected start(ticket: Ticket): void {
    this.runAction(ticket, this.api.openTicket(ticket));
  }

  protected finish(ticket: Ticket): void {
    this.runAction(ticket, this.api.closeTicket(ticket));
  }

  /** Korte beschrijving voor de lijst, bv. "2× Frieten, 1× Burger". */
  protected summary(ticket: Ticket): string {
    return ticket.items.map((item) => `${item.quantity}× ${this.i18n.text(item.name)}`).join(', ');
  }

  protected waitingMinutes(ticket: Ticket): number {
    return Math.max(0, Math.floor((this.now() - Date.parse(ticket.createdAtUtc)) / 60_000));
  }

  protected statusKey(ticket: Ticket): string {
    return ticket.status === 'Preparing' ? 'kitchen.status.preparing' : 'kitchen.status.waiting';
  }

  private runAction(ticket: Ticket, action: Observable<Ticket>): void {
    this.busyIds.update((ids) => [...ids, ticket.id]);

    action
      .pipe(finalize(() => this.busyIds.update((ids) => ids.filter((id) => id !== ticket.id))))
      .subscribe({
        next: (updated) => this.replaceTicket(updated),
        // 409 of netwerkfout: iemand anders was sneller, haal de actuele toestand op.
        error: () => this.refresh(),
      });
  }

  private showTickets(tickets: Ticket[]): void {
    const sorted = [...tickets].sort(
      (a, b) => Date.parse(a.createdAtUtc) - Date.parse(b.createdAtUtc),
    );
    const ids = new Set(sorted.map((ticket) => ticket.id));

    this.tickets.set(sorted);
    this.openIds.update((open) => open.filter((id) => ids.has(id)));
    this.loading.set(false);
    this.loadError.set(false);
  }

  private replaceTicket(updated: Ticket): void {
    if (updated.status === 'Done') {
      this.tickets.update((list) => list.filter((ticket) => ticket.id !== updated.id));
      this.openIds.update((ids) => ids.filter((id) => id !== updated.id));
      return;
    }
    this.tickets.update((list) =>
      list.map((ticket) => (ticket.id === updated.id ? updated : ticket)),
    );
  }
}
