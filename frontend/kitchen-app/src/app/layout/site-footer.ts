import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '../i18n/translate.pipe';
import { CURRENT_APP, appUrl } from './app-links';

@Component({
  selector: 'app-site-footer',
  imports: [RouterLink, TranslatePipe],
  template: `
    <footer>
      @if (currentApp === 'customer') {
        <a class="brand" routerLink="/">bosrand<span>.</span></a>
      } @else {
        <a class="brand" [href]="appUrl('customer', '/')">bosrand<span>.</span></a>
      }
      <span>{{ 'home.prototype' | t }}</span>
      <a [href]="appUrl('customer', '/photo-credits.html')">{{ 'footer.photoCredits' | t }}</a>
    </footer>
  `,
  styles: ':host { display: contents; }',
})
export class SiteFooter {
  protected readonly currentApp = CURRENT_APP;
  protected readonly appUrl = appUrl;
}
