export type AppName = 'customer' | 'kitchen' | 'admin';

/** The app this code runs in. Links to the same app use the router, others a normal URL. */
export const CURRENT_APP: AppName = 'customer';

/** Dev-server URLs of the three frontends (see "port" in each angular.json). */
export const APP_URLS: Record<AppName, string> = {
  customer: 'http://localhost:4200',
  kitchen: 'http://localhost:4201',
  admin: 'http://localhost:4202',
};

export interface NavItem {
  labelKey: string;
  app: AppName;
  path: string;
}

/** Main navigation, shared by all three apps. */
export const NAV_ITEMS: readonly NavItem[] = [
  { labelKey: 'nav.menu', app: 'customer', path: '/' },
  { labelKey: 'nav.orders', app: 'customer', path: '/orders' },
  { labelKey: 'nav.kitchen', app: 'kitchen', path: '/' },
  { labelKey: 'nav.admin', app: 'admin', path: '/' },
  { labelKey: 'nav.demo', app: 'kitchen', path: '/demo' },
];

/** Full URL of a page, for links to another app. */
export function appUrl(app: AppName, path: string): string {
  return APP_URLS[app] + path;
}
