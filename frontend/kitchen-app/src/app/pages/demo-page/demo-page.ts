import { Component } from '@angular/core';
import { TranslatePipe } from '../../i18n/translate.pipe';

/** Design of the demo playground. Time travel and simulated orders are not implemented yet. */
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
        ><button type="button" class="primary">{{ 'demo.simulateOrders' | t }}</button>
      </div>
      <section class="event-console">
        <h2>{{ 'demo.events' | t }}</h2>
        <p>{{ 'demo.noEvents' | t }}</p>
      </section>
    </section>
  `,
})
export class DemoPage {}
