import { ApplicationRef, Component, Type } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';
import { App } from './app';
import { appConfig } from './app.config';
import { routes } from './app.routes';

@Component({ template: '<h1>First page ready</h1>' })
class FirstPage {}

describe('Initial page loading', () => {
  it('waits for a slow lazy page before bootstrapping the header and footer', async () => {
    let resolvePage!: (page: Type<FirstPage>) => void;
    const pendingPage = new Promise<Type<FirstPage>>((resolve) => {
      resolvePage = resolve;
    });
    let loadingStarted!: () => void;
    const started = new Promise<void>((resolve) => {
      loadingStarted = resolve;
    });

    const host = document.createElement('app-root');
    host.innerHTML = '<div class="document-loader">Dorvé</div>';
    document.body.append(host);
    const loadPage = vi.spyOn(routes[0], 'loadComponent').mockImplementation(() => {
      loadingStarted();
      return pendingPage;
    });
    const bootstrapping = bootstrapApplication(App, appConfig);
    let application: ApplicationRef | undefined;
    try {
      await Promise.race([
        started,
        bootstrapping.then(() => {
          throw new Error('Bootstrap was allowed before the first lazy page loaded.');
        }),
      ]);
      expect(host.querySelector('.document-loader')).toBeTruthy();
      expect(host.querySelector('app-site-footer')).toBeNull();

      resolvePage(FirstPage);
      application = await bootstrapping;
      await application.whenStable();
      expect(host.querySelector('h1')?.textContent).toBe('First page ready');
      expect(host.querySelector('app-site-footer')).toBeTruthy();
      expect(host.querySelector('.document-loader')).toBeNull();
    } finally {
      resolvePage(FirstPage);
      try {
        (application ?? (await bootstrapping)).destroy();
      } finally {
        host.remove();
        loadPage.mockRestore();
      }
    }
  });
});
