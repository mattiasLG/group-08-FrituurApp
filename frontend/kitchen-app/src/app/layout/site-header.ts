import { Component } from '@angular/core';
import { IsActiveMatchOptions, RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '../i18n/translate.pipe';
import { LanguageSwitcher } from '../language-switcher/language-switcher';
import { CURRENT_APP, NAV_ITEMS, appUrl } from './app-links';

@Component({
  selector: 'app-site-header',
  imports: [RouterLink, RouterLinkActive, TranslatePipe, LanguageSwitcher],
  templateUrl: './site-header.html',
  // `contents` keeps the sticky header working: the host element adds no extra box.
  styles: ':host { display: contents; }',
})
export class SiteHeader {
  protected readonly currentApp = CURRENT_APP;
  protected readonly navItems = NAV_ITEMS;
  protected readonly appUrl = appUrl;
  /** Active on the exact path, also with ?query or #fragment (e.g. #catalog). */
  protected readonly activeOptions: IsActiveMatchOptions = {
    paths: 'exact',
    queryParams: 'ignored',
    fragment: 'ignored',
    matrixParams: 'ignored',
  };
}
