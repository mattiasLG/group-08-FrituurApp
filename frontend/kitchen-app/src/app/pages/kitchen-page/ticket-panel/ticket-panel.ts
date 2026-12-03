import { Component, computed, inject, input, output } from '@angular/core';
import { LanguageService } from '../../../i18n/language.service';
import { TranslatePipe } from '../../../i18n/translate.pipe';
import { Ticket } from '../../../tickets/ticket';

@Component({
  selector: 'app-ticket-panel',
  imports: [TranslatePipe],
  templateUrl: './ticket-panel.html',
  styleUrl: './ticket-panel.css',
  host: {
    '[class.is-preparing]': "ticket().status === 'Preparing'",
  },
})
export class TicketPanel {
  protected readonly i18n = inject(LanguageService);

  readonly ticket = input.required<Ticket>();
  readonly busy = input(false);
  readonly waitingMinutes = input(0);

  readonly start = output<void>();
  readonly finish = output<void>();
  readonly closePanel = output<void>();

  protected readonly itemCount = computed(() =>
    this.ticket().items.reduce((total, item) => total + item.quantity, 0),
  );

  protected readonly statusKey = computed(() =>
    this.ticket().status === 'Preparing' ? 'kitchen.status.preparing' : 'kitchen.status.waiting',
  );
}
