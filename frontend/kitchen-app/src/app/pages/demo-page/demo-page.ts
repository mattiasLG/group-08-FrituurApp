import { Component, inject, signal } from '@angular/core';
import { concatMap, finalize, range } from 'rxjs';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { LanguageService } from '../../i18n/language.service';
import { TicketApi } from '../../tickets/ticket-api';

/** How many demo tickets one click creates (matches the 'demo.simulateOrders' label). */
const SIMULATED_ORDERS = 8;

/** Demo playground. "Simulate orders" fills the kitchen through the backend; time travel is not implemented yet. */
@Component({
  selector: 'app-demo-page',
  imports: [TranslatePipe],
  template: `
    <section class="content demo">
      <p class="eyebrow">DEMO PLAYGROUND</p>
      <h1>{{ 'demo.title' | t }}</h1>
      <p>{{ 'demo.hint' | t }}</p>
      <div class="demo-actions">
        <button type="button" class="primary">+1 min</button
        ><button type="button" class="primary">+5 min</button
        ><button type="button" class="primary" [disabled]="simulating()" (click)="simulateOrders()">
          {{ 'demo.simulateOrders' | t }}
        </button>
      </div>
      <section class="event-console">
        <h2>{{ 'demo.events' | t }}</h2>
        @for (event of events(); track $index) {
          <p>{{ event }}</p>
        } @empty {
          <p>{{ 'demo.noEvents' | t }}</p>
        }
      </section>
    </section>
  `,
})
export class DemoPage {
  private readonly api = inject(TicketApi);
  private readonly i18n = inject(LanguageService);

  protected readonly simulating = signal(false);
  protected readonly events = signal<string[]>([]);

  protected simulateOrders(): void {
    this.simulating.set(true);

    // One after the other, so every ticket gets its own creation time.
    range(0, SIMULATED_ORDERS)
      .pipe(
        concatMap(() => this.api.simulateTicket()),
        finalize(() => this.simulating.set(false)),
      )
      .subscribe({
        next: (ticket) => this.log(`#${ticket.orderNumber} → ${ticket.status}`),
        error: () => this.log(this.i18n.translate('demo.simulateError')),
      });
  }

  private log(event: string): void {
    this.events.update((events) => [event, ...events].slice(0, 20));
  }
}
