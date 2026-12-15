import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { KITCHEN_API } from './kitchen-api.config';
import { Ticket } from './ticket';
import type { TicketApi } from './ticket-api';

/** Talks to the Kitchen endpoints of the backend (`/api/kitchen/tickets`). */
@Injectable()
export class HttpTicketApi implements TicketApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = KITCHEN_API.baseUrl;

  getActiveTickets(): Observable<Ticket[]> {
    return this.http.get<Ticket[]>(this.baseUrl);
  }

  openTicket(ticket: Ticket): Observable<Ticket> {
    return this.http.post<Ticket>(`${this.baseUrl}/${ticket.id}/open`, {
      expectedVersion: ticket.version,
    });
  }

  closeTicket(ticket: Ticket): Observable<Ticket> {
    return this.http.post<Ticket>(`${this.baseUrl}/${ticket.id}/close`, {
      expectedVersion: ticket.version,
    });
  }

  simulateTicket(): Observable<Ticket> {
    return this.http.post<Ticket>(`${this.baseUrl}/dev/simulate`, {});
  }
}
