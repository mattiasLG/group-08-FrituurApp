import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { MockTicketApi } from '../../tickets/mock-ticket-api';
import { TicketApi } from '../../tickets/ticket-api';
import { DemoPage } from './demo-page';

describe('DemoPage', () => {
  beforeEach(async () => {
    sessionStorage.clear();
    await TestBed.configureTestingModule({
      imports: [DemoPage],
      providers: [{ provide: TicketApi, useClass: MockTicketApi }],
    }).compileComponents();
  });

  it('should create 8 kitchen tickets when simulating orders', async () => {
    const fixture = TestBed.createComponent(DemoPage);
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const api = TestBed.inject(TicketApi);
    const before = (await firstValueFrom(api.getActiveTickets())).length;

    const simulate = page.querySelectorAll<HTMLButtonElement>('.demo-actions button')[2];
    simulate.click();
    await fixture.whenStable();
    fixture.detectChanges();

    expect((await firstValueFrom(api.getActiveTickets())).length).toBe(before + 8);
    expect(page.querySelectorAll('.event-console p').length).toBe(8);
    expect(simulate.disabled).toBe(false);
  });
});
