import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpTicketApi } from './http-ticket-api';
import { KITCHEN_API } from './kitchen-api.config';
import { MockTicketApi } from './mock-ticket-api';
import { Ticket } from './ticket';

@Injectable({
  providedIn: 'root',
  useFactory: () => (KITCHEN_API.useMockData ? new MockTicketApi() : new HttpTicketApi()),
})
export abstract class TicketApi {
  /** Alle tickets met status Waiting of Preparing. */
  abstract getActiveTickets(): Observable<Ticket[]>;
  /** Waiting → Preparing. */
  abstract openTicket(ticket: Ticket): Observable<Ticket>;
  /** Preparing → Done. */
  abstract closeTicket(ticket: Ticket): Observable<Ticket>;
  /** Alleen in Development: maakt een testticket aan alsof een bestelling betaald is. */
  abstract simulateTicket(): Observable<Ticket>;
}
