import { Router } from '@angular/router';
import { appUrl } from './app-links';

export async function browseMenu(router: Router, event: MouseEvent): Promise<void> {
  event.preventDefault();
  if (!document.querySelector('#catalog .choice')) {
    const navigated = await router.navigateByUrl('/');
    if (!navigated && router.url !== '/') {
      window.location.assign(appUrl('customer', '/'));
      return;
    }
    await new Promise<void>((resolve) => requestAnimationFrame(() => resolve()));
  }

  const firstCategory = document.querySelector<HTMLButtonElement>('#catalog .choice');
  if (!firstCategory) {
    window.location.assign(appUrl('customer', '/'));
    return;
  }
  firstCategory.focus({ preventScroll: true });
  firstCategory.click();
}
