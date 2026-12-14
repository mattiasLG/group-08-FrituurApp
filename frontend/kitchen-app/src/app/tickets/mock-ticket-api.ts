import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { Ticket, TicketItem, TicketStatus } from './ticket';
import type { TicketApi } from './ticket-api';

/**
 * Werkt zonder backend: houdt een paar voorbeeldtickets in het geheugen bij.
 * Gedraagt zich zoals de echte API, ook de 409 bij een verouderde `version`.
 */
@Injectable()
export class MockTicketApi implements TicketApi {
  private tickets: Ticket[] = createDemoTickets();

  getActiveTickets(): Observable<Ticket[]> {
    return of(this.tickets.filter((ticket) => ticket.status !== 'Done').map(copy));
  }

  openTicket(ticket: Ticket): Observable<Ticket> {
    return this.changeStatus(ticket, 'Waiting', 'Preparing');
  }

  closeTicket(ticket: Ticket): Observable<Ticket> {
    return this.changeStatus(ticket, 'Preparing', 'Done');
  }

  simulateTicket(): Observable<Ticket> {
    const index = this.tickets.length + 1;
    const created = ticket(index, 100 + index, 0, [
      item(1, 'Verse frietjes', 'Belgian fries', 2, { portion: 'large' }),
      item(2, 'Dorvé cheeseburger', 'Dorvé cheeseburger', 1, { without: ['Sla'] }),
    ]);

    this.tickets = [...this.tickets, created];
    return of(copy(created));
  }

  private changeStatus(ticket: Ticket, from: TicketStatus, to: TicketStatus): Observable<Ticket> {
    const current = this.tickets.find((t) => t.id === ticket.id);

    if (!current) {
      return throwError(() => new HttpErrorResponse({ status: 404, statusText: 'Not Found' }));
    }
    if (current.version !== ticket.version || current.status !== from) {
      return throwError(() => new HttpErrorResponse({ status: 409, statusText: 'Conflict' }));
    }

    const now = new Date().toISOString();
    const updated: Ticket = {
      ...current,
      status: to,
      version: current.version + 1,
      startedAtUtc: to === 'Preparing' ? now : current.startedAtUtc,
      completedAtUtc: to === 'Done' ? now : current.completedAtUtc,
    };

    this.tickets = this.tickets.map((t) => (t.id === updated.id ? updated : t));
    return of(copy(updated));
  }
}

function copy(ticket: Ticket): Ticket {
  return { ...ticket, items: ticket.items.map((item) => ({ ...item })) };
}

function minutesAgo(minutes: number): string {
  return new Date(Date.now() - minutes * 60_000).toISOString();
}

function item(
  lineNumber: number,
  nl: string,
  en: string,
  quantity: number,
  extra: Partial<Pick<TicketItem, 'portion' | 'extras' | 'without' | 'note'>> = {},
): TicketItem {
  return {
    lineNumber,
    productId: `product-${nl.toLowerCase().replace(/\s+/g, '-')}`,
    name: { nl, en },
    quantity,
    portion: extra.portion ?? null,
    extras: extra.extras ?? [],
    without: extra.without ?? [],
    note: extra.note ?? null,
  };
}

function ticket(index: number, orderNumber: number, waitedMinutes: number, items: TicketItem[]): Ticket {
  return {
    id: `mock-ticket-${index}`,
    orderId: `mock-order-${index}`,
    orderNumber,
    status: 'Waiting',
    version: 0,
    createdAtUtc: minutesAgo(waitedMinutes),
    startedAtUtc: null,
    completedAtUtc: null,
    items,
  };
}

/**
 * Alleen keuzes die de klant-app echt aanbiedt: portie bij frieten,
 * ingrediënten weglaten bij de cheeseburger en de bicky (zie customer-app/menu/burger-options.ts).
 */
function createDemoTickets(): Ticket[] {
  return [
    ticket(1, 101, 12, [
      item(1, 'Verse frietjes', 'Belgian fries', 2, { portion: 'large' }),
      item(2, 'Bicky burger', 'Bicky burger', 1, { without: ['Krokante uitjes'] }),
    ]),
    ticket(2, 102, 9, [
      item(1, 'Dorvé cheeseburger', 'Dorvé cheeseburger', 1, { without: ['Sla'] }),
      item(2, 'Verse frietjes', 'Belgian fries', 1, { portion: 'medium' }),
    ]),
    ticket(3, 103, 6, [
      item(1, 'Frikandel', 'Frikandel', 3),
      item(2, 'Kipcorn', 'Kipcorn', 2),
    ]),
    ticket(4, 104, 3, [
      item(1, 'Verse frietjes', 'Belgian fries', 1, { portion: 'small' }),
      item(2, 'Kaassoufflé', 'Cheese soufflé snack', 2),
    ]),
    ticket(5, 105, 1, [
      item(1, 'Dorvé Stoofburger', 'Dorvé Beef Stew Burger', 1),
      item(2, 'Loempia', 'Spring roll', 1),
    ]),
  ];
}
